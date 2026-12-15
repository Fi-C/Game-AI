using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteeringBehaviour_Flee : SteeringBehaviour
{
    [Header("Flee Properties")]
    [Header("Settings")]
    public Transform m_FleeTarget;
    public Vector2 m_CurrentPosition;
    public float m_FleeRadius;

    [Space(10)]

    [Header("Debugs")]
    [SerializeField]
    protected Color m_Debug_RadiusColour = Color.yellow;

    public override Vector2 CalculateForce()
    {
        if (m_FleeTarget)
        {
            m_CurrentPosition = m_Manager.m_Entity.transform.position;
            Vector2 directionToTarget = (Vector2)m_FleeTarget.position - m_CurrentPosition;
            float distance = directionToTarget.magnitude;

            if (distance <= m_FleeRadius)
            {

                Vector2 fleeDirection = distance > 0.001f ? -(directionToTarget / distance) : Vector2.up;

                Vector2 desiredVelocity = fleeDirection * m_Manager.m_Entity.m_MaxSpeed;
                m_Steering = desiredVelocity - m_Manager.m_Entity.m_Velocity;


                float t = Mathf.Clamp01(distance / m_FleeRadius);
                m_Weight = Mathf.Lerp(1f, 0f, t);

                return m_Steering;
            }
        }
        m_Weight = 0f;
        m_Steering = Vector2.zero;
        return Vector2.zero;
    }


    protected override void OnDrawGizmosSelected()
    {
        if (m_Debug_ShowDebugLines)
        {
            Gizmos.color = m_Debug_RadiusColour;
            Gizmos.DrawWireSphere(transform.position, m_FleeRadius);

            if (Application.isPlaying && m_Active && m_Manager.m_Entity)
            {
                base.OnDrawGizmosSelected();
            }
        }
    }
}
