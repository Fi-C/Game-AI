using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteeringBehaviour_Evade : SteeringBehaviour
{
    [Header("Evade Properties")]
    [Header("Settings")]
    public MovingEntity m_EvadingEntity;

    public Vector2 m_CurrentPosition;


    public float m_CombinedSpeed;
    public float m_EvadeRadius;

    [Space(10)]

    [Header("Debugs")]
    [SerializeField]
    protected Color m_Debug_RadiusColour = Color.yellow;

    public override Vector2 CalculateForce()
    {
        if (m_EvadingEntity == null)
        {
            m_Steering = Vector2.zero;
            return Vector2.zero;
        }

        m_CurrentPosition = m_Manager.m_Entity.transform.position;
        Vector2 targetPosition = m_EvadingEntity.transform.position;
        Vector2 directionToTarget = targetPosition - m_CurrentPosition;
        float distance = directionToTarget.magnitude;

        m_CombinedSpeed = m_Manager.m_Entity.m_MaxSpeed + m_EvadingEntity.m_MaxSpeed;

        if (distance > m_EvadeRadius || m_CombinedSpeed <= 0f)
        {
            m_DesiredVelocity = Vector2.zero;
            m_Steering = Vector2.zero;
            return Vector2.zero;
        }

        float predictionTime = distance / m_CombinedSpeed;
        Vector2 predictedTargetPosition = targetPosition + (m_EvadingEntity.m_Velocity * predictionTime);
        Vector2 evadeDirection = m_CurrentPosition - predictedTargetPosition;

        m_DesiredVelocity = evadeDirection.normalized * m_Manager.m_Entity.m_MaxSpeed;
        m_Steering = m_DesiredVelocity - m_Manager.m_Entity.m_Velocity;

        return m_Steering * m_Weight;
    }


    protected override void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            if (m_Debug_ShowDebugLines && m_Active && m_Manager.m_Entity)
            {
                Gizmos.color = m_Debug_RadiusColour;
                Gizmos.DrawWireSphere(transform.position, m_EvadeRadius);

                base.OnDrawGizmosSelected();
            }
        }
    }
}
