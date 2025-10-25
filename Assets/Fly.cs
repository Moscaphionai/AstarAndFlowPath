using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Fly : MonoBehaviour
{
    public float speed = 5; //速度
    public float accuracy = 1f; //精度
    public float rotSpeed = 5f; //角速度

    public int currentWP = 1; //wayPoint索引
    public Vector3 goal; //目的地
    public OctreeNode currentNode; //当前节点

    public GameObject octree;
    public Graph graph; //图
    public List<Node> pathList = new List<Node>(); //导航路径

    private void Start()
    {
        Invoke(nameof(Navigate), 1);
    }

    private void Navigate()
    {
        graph = octree.GetComponent<CreateOctree>().wayPoints;
        currentNode = graph.nodes[currentWP].octreeNode;
        GetRandomDestination();
    }

    private void GetRandomDestination()
    {
        int random = Random.Range(0, graph.nodes.Count);
        graph.AStar(graph.nodes[currentWP].octreeNode, graph.nodes[random].octreeNode, pathList);
        currentWP = 0;
    }

    private void LateUpdate()
    {
        if (graph == null) return;
        if (GetPathLength() == 0 || currentWP == GetPathLength())
        {
            GetRandomDestination();
            return;
        }

        if (Vector3.Distance(GetPathNode(currentWP).nodeBounds.center,
                this.transform.position) <= accuracy) //到达当前节点
        {
            currentWP++;
        }

        if (currentWP < GetPathLength())
        {
            goal = GetPathNode(currentWP).nodeBounds.center;
            currentNode = GetPathNode(currentWP);

            Vector3 lookAtGoal = new Vector3(goal.x, goal.y, goal.z);
            Vector3 direction = lookAtGoal - this.transform.position;

            //平滑插值
            this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.LookRotation(direction),
                Time.deltaTime * rotSpeed); //旋转
            //Translate()沿模型坐标轴的xyz移动，因为在上面调整obj总是面朝goal，所以沿z轴移动就是向前移动
            this.transform.Translate(0, 0, speed * Time.deltaTime); //移动
        }
        else
        {
            GetRandomDestination();
            Debug.Log("Change Goal");
            if (GetPathLength() == 0)
            {
                Debug.Log("No Path");
            }
        }
    }

    private int GetPathLength()
    {
        return pathList.Count;
    }

    private OctreeNode GetPathNode(int index)
    {
        return pathList[index].octreeNode;
    }
}