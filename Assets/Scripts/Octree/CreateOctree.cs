using System;
using UnityEngine;

public class CreateOctree : MonoBehaviour
{
    public Octree _octree;
    public GameObject[] gameObjects;
    public int minSize = 1;
    public Graph wayPoints;

    private void Start()
    {
        UpdateOctree();
    }

    private void Update()
    {
        
    }

    public void UpdateOctree()
    {
        wayPoints = new Graph();
        _octree = new Octree(gameObjects, minSize, wayPoints);
    }
    public void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            _octree.rootNode.Draw();
            _octree.navigationGraph.Draw();
        }
    }
}