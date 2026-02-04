using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace StateMachine.BT
{
    public interface IStrategy
    {
        Node.Status Process();
        void Reset();
    }

    public class PatrolStrategy : IStrategy
    {
        readonly Transform entity;
        readonly NavMeshAgent agent;
        readonly List<Transform> patrolPoints;
        readonly float patrolSpeed;
        int currentIndex;
        bool isPathCalculated;
        Transform lastTarget;

        public PatrolStrategy(Transform entity, NavMeshAgent agent, List<Transform> patrolPoints, float patrolSpeed = 2f)
        {
            this.entity = entity;
            this.agent = agent;
            this.patrolPoints = patrolPoints;
            this.patrolSpeed = patrolSpeed;
        }

        public Node.Status Process()
        {
            if (currentIndex == patrolPoints.Count)
            {
                return Node.Status.Success;
            }

            var target = patrolPoints[currentIndex];

            if (lastTarget != target)
            {
                agent.SetDestination(target.position);
                lastTarget = target;
            }

            Vector3 targetPosition = target.position;
            targetPosition.y = entity.position.y;
            entity.LookAt(targetPosition);

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                currentIndex++;
            }

            return Node.Status.Running;
        }

        public void Reset() => currentIndex = 0;
    }

}