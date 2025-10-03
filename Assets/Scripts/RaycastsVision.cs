using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastsVision : MonoBehaviour
{

    [SerializeField] Vector3 rayOrigin;
    [SerializeField] Transform sightOrigin;
    [SerializeField] float rayDistance;
    [SerializeField] AgentScript agent;
    // Start is called before the first frame update
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit HitInfo;
        if (Physics.Raycast(sightOrigin.position, sightOrigin.forward, out HitInfo, rayDistance))
        {
            if (HitInfo.collider.gameObject.CompareTag("Player"))
            {
                agent.changeTarget(HitInfo.collider.transform);
            }
        }
    }

    void OnDrawGizmos()
    {
        Color color = Color.red;
        Gizmos.color = color;
        Gizmos.DrawLine(sightOrigin.position, sightOrigin.position + sightOrigin.forward * rayDistance);
        
    }
}