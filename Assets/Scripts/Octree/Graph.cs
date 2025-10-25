using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 双向图，多个AI使用同一张图时需要分层
/// </summary>
public class Graph
{
    public List<Edge> edges = new List<Edge>(); //边
    public List<Node> nodes = new List<Node>(); //导航节点

    public Graph()
    {
    }

    public void AddNode(OctreeNode n)
    {
        if (FindNode(n.id) == null)
        {
            Node node = new Node(n);
            nodes.Add(node);
        }
    }

    public void AddEdge(OctreeNode fromNode, OctreeNode toNode)
    {
        Node from = FindNode(fromNode.id);
        Node to = FindNode(toNode.id);
        if (from != null && to != null)
        {
            Edge e = new Edge(from, to);
            edges.Add(e);
            from.edgeList.Add(e);
            Edge f = new Edge(to, from);
            edges.Add(f);
            to.edgeList.Add(f);
        }
    }

    public Node FindNode(int nodeID)
    {
        return nodes.Find(v => v.octreeNode.id == nodeID);
    }

    public void Draw()
    {
        foreach (var v in edges)
        {
            Debug.DrawLine(
                v.startNode.octreeNode.nodeBounds.center,
                v.endNode.octreeNode.nodeBounds.center,
                Color.red);
        }

        foreach (var v in nodes)
        {
            Gizmos.color = new Color(1, 0, 1);
            Gizmos.DrawWireSphere(v.octreeNode.nodeBounds.center, 0.25f);
        }
    }

    /// <summary>
    /// A*寻路,仅负责path的构建
    /// </summary>
    /// <returns>是否联通</returns>
    public bool AStar(OctreeNode startNode, OctreeNode endNode, List<Node> pathList)
    {
        pathList.Clear();
        Node start = FindNode(startNode.id);
        Node end = FindNode(endNode.id);
        if (start == null || end == null)
        {
            return false;
        }

        // 重置所有节点状态
        foreach (Node node in nodes)
        {
            node.g = float.MaxValue;
            node.h = 0;
            node.f = float.MaxValue;
            node.cameForm = null;
        }

        List<Node> open = new List<Node>(); //储存可以访问的node
        List<Node> closed = new List<Node>(); //储存不能/已经访问的node
        float tentative_g_score = 0; //可能的cost
        bool tentative_is_better; //是否可能更优

        start.g = 0;
        start.h = Vector3.SqrMagnitude(startNode.nodeBounds.center - endNode.nodeBounds.center);
        start.f = start.g + start.h;
        open.Add(start);

        while (open.Count > 0)
        {
            //best-first-search
            int i = LowestF(open);
            var cur = open[i];
            if (cur.octreeNode.id == endNode.id) //到达终点
            {
                ReConstructPath(start, end, pathList);
                return true;
            }

            open.RemoveAt(i);
            closed.Add(cur);

            //呃呃，只能从边到达另一个node
            foreach (var e in cur.edgeList)
            {
                Node neighbour = e.endNode;

                if (closed.Contains(neighbour)) //跳过已访问的节点
                    continue;

                // 计算从起点通过cur到neighbour的代价
                tentative_g_score = cur.g +
                                    Vector3.SqrMagnitude(neighbour.octreeNode.nodeBounds.center
                                                         - cur.octreeNode.nodeBounds.center);
                
                // 检查neighbour是否在open列表中
                if (!open.Contains(neighbour)) //未尝试过的node
                {
                    open.Add(neighbour);
                    tentative_is_better = true;
                }
                else if (tentative_g_score < neighbour.g) //已尝试过且找到更优路径
                {
                    tentative_is_better = true;
                }
                else
                {
                    tentative_is_better = false;
                }

                if (tentative_is_better) //可能更优
                {
                    neighbour.cameForm = cur;
                    neighbour.g = tentative_g_score;
                    // 计算从neighbour到终点的距离
                    neighbour.h = Vector3.SqrMagnitude(neighbour.octreeNode.nodeBounds.center -
                                                       endNode.nodeBounds.center);
                    neighbour.f = neighbour.g + neighbour.h;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// 构建路径
    /// </summary>
    /// <param name="startId"></param>
    /// <param name="endId"></param>
    /// <param name="pathList"></param>
    private void ReConstructPath(Node startId, Node endId, List<Node> pathList)
    {
        pathList.Clear();
        pathList.Add(endId);
        var p = endId.cameForm;
        while (p != startId && p != null)
        {
            pathList.Insert(0, p);
            p = p.cameForm;
        }

        pathList.Insert(0, startId);
    }
    
    private int LowestF(List<Node> l)
    {
        float lowestF = float.MaxValue;
        int index = 0;
        for (int i = 0; i < l.Count; i++)
        {
            if (l[i].f < lowestF)
            {
                lowestF = l[i].f;
                index = i;
            }
        }
        return index;
    }
}