public class MiniCalc
{

    public float Add(string input)
    {

        var parts = input.Split(',');

        int sum = 0;

        int count = parts.Length;

        foreach (var p in parts)
        {
            p.Trim();
            sum += int.Parse(p); 
        }

        return sum / count;
    }
}