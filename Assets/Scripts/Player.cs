using System.Collections.Generic;
using StateMachine.BT;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Player : MonoBehaviour
{
    [SerializeField] List<Transform> waypoints = new();
    [SerializeField] Animator anim;

    NavMeshAgent agent;
    BehaviourTree tree;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        tree = new BehaviourTree("Player");
        tree.AddChild(new Leaf("Patrol", new PatrolStrategy(transform, agent, waypoints)));
    }

    private void Update()
    {
        ProcessAnim();
        tree.Process();
    }
    void ProcessAnim()
    {
        if (agent.velocity.magnitude > 0)
        {
            anim.SetBool("isWalk", true);
        }
        else
        {
            anim.SetBool("isWalk", false);
        }
    }
}
