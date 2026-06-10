namespace LE_02_04.Controller;

public class PointHandler
{
    private static int _points = 0;

    public static int AddPoints()
    {
        _points += 3;
        Console.WriteLine($"Sie haben 3 Punkte erhalten");
        return _points;
    }

    public static int SubtractPoints()
    {
        _points--;
        Console.WriteLine($"Sie haben 1 Punkte verloren");
        return _points;
    }

    public static string DisplayPoints()
    {
        string pointReturn = $"Ihr Punktestand ist: {_points}";
        
       return pointReturn;
    }
}