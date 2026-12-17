using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteeringBehaviour_Arrive : SteeringBehaviour
{
    [Header("Arrive Properties")]
    [Header("Settings")]
    public Vector2 m_TargetPosition;

    public Vector2 m_CurrentPosition;
    public float m_SlowingRadius; 

    [Space(10)]

    [Header("Debugs")]
    [SerializeField]
    protected Color m_Debug_RadiusColour = Color.yellow;
    [SerializeField]
    protected Color m_Debug_TargetColour = Color.cyan;


    public override Vector2 CalculateForce()
    {
        m_DesiredVelocity = m_TargetPosition - m_CurrentPosition;
        float distance = m_DesiredVelocity.magnitude;
        {
            m_DesiredVelocity.Normalize();
            m_DesiredVelocity *= m_Manager.m_Entity.m_MaxSpeed;

            if (m_SlowingRadius > 0f && distance < m_SlowingRadius)
            {
                float slowingFactor = distance / m_SlowingRadius;
                m_DesiredVelocity *= slowingFactor;
            }
        }

        m_Steering = m_DesiredVelocity - m_Manager.m_Entity.m_Velocity;
        return m_Steering * m_Weight;
    }


    protected override void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            if (m_Debug_ShowDebugLines && m_Active && m_Manager.m_Entity)
            {
                Gizmos.color = m_Debug_TargetColour;
                Gizmos.DrawSphere(m_TargetPosition, 0.5f);

                Gizmos.color = m_Debug_RadiusColour;
                Gizmos.DrawWireSphere(transform.position, m_SlowingRadius);

                base.OnDrawGizmosSelected();
            }
        }
    }
}
