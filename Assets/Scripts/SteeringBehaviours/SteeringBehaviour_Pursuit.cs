using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteeringBehaviour_Pursuit : SteeringBehaviour
{

    [Header("Pursuit Properties")]
    [Header("Settings")]
    public MovingEntity m_PursuingEntity;

    public Vector2 m_CurrentPosition;

    public Vector2 m_TargetPosition;

    public float m_CombinedSpeed;

    public override Vector2 CalculateForce()
    {
        if (m_PursuingEntity)
        {
            m_CurrentPosition = m_Manager.m_Entity.transform.position;
            Vector2 targetPosition = m_PursuingEntity.transform.position;

            Vector2 directionToTarget = targetPosition - m_CurrentPosition;

            m_CombinedSpeed = m_Manager.m_Entity.m_MaxSpeed += m_PursuingEntity.m_MaxSpeed;

            float m_PredictionTime = 0f;
            if (m_CombinedSpeed > 0f)
            {
                m_PredictionTime = directionToTarget.magnitude / m_CombinedSpeed;
            }
            

            m_DesiredVelocity = m_TargetPosition - m_CurrentPosition;
            m_DesiredVelocity.Normalize();
            m_DesiredVelocity *= m_Manager.m_Entity.m_MaxSpeed;
            m_Steering = m_DesiredVelocity - m_Manager.m_Entity.m_Velocity;
            return m_Steering * m_Weight;
        }


        return Vector2.zero;
    }
}
