
using System.Collections.Generic;

/// <summary>
/// 适用于图的导航节点
/// </summary>
public class Node
{
    public List<Edge> edgeList = new List<Edge>();
    public Node path = null;
    public OctreeNode octreeNode;
    //g: movement cost
    //h: heuristic
    //f: h+g
    public float f, g, h;
    public Node cameForm;
    public Node(OctreeNode n)
    {
        octreeNode = n;
        path = null;
    }

    public OctreeNode GetOctreeNode()
    {
        return octreeNode;
    }
}
