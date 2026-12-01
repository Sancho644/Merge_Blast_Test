using System.Collections.Generic;
using UnityEngine;

namespace MergeBlast
{
    public sealed class MergeSystem : MonoBehaviour
    {
        [SerializeField] private BallConfig _config;
        [SerializeField] private BallSpawner _spawner;
        [SerializeField] private OverloadSystem _overload;
        [SerializeField] private MergeFeedback _feedback;

        private readonly Queue<Request> _pending = new();
        private readonly List<(Ball First, Ball Second)> _waitingContacts = new();

        private readonly struct Request
        {
            public readonly Ball First;
            public readonly Ball Second;
            public readonly BallConfig.Tier Tier;
            public readonly Vector2 Position;
            public readonly Vector2 Velocity;
            public readonly int HitPoints;

            public Request(Ball first, Ball second, BallConfig.Tier tier, float upwardImpulse)
            {
                First = first;
                Second = second;
                Tier = tier;
                Position = (first.Position + second.Position) * 0.5f;
                Velocity = (first.Velocity + second.Velocity) * 0.5f + Vector2.up * upwardImpulse;
                HitPoints = first.HitPoints + second.HitPoints;
            }
        }

        internal void TryQueue(Ball first, Ball second)
        {
            BattleSession session = _spawner.Session;
            if (!TryGetMergeTier(first, second, session, out var tier))
                return;

            if (first.CanMerge && second.CanMerge)
            {
                Reserve(first, second, tier);
                return;
            }

            foreach (var contact in _waitingContacts)
            {
                if ((contact.First == first && contact.Second == second) ||
                    (contact.First == second && contact.Second == first))
                    return;
            }
            _waitingContacts.Add((first, second));
        }

        private bool TryGetMergeTier(Ball first, Ball second, BattleSession session, out BallConfig.Tier tier)
        {
            tier = default;
            return isActiveAndEnabled && session?.IsActive == true && first && second && first != second &&
                first.Session == session && second.Session == session && first.IsMergeCandidate && second.IsMergeCandidate &&
                first.Nominal == second.Nominal && _config.TryGetTier(first.Nominal * 2, out tier);
        }

        private void Reserve(Ball first, Ball second, BallConfig.Tier tier)
        {
            // Both transitions occur on the main thread before any other collision callback can claim either ball.
            first.ReserveForMerge();
            second.ReserveForMerge();
            _pending.Enqueue(new Request(first, second, tier, _config.MergeUpwardImpulse));
        }

        private void RetryWaitingContacts(BattleSession session)
        {
            // Unity stops sending OnCollisionStay2D while both bodies sleep, even if contact persists.
            for (int i = 0; i < _waitingContacts.Count; i++)
            {
                var (first, second) = _waitingContacts[i];
                if (TryGetMergeTier(first, second, session, out var tier) && first.IsTouching(second))
                {
                    if (!first.CanMerge || !second.CanMerge)
                        continue;

                    Reserve(first, second, tier);
                }

                _waitingContacts.RemoveAt(i--);
            }
        }

        internal void ResolvePending(BattleSession session)
        {
            // Update runs after the physics callbacks, so all collider and object changes happen here.
            if (session.IsActive && session == _spawner.Session)
                RetryWaitingContacts(session);

            while (session.IsActive && session == _spawner.Session && _pending.TryDequeue(out var request))
            {
                var first = request.First;
                var second = request.Second;
                if (!first || !second || !first.IsReserved || !second.IsReserved ||
                    first.Session != session || second.Session != session)
                    continue;

                first.Despawn();
                second.Despawn();
                if (request.Tier.Nominal == 32)
                    _overload.Detonate(session, request.Position, request.Tier);
                else
                {
                    session.RecordMerge();
                    _spawner.SpawnMerged(request.Tier, request.Position, request.Velocity, request.HitPoints);
                    _feedback.PlayMerge(request.Position, request.Tier);
                }
            }
        }

        internal void Clear()
        {
            _waitingContacts.Clear();
            _pending.Clear();
        }
    }
}
