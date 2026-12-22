using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : BaseEntity
{
	private NavMeshAgent agent;
	//private Transform player;
	[SerializeField] private Transform billboardHealthBar;

	//Патруль
	private Vector3 walkPoint;
	private bool walkPointSet = false;
	[SerializeField] private float walkPointRange = 10;
	private float moveTime = 0;
	
	[SerializeField] private float moveReachTime = 50;
    [SerializeField] private float moveRandomTime = 5;
	private float moveDefroldTime = 0;

    [SerializeField] private Transform pointsRoot; // точки патрулирования 

    [SerializeField] private LayerMask groundMask;
	//Стейты поведения
	private bool playerInSightRange, playerInAttackRange = false;
	[SerializeField] private float sightRange = 15;
	//[SerializeField] private float sightRangeEasy = 15;
	//[SerializeField] private float sightRangeMedium = 15;
	//[SerializeField] private float sightRangeHard = 15;
	[SerializeField] private float attackRange = 7;
    [SerializeField] private float hemiSphereAngle = 30; //угол видимости 
    [SerializeField] private LayerMask playerMask;

    List<Transform> allPoints = new List<Transform>();
    int index = 0;


    public override void Awake()
	{
		base.Awake();
		agent = this.GetComponent<NavMeshAgent>();
		//agent.speed = 1;
		//player = GameObject.Find("ThirdPersonPlayer").transform;
		if (pointsRoot != null)
		{
			pointsRoot.GetComponentsInChildren(true, allPoints);
			allPoints.RemoveAt(0);
		}
    }

	void Update()
	{
		playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerMask);
		playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerMask);
		Patrolling();
		
		//if (!playerInSightRange && !playerInAttackRange) Patrolling();
		//if (playerInSightRange && !playerInAttackRange) ChasePlayer();
		//if (playerInSightRange && playerInAttackRange) Attack();
		//if (AppData.Player)
		//{
		//	//billboardHealthBar?.LookAt(AppData.Player);
		//	//billboardHealthBar.GetComponent<BillboardHealthBar>().UpdateHP(Health, MaxHealth);
		//}
	}

	private void Patrolling()
	{
        moveTime += Time.deltaTime;
        if (!walkPointSet)
		{
            
            if (pointsRoot != null)
			{
                GetNextPatrolWay();
				moveDefroldTime = moveReachTime;
            }
			else
			{
                SearchWalkPoint();
				moveDefroldTime = moveRandomTime;
            }
		}
           
		else
        {
			
			//Debug.Log($"moveTime = {moveTime}");
			agent.SetDestination(walkPoint);
			Vector3 reachDistanceVector = transform.position - walkPoint;
			reachDistanceVector.y = 0;
			//Debug.Log($"reachDistance = {reachDistanceVector.magnitude}");
			//if (reachDistanceVector.magnitude < 1)
			//	walkPointSet = false;
			if (reachDistanceVector.magnitude < 1 || moveTime > moveDefroldTime)
			{
				walkPointSet = false;
				moveTime = 0;
			}

		}
	}

	private void SearchWalkPoint()
	{
		float randomX = UnityEngine.Random.Range(-walkPointRange, walkPointRange);
		float randomZ = UnityEngine.Random.Range(-walkPointRange, walkPointRange);
		Vector3 curPosition = transform.position;
		walkPoint = new Vector3(curPosition.x + randomX, curPosition.y, curPosition.z + randomZ);
		//walkPointSet = true;
		//Debug.Log($"walkPoint = {walkPoint}");
		bool rayUp = Physics.Raycast(walkPoint, transform.up, out RaycastHit upHitInfo, 100f, groundMask);
		bool rayDown = rayDown = Physics.Raycast(walkPoint, -transform.up, out RaycastHit downHitInfo, 100f, groundMask);

		if (rayUp)
			walkPoint = upHitInfo.point;
		else if (rayDown)
			walkPoint = downHitInfo.point;

		if (rayUp || rayDown)
			walkPointSet = true;
	}
	private void ChasePlayer()
	{
		if (AppData.Player == null)
			return;
		agent.SetDestination(AppData.Player.position);
		transform.LookAt(AppData.Player);
	}
	public override void Attack()
	{
		if (AppData.Player == null)
			return;
		agent.SetDestination(transform.position);
		transform.LookAt(AppData.Player);

		base.Attack();
	}

	private void GetNextPatrolWay()
	{

		Vector3 curPosition = allPoints[index].transform.position;
		walkPoint = new Vector3(curPosition.x, curPosition.y, curPosition.z);
		//Debug.Log(curPosition);
		Debug.Log(allPoints[index].gameObject.name);


		index++;
		if (index >= allPoints.Count)
			index = 0;

		walkPointSet = true;
	}
    Vector3 directionToTarget;
    private bool PlayerInSightRenge()
    {

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, sightRange, playerMask);
        foreach (var hitCollider in hitColliders)
        {
            directionToTarget = hitCollider.transform.position - transform.position;
            if (Vector3.Angle(transform.forward, directionToTarget) < hemiSphereAngle)
            {
                return true;
            }
        }

        return false;
    }
    private void OnDrawGizmos()
    {
        if (Vector3.Angle(transform.forward, directionToTarget) < hemiSphereAngle)
            Gizmos.color = Color.green;
        else
            Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, directionToTarget);

        Gizmos.color = Color.yellow;

        Vector3 forwardVector = transform.forward * sightRange;
        Quaternion rotationPos = Quaternion.Euler(0, hemiSphereAngle, 0);
        Quaternion rotationNeg = Quaternion.Euler(0, -hemiSphereAngle, 0);
        Vector3 roratedPosVector = rotationPos * forwardVector;
        Vector3 roratedNegVector = rotationNeg * forwardVector;

        Gizmos.DrawRay(transform.position, roratedPosVector);
        Gizmos.DrawRay(transform.position, roratedNegVector);


    }
}