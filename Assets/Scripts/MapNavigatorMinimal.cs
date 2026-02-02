using System.Collections.Generic;
using UnityEngine;

public class MapNavigator : MonoBehaviour
{
    private Vector3 startClick = Vector3.zero;
    private Vector3 endClick = Vector3.zero;
    private bool waitingForEnd = false;

    private List<Waypoint> currentPath = new List<Waypoint>();

    public void AddClickPosition(Vector3 pos)
    {
        if (!waitingForEnd)
        {
            startClick = pos;
            waitingForEnd = true;
            currentPath.Clear();
            Debug.Log($"START Position Activated: {pos}");
        }
        else
        {
            endClick = pos;
            waitingForEnd = false;
            Debug.Log($"END Position Recorded: {pos} — now right-click → Find Path on the Mapclick floor your on, to view path check scene.. unity bugging");
        }
    }

    [ContextMenu("Find Path")]
    public void ComputePath()
    {
        if (startClick == Vector3.zero || endClick == Vector3.zero)
        {
            Debug.LogWarning("Need two clicks first");
            return;
        }

        Waypoint startNode = GetClosestWaypoint(startClick);
        Waypoint endNode = GetClosestWaypoint(endClick);

        if (startNode == null || endNode == null)
        {
            Debug.LogWarning("No waypoint near start or end");
            return;
        }

        currentPath = AStar(startNode, endNode);

        if (currentPath.Count > 0)
        {
            Debug.Log($"Shortest path found — {currentPath.Count} waypoints");
        }
        else
        {
            Debug.LogWarning("No path found");
        }
    }

    private Waypoint GetClosestWaypoint(Vector3 pos)
    {
        Waypoint closest = null;
        float minDist = float.MaxValue;

        foreach (Waypoint wp in FindObjectsOfType<Waypoint>())
        {
            if (wp == null) continue;
            float dist = Vector3.Distance(pos, wp.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = wp;
            }
        }
        return closest;
    }

    // A* — finds shortest path by real distance Grok wrote this
    private List<Waypoint> AStar(Waypoint start, Waypoint goal)
    {
        if (start == goal) return new List<Waypoint> { start };

        var openSet = new List<Waypoint> { start };
        var cameFrom = new Dictionary<Waypoint, Waypoint>();
        var gScore = new Dictionary<Waypoint, float> { [start] = 0 };
        var fScore = new Dictionary<Waypoint, float> { [start] = Heuristic(start, goal) };

        while (openSet.Count > 0)
        {
            
            Waypoint current = openSet[0];
            float lowestF = fScore[current];
            foreach (var node in openSet)
            {
                if (fScore[node] < lowestF)
                {
                    lowestF = fScore[node];
                    current = node;
                }
            }

            if (current == goal)
            {
                
                var path = new List<Waypoint>();
                var step = goal;
                while (step != null)
                {
                    path.Insert(0, step);
                    cameFrom.TryGetValue(step, out step);
                }
                return path;
            }

            openSet.Remove(current);

            foreach (Waypoint neighbor in current.neighbors)
            {
                if (neighbor == null) continue;

                float tentativeG = gScore[current] + Vector3.Distance(current.transform.position, neighbor.transform.position);

                if (!gScore.ContainsKey(neighbor) || tentativeG < gScore[neighbor])
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    fScore[neighbor] = tentativeG + Heuristic(neighbor, goal);

                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }

        return new List<Waypoint>(); 
    }

    private float Heuristic(Waypoint a, Waypoint b)
    {
        return Vector3.Distance(a.transform.position, b.transform.position);
    }

    
    void OnDrawGizmos()
    {
        if (startClick != Vector3.zero)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(startClick, 0.5f);
        }

        if (endClick != Vector3.zero)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(endClick, 0.5f);
        }

        if (currentPath.Count == 0) return;

        Gizmos.color = Color.green;

        Gizmos.DrawLine(startClick, currentPath[0].transform.position);

        for (int i = 0; i < currentPath.Count - 1; i++)
        {
            Gizmos.DrawLine(currentPath[i].transform.position, currentPath[i + 1].transform.position);
        }

        Gizmos.DrawLine(currentPath[currentPath.Count - 1].transform.position, endClick);
    }

    // Game view
    void Update()
    {
        if (currentPath.Count == 0) return;

        Color c = new Color(0f, 1f, 0f, 1f);

        Debug.DrawLine(startClick, currentPath[0].transform.position, c, 999f, false);

        for (int i = 0; i < currentPath.Count - 1; i++)
        {
            Debug.DrawLine(currentPath[i].transform.position, currentPath[i + 1].transform.position, c, 999f, false);
        }

        Debug.DrawLine(currentPath[currentPath.Count - 1].transform.position, endClick, c, 999f, false);
    }
}