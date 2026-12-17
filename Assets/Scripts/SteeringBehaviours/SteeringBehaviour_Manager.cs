using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteeringBehaviour_Manager : MonoBehaviour
{
    public MovingEntity m_Entity { get; private set; }
    public float m_MaxForce = 500;
    public float m_RemainingForce;
    public List<SteeringBehaviour> m_SteeringBehaviours;

    public List<SteeringBehaviour> m_ActiveSteeringBehaviours
    {
        get
        {
            List<SteeringBehaviour> activeBehaviours = new List<SteeringBehaviour>();
            foreach (SteeringBehaviour sb in m_SteeringBehaviours)
            {
                if (sb.m_Active)
                {
                    activeBehaviours.Add(sb);
                }
            }
            return activeBehaviours;
        }
    }

    private void Awake()
	{
        m_Entity = GetComponent<MovingEntity>();

        if(!m_Entity)
            Debug.LogError("Steering Behaviours only working on type moving entity", this);
    }

	public Vector2 GenerateSteeringForce()
    {
        return m_ActiveSteeringBehaviours[0].CalculateForce();
    }

    public void EnableExclusive(SteeringBehaviour behaviour)
	{
        if(m_SteeringBehaviours.Contains(behaviour))
		{
            foreach(SteeringBehaviour sb in m_SteeringBehaviours)
			{
                sb.m_Active = false;
			}

            behaviour.m_Active = true;
		}
        else
		{
            Debug.Log(behaviour + " doesn't not exist on object", this);
		}
	}
    public void DisableAllSteeringBehaviours()
    {
        foreach (SteeringBehaviour sb in m_SteeringBehaviours)
        {
            sb.m_Active = false;
        }
    }

    public void AddSteeringBehaviour(SteeringBehaviour behaviour) 
    {
        m_SteeringBehaviours.Add(behaviour);
    }

    public void RemoveSteeringBehaviour(SteeringBehaviour behaviour)
    {
        m_SteeringBehaviours.Remove(behaviour);
    }
}
