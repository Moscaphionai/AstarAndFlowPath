using System.Collections.Generic;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;

public class Octree
{
    public OctreeNode rootNode;
    public List<OctreeNode> emptyLeaves = new List<OctreeNode>();

    public Graph navigationGraph;

    /*初始化时进行优化

    */
    public Octree(GameObject[] gameObjects, float minNodeSize, Graph naviGraph)
    {
        Bounds bounds = new Bounds(); //AABB
        navigationGraph = naviGraph;

        foreach (var go in gameObjects)
        {
            bounds.Encapsulate(go.GetComponent<Collider>().bounds);
        }

        float maxSize = Mathf.Max(new float[] { bounds.size.x, bounds.size.y, bounds.size.z });
        Vector3 sizeVector = new Vector3(maxSize, maxSize, maxSize) * 0.5f; //0.5f => 1.0f,得到更大的box以获得更多细节
        bounds.SetMinMax(bounds.center - sizeVector, bounds.center + sizeVector);

        rootNode = new OctreeNode(bounds, minNodeSize, null);
        AddObject(gameObjects);
        GetEmptyLeaves(rootNode); //相同大小的node相连
        ConnectLeafNodeNeighbours();
        //ProcessExtraConnections();
    }

    private void AddObject(GameObject[] gos)
    {
        foreach (var v in gos)
        {
            rootNode.AddObject(v);
        }
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="goal"></param>
    /// <returns>nodeID which contains goal </returns>
    public int AddDestination(Vector3 goal)
    {
        return FindBindingNode(rootNode, goal);
    }
    public int FindBindingNode(OctreeNode node, Vector3 position)
    {
        int found = -1;
        if (node == null) return -1;
        if (node.children == null)
        {
            if (node.nodeBounds.Contains(position) && node.containedObjects.Count == 0) //!!!
            {
                return node.id;
            }
        }
        else
        {
            foreach (var v in node.children)
            {
                found = FindBindingNode(v, position);
                if (found != -1) break;
            }
        }

        return found;
    }

    private void GetEmptyLeaves(OctreeNode n)
    {
        if (n == null) return;
        if (n.children == null)
        {
            if (n.containedObjects.Count == 0)
            {
                emptyLeaves.Add(n);
                navigationGraph.AddNode(n);
            }
        }
        else
        {
            for (int i = 0; i < 8; i++)
            {
                GetEmptyLeaves(n.children[i]);
                //穷尽加边，被优化了
                /*for (int j = 0; j < 8; j++)
                {
                    if (i != j)
                    {
                        navigationGraph.AddEdge(n.children[i], n.children[j]);
                    }
                }*/
            }
        }
    }

    //穷举连接边，被优化了
    public void ProcessExtraConnections()
    {
        Dictionary<int, int> subGraphConnections = new Dictionary<int, int>();
        foreach (var i in emptyLeaves)
        {
            foreach (var j in emptyLeaves)
            {
                if (i.id != j.id && i.parent.id != j.parent.id)
                {
                    RaycastHit hitInfo;
                    Vector3 direction = j.nodeBounds.center - i.nodeBounds.center;
                    float accuracy = 0.5f;
                    /*tips:
                     SphereCast函数在collider与初始的球体有重叠时，不能正确判断*/
                    if (!Physics.SphereCast(i.nodeBounds.center, accuracy, direction, out hitInfo))
                    {
                        if (subGraphConnections.TryAdd(i.parent.id, j.parent.id)) //reduce Edges
                        {
                            navigationGraph.AddEdge(i, j);
                        }
                    }
                }
            }
        }
    }

    //如果两个node，为空且相邻，则构成edge
    private void ConnectLeafNodeNeighbours()
    {
        //dirRays,用于check邻居
        List<Vector3> rays = new List<Vector3>()
        {
            new Vector3(1, 0, 0),
            new Vector3(-1, 0, 0),
            new Vector3(0, 1, 0),
            new Vector3(0, -1, 0),
            new Vector3(0, 0, 1),
            new Vector3(0, 0, -1)
        };
        foreach (var i in emptyLeaves)
        {
            List<OctreeNode> neighbours = new List<OctreeNode>();
            foreach (var j in emptyLeaves)
            {
                if (i.id == j.id) continue;
                foreach (var r in rays)
                {
                    Ray ray = new Ray(i.nodeBounds.center, r);
                    float maxLength = i.nodeBounds.size.y / 2.0f + 0.01f;
                    if (j.nodeBounds.IntersectRay(ray, out float hitLength))
                    {
                        if (hitLength < maxLength)
                        {
                            neighbours.Add(j);
                        }
                    }
                }
            }

            //相邻连接成edge
            foreach (var n in neighbours)
            {
                navigationGraph.AddEdge(i, n);
            }
        }
    }


}