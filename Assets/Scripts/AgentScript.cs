using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class AgentScript : MonoBehaviour
{
    NavMeshAgent agent;
    [SerializeField] Transform targetTR1;
    [SerializeField] Transform targetTR2;
    [SerializeField] Transform targetTR3;
    [SerializeField] Transform targetTR4;
    [SerializeField] Transform player;
    Transform target;
    Transform lastTarget;
    [SerializeField] Animator anim;
    [SerializeField] float velocity;
    private bool isPlayerTarget = false;
    int cuenta = 101;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        target = targetTR1;
    }
    // Start is called before the first frame update
    void FixedUpdate()
    {
        if (cuenta < 100)
        {
            cuenta += 1;
        }else if (cuenta == 100)
        {
            cuenta += 1;
            target = lastTarget;
            isPlayerTarget = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        agent.destination = target.position;
        velocity = agent.velocity.magnitude;
        anim.SetFloat("Speed",velocity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform == targetTR1)
        {
            target = targetTR2;
        }
        else if (other.transform == targetTR2)
        {
            target = targetTR3;
        }
        else if (other.transform == targetTR3)
        {
            target = targetTR4;
        }
        else if (other.transform == targetTR4)
        {
            target = targetTR1;
        }else if (other.gameObject.CompareTag("Player")){
            SceneManager.LoadScene("Perdiste");
        }
    }

    public void changeTarget (Transform newTarget)
    {
        cuenta = 0;
        if (isPlayerTarget == false)
        {
            lastTarget = target;
            isPlayerTarget = true;
        }
        target = newTarget;
    }
}
