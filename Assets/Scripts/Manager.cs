using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Manager : MonoBehaviour
{
    public static Manager Instance;

    public CreateOctree createOctree;
    public GameObject cubePrefab;
    public GameObject min;
    public GameObject max;
    private Bounds _bounds;

    private int _number = 10;
    public int size;
    public int number
    {
        get { return _number; }
        set
        {
            if (_number != value)
            {
                _cubes = new GameObject[value];
                while ( Utils.GOIndex < value)
                {
                    TrySpawnCube();
                }
                _number = value;
                createOctree.gameObjects = _cubes;
                createOctree.UpdateOctree();
            }
        }
    }

    private GameObject[] _cubes;
    private List<Vector3> occupiedPositions = new List<Vector3>(); // 已占用的位置列表  
    private void Awake()
    {
        Manager.Instance = this;
    }

    void Start()
    {
        _bounds.SetMinMax(min.transform.position, max.transform.position);
        _cubes = new GameObject[number];
    }
    
    void Update()
    {
        number = size;
    }
    private void TrySpawnCube()  
    {  
        Vector3 position;
        bool isOverlapping;
        do  
        {  
            // 生成一个随机的位置  
            position = new Vector3(  
                Random.Range(_bounds.min.x, _bounds.max.x),  
                Random.Range(_bounds.min.y, _bounds.max.y),  
                Random.Range(_bounds.min.z, _bounds.max.z)  
            );  
  
            // 简单的检查是否与已存在的Cube重叠（这里假设Cube的size是1x1x1）  
            isOverlapping = false;  
            foreach (var pos in occupiedPositions)  
            {  
                if (Vector3.Distance(pos, position) < 0.5f) // 假设Cube的半径是0.5（即边长的一半）  
                {  
                    isOverlapping = true;  
                    break;  
                }  
            }  
  
            // 如果重叠，则继续循环  
        } while (isOverlapping);  
  
        // 添加Cube到场景并更新已占用的位置列表  
        GameObject newCube = Instantiate(cubePrefab, position, Quaternion.identity);  
        occupiedPositions.Add(position);
        _cubes[Utils.GOIndex++] = newCube;
    }  
}
