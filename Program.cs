using DailyExercises;
using DailyExercises.Utils;

class Program
{
    public static void Main()
    {
        var result = ArrayChange.Run([1, 2], [[1, 3], [2, 1], [3, 2]]);
        Console.WriteLine(string.Join(", ", result));
    }
}
