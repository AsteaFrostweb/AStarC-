using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;
using static Program;

namespace AStarPathfinding
{
    internal class Grid
    {
        public const char WALL = '■';
        public const char EMPTY = '.';
        public const char PATH = '●';
        public const char START = '#';
        public const char END = 'X';
        public char[,] values { get; private set; }
        public int size { get; private set; }
        public Grid(int _size) 
        {
            size = _size;
            values = new char[size, size];
        }
        public Grid(string[] lines) 
        {
            int tempSize = lines[0].Length;
            int lineCount = lines.Length;

            if (lineCount != tempSize) 
            {
                Console.WriteLine("Unable to construct grid from string array. Lengths are no equal");
                return;
            }

            values = new char[tempSize, tempSize];
            int count = tempSize;
            foreach (string line in lines) 
            {
                char[] c = line.ToCharArray();

               
                if (c.Length != tempSize || c.Length != lineCount) 
                {
                    Console.WriteLine("Unable to construct grid from string array. Lengths are no equal");
                    return;
                }
                
                for (int i = 0; i < tempSize; i++) 
                {
                    values[i, count - 1] = c[i];
                }

                count--;
            }

            size = tempSize;
        }

        public void DrawGrid() 
        {
            Console.WriteLine("Drawing grid of size: " + size);
            for (int y = size -1; y >= 0; y--) 
            {
                string line = "";
                for (int x = 0; x < size; x++) 
                {
                    //Console.WriteLine($"Line += values[x,y]({values[x, y]})  x={x}   size:" + size);
                    char append = x == (size - 1) ? new char() : ' ';
                    line += values[x, y].ToString() +  append;
                }
                Console.WriteLine(line);
            }
        }

        public void DrawPathOnGrid(Pathfinding.Path path) 
        {
            for (int i = 0; i < path.path.Length; i++) 
            {
                char nodeChar = PATH;
                if (i == 0)
                {
                    nodeChar = START;
                    //Console.WriteLine($"Assigning start node to position:" + path.path[i].position.ToString());
                }
                else if (i == path.path.Length - 1)
                {
                    nodeChar = END;
                    //Console.WriteLine($"Assiging end char at position {path.path[i].position.ToString()}");
                }
                Int2 nodePos = path.path[i].position;

                //Console.WriteLine($"Setting node at position{nodePos.ToString()} to value {nodeChar}");
                values[nodePos.x, nodePos.y] = nodeChar;
            }
        }
    }
}
