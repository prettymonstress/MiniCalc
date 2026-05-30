public class MiniCalc
{

    public float Add(string input)
    {

        var parts = input.Split(',');

        int sum = 0;

        int count = parts.Length;

        foreach (var p in parts)
        {
            var trimmed = p.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                count--;
            }
            else
            {
                sum += int.Parse(p);
            }
        }

        return (count == 0) ? 0 : (sum / count);
    }
}