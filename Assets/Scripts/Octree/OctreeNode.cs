using System.Collections.Generic;
using UnityEngine;

public struct OctreeObject
{
    public Bounds bounds;
    public GameObject gameObject;

    public OctreeObject(GameObject go)
    {
        bounds = go.GetComponent<Collider>().bounds;
        gameObject = go;
    }
}
/// <summary>
/// 基于八叉树遍历空间，所有的obj保存在叶子节点
/// </summary>
public class OctreeNode
{
    public int id;
    public Bounds nodeBounds;
    private Bounds[] _childBounds;
    public OctreeNode[] children = null;
    private float _minSize;
    public List<OctreeObject> containedObjects = new List<OctreeObject>();
    public OctreeNode parent;

    public OctreeNode(Bounds b, float minNodeSize, OctreeNode p)
    {
        id = Utils.IDNum++;
        nodeBounds = b;
        _minSize = minNodeSize;
        parent = p;
        
        float quarter = nodeBounds.size.y / 4f;
        float childLength = nodeBounds.size.y / 2f;
        Vector3 childSize = new Vector3(childLength, childLength, childLength);
        //提前创建子空间，用于判断子空间是否完全包含bounds，来决定是否继续细分
        _childBounds = new Bounds[8];
        _childBounds[0] = new Bounds(nodeBounds.center + new Vector3(quarter, quarter, quarter), childSize);
        _childBounds[1] = new Bounds(nodeBounds.center + new Vector3(-quarter, quarter, quarter), childSize);
        _childBounds[2] = new Bounds(nodeBounds.center + new Vector3(quarter, -quarter, quarter), childSize);
        _childBounds[3] = new Bounds(nodeBounds.center + new Vector3(quarter, quarter, -quarter), childSize);
        _childBounds[4] = new Bounds(nodeBounds.center + new Vector3(-quarter, -quarter, quarter), childSize);
        _childBounds[5] = new Bounds(nodeBounds.center + new Vector3(-quarter, quarter, -quarter), childSize);
        _childBounds[6] = new Bounds(nodeBounds.center + new Vector3(quarter, -quarter, -quarter), childSize);
        _childBounds[7] = new Bounds(nodeBounds.center + new Vector3(-quarter, -quarter, -quarter), childSize);
    }

    public void AddObject(GameObject go)
    {
        DivideAndAdd(go);
    }

    public void DivideAndAdd(GameObject go)
    {
        OctreeObject octObj = new OctreeObject(go);
        if (nodeBounds.size.y <= _minSize)
        {
            containedObjects.Add(octObj);
            return;
        }
        children ??= new OctreeNode[8];
        bool isDivide = false;
        for (int i = 0; i < 8; i++)
        {
            children[i] ??= new OctreeNode(_childBounds[i], _minSize, this);
            //两种方法获得更高的精度，1.
            //2.if (_childBounds[i].Contains(octObj.bounds.min) &&_childBounds[i].Contains(octObj.bounds.max))
            //then提高子节点的包围盒，使它们部分重叠。
            if (_childBounds[i].Intersects(octObj.bounds)) 
            {
                isDivide = true;
                children[i].DivideAndAdd(go);
            }
        }
        if (isDivide == false) //任意一个子空间不能相交obj，则归还给父节点
        {
            containedObjects.Add(octObj);
            children = null;
        }
    }

    public void Draw()
    {
        Gizmos.color = new Color(0, 1, 0);
        Gizmos.DrawWireCube(nodeBounds.center, nodeBounds.size);
        Gizmos.color = new Color(1, 1, 0);
        foreach (var v in containedObjects)
        {
            Gizmos.DrawCube(v.bounds.center, v.bounds.size);
        }
        if (children != null)
        {
            foreach (var v in children)
            {
                v?.Draw();
            }
        }
        else if (containedObjects.Count != 0)
        {
            Gizmos.color = new Color(0, 0, 1, 0.25f);
            Gizmos.DrawCube(nodeBounds.center, nodeBounds.size);
        }
    }
}
