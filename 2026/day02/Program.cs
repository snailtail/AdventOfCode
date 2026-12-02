Dictionary<char, int> patternPositions = new Dictionary<char, int> { { 'r', 1 }, { 'o', 2 }, { 'y', 3 }, { 'g', 4 }, { 'b', 5 }, { 'v', 6 } };
List<char> program = File.ReadAllText("testinput.txt").ToCharArray().ToList<char>();

int getDistance(char fromColor, char toColor)
{
    int fromPosition = patternPositions[fromColor];
    int toPosition = patternPositions[toColor];
    int theDistance;
    if (toPosition > fromPosition)
    {
        theDistance = toPosition - fromPosition;
    }
    else
    {
        theDistance = patternPositions.Count - fromPosition + toPosition;
    }
    return theDistance;
}


void part1()
{
    char currentColor = 'r';
    int totalDistance = 0;
    foreach (char c in program)
    {
        if (patternPositions.ContainsKey(c))
        {
            totalDistance += getDistance(currentColor, c);
            currentColor = c;
        }
        else
        {
            Console.WriteLine($"Invalid color code: {c}");
        }
    }
    Console.WriteLine($"Part 1: {totalDistance}");
}
//  För del 2. Sortera cykliskt bakåt från 'r': r, v, b, g, y, o
// (samma färg = längst avstånd, sedan index-1, index-2, ... med wrap-around)
List<char> sortedProgram = program
    .Where(patternPositions.ContainsKey)
    .OrderBy(c => (1 - patternPositions[c] + 6) % 6)
    .ToList();

void part2()
{
    int totalDistance = 0;
    char currentColor = 'r';
    foreach (char nextColor in sortedProgram)
    {
        totalDistance += getDistance(currentColor, nextColor);
        currentColor = nextColor;
    }
    Console.WriteLine($"Part 2: {totalDistance}");
}

part1();
part2();