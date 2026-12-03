
string[] readMap() => File.ReadAllText("testinput.txt").Split(Environment.NewLine).ToArray();

void part1()
{
    string[] map = readMap();
    int detectedSquares = 0;
    for(int y1=0; y1 < map.Length; y1++) {
        for(int x=0; x < map[y1].Length; x++) {
            if(map[y1][x] == '#') { // If the current point is a tree
                for(int y2=y1+1; y2 < map.Length; y2++) {
                    if(map[y2][x] == '#') { // If the second point is also a tree
                        detectedSquares+= partOfSquare(x, y1, y2, map) ? 1 : 0;
                    }
                }
            }
        }
    }
    Console.WriteLine($"Part 1 -> Detected squares: {detectedSquares}");
    
}

bool partOfSquare(int x, int y1, int y2, string[] map) {
    // This method receives two points in the map which are top left and bottom left corners of a potential square.
    // It checks the distance between the points, and if there is a tree to the right of both points at that same distance.
    if (x < 0 || y1 < 0 || y1 >= map.Length || x >= map[y1].Length) return false; // Out of bounds
    if (y2 < 0 || y2 >= map.Length) return false; // Out of bounds

    int verticalDistance = y2 - y1;

    int x2 = x + verticalDistance;
    if (x2 >= map[y1].Length) return false; // Out of bounds

    if (map[y1][x2] != '#' || map[y2][x2] != '#') { // Check if both points are trees
        return false;
    }

    return true;
}

part1();

