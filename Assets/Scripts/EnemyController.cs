using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;
    private int sphereSize = 10;
    private Vector3 randomDirection;
    private float changeDirectionTimer;
    private float minChange = 2f;
    private float maxChange = 6f;
    private float range = 15f;
    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        ChangeDirection();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, player.position) <= range)
        {
            agent.speed = 8;
            agent.SetDestination(player.position);
            animator.SetBool("isRun", true);
        }
        else
        {
            changeDirectionTimer -= Time.deltaTime;

            if (changeDirectionTimer <= 0)
            {
                ChangeDirection();
            }
            agent.speed = 4;
            agent.SetDestination(transform.position + randomDirection);

            animator.SetBool("isRun", false);
        }
    }

    void ChangeDirection()
    {
        randomDirection = Random.insideUnitSphere * sphereSize;
        changeDirectionTimer = Random.Range(minChange, maxChange);
    }
}
