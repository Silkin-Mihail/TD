using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    bool isRunning = true;
    Dictionary<Vector2Int, WayPoint> grid = new Dictionary<Vector2Int, WayPoint>();
    Vector2Int[] directions = {
        Vector2Int.up,
        Vector2Int.left,
        Vector2Int.down,
        Vector2Int.right };
    public WayPoint StartPoint;
    Queue<WayPoint> qeueu = new Queue<WayPoint>();
    WayPoint searchPoint;
    public List<WayPoint> path= new List<WayPoint>(),search= new List<WayPoint>();
    public List<WayPoint> GetPath()
    {
        LoadBlocks();
        PathfindAlgorithm();
        return path;
    }
    private void CreatPath(WayPoint endPoint)
    {
        path.Add(endPoint);
        WayPoint previousPoint = endPoint.exploredFrom;
        while (previousPoint != StartPoint)
        {
            path.Add(previousPoint);
            previousPoint = previousPoint.exploredFrom;
        }
        path.Reverse();
    }
    private void PathfindAlgorithm() 
    {
        qeueu.Enqueue(StartPoint);
        while (qeueu.Count > 0 && isRunning==true)
        {
            searchPoint =qeueu.Dequeue();
            CheckForEndPoint();
            ExploreNearPoints();
        }
    }
    private void CheckForEndPoint()
    {
        if (searchPoint.GetBool() == true) { 
            isRunning = false;
            CreatPath(searchPoint);
        }
    }
    private void ExploreNearPoints()
    {
        foreach (Vector2Int direction in directions)
        {
            if (!isRunning) { return; }
            else
            {
                Vector2Int NearPointCoordinates = searchPoint.GetGridPos() + direction;
                if (grid.ContainsKey(NearPointCoordinates))
                {
                    if (!qeueu.Contains(grid[NearPointCoordinates]) && !search.Contains(grid[NearPointCoordinates]))
                    {
                        qeueu.Enqueue(grid[NearPointCoordinates]);
                        search.Add(grid[NearPointCoordinates]);
                        grid[NearPointCoordinates].exploredFrom = searchPoint;
                    }
                }
            }
        }
    }
    private void LoadBlocks()
    {
        var waypoints = FindObjectsOfType<WayPoint>();
        foreach (var waypoint in waypoints)
        {
            if (waypoint.name == (Mathf.RoundToInt(transform.position.x) + ";" + Mathf.RoundToInt(transform.position.z)))
            {
                StartPoint = waypoint;
            }
            if (grid.ContainsKey(waypoint.GetGridPos()))
            {
                Destroy(waypoint);
            }
            else 
            { 
                grid.Add(waypoint.GetGridPos(),waypoint);
            }
        }
    }
}
