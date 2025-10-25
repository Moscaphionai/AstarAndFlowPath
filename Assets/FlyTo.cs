using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyTo : MonoBehaviour
{
    public float speed = 20.0f;
    public float accuracy = 1.0f;
    public float rotSpeed = 15.0f;

    public int currentWP = 0;
    public Vector3 goal;

    public GameObject octree;
    public Graph graph;
    public Octree ot;
    public List<Node> pathList = new List<Node>();

    public GameObject goalPos;

    private void Start()
    {
        Invoke(nameof(Navigate), 1);
    }

    private void Navigate()
    {
        graph = octree.GetComponent<CreateOctree>().wayPoints;
        ot = octree.GetComponent<CreateOctree>()._octree;
    }

    private void Update()
    {
        if (ot == null) return;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 pos = goalPos.transform.position;
            int i = ot.AddDestination(goal);
            if (i == -1)
            {
                Debug.Log("Destination not found in Octree");
                return;
            }

            Node finalNode = new Node(new OctreeNode(new Bounds(pos, new Vector3(1, 1, 1)), 1, null));
            NavigateTo(i, finalNode);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="destination">图中的目标node</param>
    /// <param name="finalGoal">最终goal物体，只是被封装成node</param>
    private void NavigateTo(int destination, Node finalGoal)
    {
        Node startNode = FindClosestNode(this.transform.position);
        
        Node destinationNode = graph.FindNode(destination);
        graph.AStar(startNode.octreeNode, destinationNode.octreeNode, pathList);
        currentWP = 0;
        pathList.Add(finalGoal);
    }

    private int GetPathLength()
    {
        return pathList.Count;
    }

    private OctreeNode GetPathNode(int index)
    {
        return pathList[index].octreeNode;
    }

    //move everything here
    private void LateUpdate()
    {
        if (graph == null) return;
        if (GetPathLength() == 0 || currentWP == GetPathLength())
        {
            return;
        }

        if (Vector3.Distance(GetPathNode(currentWP).nodeBounds.center, this.transform.position) <= accuracy)
        {
            currentWP++;
        }

        if (currentWP < GetPathLength())
        {
            goal = GetPathNode(currentWP).nodeBounds.center;
            Vector3 lookAtGoal = new Vector3(goal.x, goal.y, goal.z);
            Vector3 direction = lookAtGoal - this.transform.position;

            this.transform.rotation =
                Quaternion.Slerp(this.transform.rotation, Quaternion.LookRotation(direction),
                    Time.deltaTime * rotSpeed);
            this.transform.Translate(0, 0, Time.deltaTime * speed);
        }
        else
        {
            if (GetPathLength() == 0)
            {
                return;
            }
        }
    }
    
    
    private Node FindClosestNode(Vector3 position)
    {
        // 遍历Graph中的所有节点，找到与当前物体位置最近的节点
        Node closestNode = null;
        float closestDistanceSqr = Mathf.Infinity;
        /*
        foreach (Node node in graph.nodes)
        {
            if (node.octreeNode.nodeBounds.Contains(position))
            {
                closestNode = node;
                break;
            }
        }

        if (closestNode == null)
        {
            Debug.LogWarning("obj is not in empty node");
        }
        else
        {
            return closestNode;
        }
        */
        
        foreach (Node node in graph.nodes)
        {
            float distanceSqr = (node.octreeNode.nodeBounds.center - position).sqrMagnitude;
        
            if (distanceSqr < closestDistanceSqr)
            {
                closestNode = node;
                closestDistanceSqr = distanceSqr;
            }
        }
    
        return closestNode;
    }
}