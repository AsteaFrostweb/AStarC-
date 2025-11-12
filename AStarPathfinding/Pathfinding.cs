using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Program;

namespace AStarPathfinding
{
    internal class Pathfinding
    {
        public struct Path 
        {
            public PathNode[] path;
            public int Steps => path.Length;
        }
        public class PathNode 
        {
            public PathNode(Int2 _position, PathNode _parent, Int2? targetPosition) 
            {
                position = _position;
                parent = _parent;
                

                if (parent == null)
                {
                    gValue = 0;
                }
                else 
                {
                    //Caulcaute the approx distance from parent by assuming any diagonal distance is 14 and non diagonal is 10.
                    //Therefore, if any x or y position line up form parent then we know we can't be diagonal to that parent.
                    int distanceFromParent = (position.x == parent.position.x || position.y == parent.position.y) ? 10 : 14;
                    gValue = parent.gValue + distanceFromParent;
                }

                //Caulcaute heuristic value
                if (targetPosition == null)
                    hValue = 0;
                else
                    hValue = Int2.Distance(position, targetPosition.Value);
            }

          
            public Int2 position { get; set; }
            public PathNode parent { get; set; }

      

            public int hValue { get; set; }
            public int gValue { get; set; }
            public int fValue => hValue + gValue;

        }

        public bool CalculatePath(Int2 startPosition, Int2 endPostion, Grid grid, out Path calculatedPath) 
        {
            calculatedPath = new Path();
            List<PathNode> openList = new List<PathNode>();
            List<PathNode> closedList = new List<PathNode>();

            
            PathNode startNode = new PathNode(startPosition, null, endPostion);
            
            openList.Add(startNode);

            while (openList.Count > 0)
            {
                
                //Find node with lowest F value
                
                PathNode? lowest_fNode = null;
                foreach (PathNode node in openList) 
                {
                    if(lowest_fNode == null)
                        lowest_fNode = node;
                    else if(node.fValue < lowest_fNode.fValue)
                        lowest_fNode = node;
                }

                //Check if lowest f node is null
                if (lowest_fNode == null)
                {
                    Console.WriteLine("Unable to find node with lowest f value. No nodes in list?");
                    return false;
                }
                //Console.WriteLine($"Considering node: {lowest_fNode.position.ToString()}");

                //Check if lowest f Node is the target node!
                if (lowest_fNode.position == endPostion)
                {
                    calculatedPath = FinalizePath(lowest_fNode);
                    Console.WriteLine($"End node found{lowest_fNode.position.ToString()} with lowest f value :" + lowest_fNode.fValue);
                    return true;
                }

                openList.Remove(lowest_fNode);
                closedList.Add(lowest_fNode);

                PathNode[] adjacentNodes = GetAdjacentNodes(lowest_fNode, grid, openList, closedList, endPostion);
                

                foreach (PathNode p in adjacentNodes) 
                {
                    if (closedList.Contains(p) || openList.Contains(p))
                        continue;

                    openList.Add(p);
                }

                
            }

            return false;
        }


        private Path FinalizePath(PathNode p) 
        {
            Path path = new Path();
            List<PathNode> invertedPath = new List<PathNode>();
            invertedPath.Add(p); //add the end node to path

            PathNode parentNode = p.parent;
            PathNode startNode = null;
            while (parentNode != null)
            {
                invertedPath.Add(parentNode);

                if (parentNode.parent == null)
                    startNode = parentNode;

                parentNode = parentNode.parent;
            }
            

            PathNode[] invertedPathArray = invertedPath.ToArray();
            int maxIndex = invertedPath.Count - 1;

            path.path = new PathNode[invertedPath.Count];

            for (int i = 0; i <= maxIndex; i++) 
            {
                int invertedIndex = maxIndex - i;
                path.path[i] = invertedPathArray[invertedIndex];
            }

            return path;
        }

        private PathNode[] GetAdjacentNodes(PathNode parent, Grid grid, List<PathNode> openList, List<PathNode> closedList, Int2 targetPos) 
        {
            //Calcaulte adjacent grid positions
            Int2[] adjacents = new Int2[]
            {
                // y = -1
                new Int2(-1,-1), 
                new Int2(0,-1),
                new Int2(1,-1), 

                // y = 0
                new Int2(-1,0),
                new Int2(1, 0),

                // y = 1
                new Int2(-1,1),
                new Int2(0,1),
                new Int2(1,1),
            };

            //Get all adjacent positions that are within the grid
            List<Int2> adjacentPositions = new List<Int2>();
            foreach (Int2 adjPos in adjacents) 
            {
                Int2 pos = parent.position + adjPos;
                pos = new Int2 (Math.Clamp(pos.x, 0, grid.size - 1), Math.Clamp(pos.y, 0, grid.size - 1));

                if (!adjacentPositions.Any(p => p == pos) && !IsWall(pos, grid)) 
                {
                    adjacentPositions.Add(pos);
                }
            }

            var pathNodes = new List<PathNode>();
         
            foreach(Int2 adjPos in adjacentPositions)
            {               
                if (closedList.Any(pn => pn.position == adjPos))
                    continue;


                PathNode? preExisting = openList.Find(pn => pn.position == adjPos);
                if (preExisting != null)
                {
                    PathNode temp_node = new PathNode(adjPos, parent, targetPos);
                    if (preExisting.gValue > temp_node.gValue)
                        preExisting.gValue = temp_node.gValue;
                    pathNodes.Add(preExisting);
                    continue;
                }

              
                PathNode node = new PathNode(adjPos, parent, targetPos);
                pathNodes.Add(node);               
            }

            return pathNodes.ToArray();
        }

  

        private bool IsWall(Int2 pos, Grid grid)
        {
            //Console.WriteLine($"Evaluating if grid value{pos.ToString()}({grid.values[pos.x, pos.y]}) is equal to {Grid.WALL}: {grid.values[pos.x, pos.y] == Grid.WALL}");
            return grid.values[pos.x, pos.y] == Grid.WALL;
        }
        private bool IsEmpty(Int2 pos, Grid grid)
        {
            return grid.values[pos.x, pos.y] == Grid.EMPTY;
        }
   

    }

   
}
