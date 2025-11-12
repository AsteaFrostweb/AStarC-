using AStarPathfinding;
using System.Numerics;
using System.Xml.Schema;

public class Program
{
    public static bool isRunning = true;
    public struct Int2
    {
        public int x;
        public int y;
        public Int2(int _x, int _y)
        {
            x = _x;
            y = _y;
        }
        public override string ToString()
        {
            return $"({x}, {y})";
        }
        public static int Distance(Int2 a, Int2 b) 
        {
            double sqrDistance = Math.Pow(b.x - a.x, 2) + Math.Pow(b.y - a.y, 2);

            return Convert.ToInt32(Math.Sqrt(sqrDistance));
        }
        public static Int2 operator + (Int2 i1, Int2 i2) => new Int2(i1.x + i2.x, i1.y + i2.y);
        public static Int2 operator -(Int2 i1, Int2 i2) => new Int2(i1.x - i2.x, i1.y - i2.y);
        public static bool operator ==(Int2 i1, Int2 i2) 
        {
            if (i1.x == i2.x && i1.y == i2.y) return true;
            else return false;
        }
        public static bool operator !=(Int2 i1, Int2 i2)
        {
            if (i1.x == i2.x && i1.y == i2.y) return false;
            else return true;
        }
    }
    public static string[] BASE_GRID = new string[]
    {
        "...■......",
        ".■.■.■■■■.",
        "■■.■.■..■.",
        ".....■..■.",
        ".■■■■■....",
        ".....■.■■■",
        ".■■■■■....",
        ".....■....",
        "■■■■.■....",
        ".........."
    };


    public static Int2 playerPos = new Int2(0,0);
    public static Int2 targetPos = new Int2(7,7);
    private static Pathfinding pathfinding = new Pathfinding();

    private static Grid g;
    public static async Task Main(string[] args)
    {  
        while (isRunning)
        {
            g = new Grid(BASE_GRID);
            Console.Clear();
            g.DrawGrid();
            Console.WriteLine("Please enter target co-ordinates. EG: '0 5' = (0,5)");
            var input = Console.ReadLine();
            if (ParseCoordinates(input, out var coords))
            {
                MoveTarget(coords);
                if (pathfinding.CalculatePath(playerPos, targetPos, g, out var path))
                {
                    Console.Clear();
                    g.DrawPathOnGrid(path);                    
                    g.DrawGrid();
                }
                else 
                {
                    Console.WriteLine("Unable to find path");
                }
            }
            else 
            {
                Console.WriteLine("Unable to parse coordinates");
            }
            Console.WriteLine("Press enter to go again.");
            Console.ReadLine();
        }

    }

    private static bool ParseCoordinates(string s, out Int2 coords)
    {
        coords = new Int2(0, 0);

        string[] numStrings = s.Split(' ');
        if (numStrings.Length != 2) return false;

        int x, y;
        x = Convert.ToInt32(numStrings[0]);
        y = Convert.ToInt32(numStrings[1]);

        coords = new Int2(x, y);

        return true;
    }
    private static void MoveTarget(Int2 position)
    {
        targetPos = position;
        if (g.values[position.x, position.y] != Grid.WALL)
            g.values[position.x, position.y] = Grid.END;
    }
    private static async Task MoveToTarget()
    {
        while (playerPos != targetPos) 
        {
            await Task.Delay(500);
        }
    }
}