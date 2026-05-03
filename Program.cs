class StatisticsAssignment
{
    static void Main(string[] args)
    {
        double[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        int n = data.Length;
        double[] sorted = (double[])data.Clone();
        Array.Sort(sorted);

        PrintHeader("PART 1 -- STATISTICAL ANALYSIS");

        Console.WriteLine("n = " + n + " values");
        Console.WriteLine("\nOriginal Data:");
        Console.WriteLine("  " + string.Join(", ", data));
        Console.WriteLine("\nSorted Data:");
        Console.WriteLine("  " + string.Join(", ", sorted));
        Console.WriteLine(new string('-', 55));

        // (i) Mean
        double mean = data.Average();
        Print("(i)    Mean", mean);

        // (ii) Mode
        var modeList = GetMode(data);
        string modeStr = string.Join(", ", modeList.Select(m => m.ToString("F0")));
        Console.WriteLine(string.Format("{0,-40} = {1}", "(ii)   Mode", modeStr));

        // (iii) Median
        double median = GetPercentile(sorted, 50);
        Print("(iii)  Median", median);

        // (iv) Variance (population)
        double variance = data.Average(x => Math.Pow(x - mean, 2));
        Print("(iv)   Variance (Population)", variance);

        // (v) P20
        double p20 = GetPercentile(sorted, 20);
        Print("(v)    P20  (20th Percentile)", p20);

        // (vi) P50
        double p50 = GetPercentile(sorted, 50);
        Print("(vi)   P50  (50th Percentile)", p50);

        // (vii) Q1 -- First Quartile
        double q1 = GetPercentile(sorted, 25);
        Print("(vii)  Q1   (First Quartile / P25)", q1);

        // (viii) Q2 -- Second Quartile
        double q2 = GetPercentile(sorted, 50);
        Print("(viii) Q2   (Second Quartile / P50)", q2);

        // (ix) Q3 -- Third Quartile
        double q3 = GetPercentile(sorted, 75);
        Print("(ix)   Q3   (Third Quartile / P75)", q3);

        // (x) Range
        double range = sorted[n - 1] - sorted[0];
        Print("(x)    Range (Max - Min)", range);

        // (xi) IQR
        double iqr = q3 - q1;
        Print("(xi)   IQR  (Q3 - Q1)", iqr);

        // (xii) Standard Deviation
        double stdDev = Math.Sqrt(variance);
        Print("(xii)  Standard Deviation", stdDev);

        // (xiii) Sum of Absolute Deviations
        double sumDev = data.Sum(x => Math.Abs(x - mean));
        Print("(xiii) Sum |xi - Mean|  (Sum of Deviations)", sumDev);

        // -------------------------------------------------------
        PrintHeader("PART 2 -- OUTLIER DETECTION  (IQR Method)");

        double lowerFence = q1 - 1.5 * iqr;
        double upperFence = q3 + 1.5 * iqr;

        Console.WriteLine("  Q1           = " + q1.ToString("F4"));
        Console.WriteLine("  Q3           = " + q3.ToString("F4"));
        Console.WriteLine("  IQR          = " + iqr.ToString("F4"));
        Console.WriteLine("  Lower Fence  = Q1 - 1.5*IQR = " + lowerFence.ToString("F4"));
        Console.WriteLine("  Upper Fence  = Q3 + 1.5*IQR = " + upperFence.ToString("F4"));

        Console.WriteLine();
        Console.WriteLine(string.Format("  {0,-12} {1,-15} {2}", "Value", "Result", "Reason"));
        Console.WriteLine("  " + new string('-', 55));

        List<double> outliers = new List<double>();

        foreach (double val in data)
        {
            bool tooLow = val < lowerFence;
            bool tooHigh = val > upperFence;
            bool isOut = tooLow || tooHigh;

            string label = isOut ? "*** OUTLIER ***" : "Normal";
            string reason = tooLow ? "< " + lowerFence.ToString("F2") + " (Lower Fence)"
                          : tooHigh ? "> " + upperFence.ToString("F2") + " (Upper Fence)"
                          : "Within fences";

            Console.WriteLine(string.Format("  {0,-12} {1,-15} {2}", val, label, reason));
            if (isOut) outliers.Add(val);
        }

        Console.WriteLine();
        if (outliers.Count == 0)
            Console.WriteLine("  Result: No outliers found.");
        else
            Console.WriteLine("  Outlier(s) found: " + string.Join(", ", outliers));

        Console.WriteLine("\n" + new string('=', 55));
    }

    // Percentile via linear interpolation (same formula as Excel PERCENTILE.INC)
    static double GetPercentile(double[] sorted, double pct)
    {
        if (pct <= 0) return sorted[0];
        if (pct >= 100) return sorted[sorted.Length - 1];

        double idx = (pct / 100.0) * (sorted.Length - 1);
        int lower = (int)Math.Floor(idx);
        int upper = lower + 1;
        double frac = idx - lower;

        if (upper >= sorted.Length) return sorted[lower];
        return sorted[lower] + frac * (sorted[upper] - sorted[lower]);
    }

    // Returns all values with the highest frequency
    static List<double> GetMode(double[] data)
    {
        var freq = new Dictionary<double, int>();
        foreach (double v in data)
            freq[v] = freq.ContainsKey(v) ? freq[v] + 1 : 1;

        int maxFreq = freq.Values.Max();
        return freq.Where(kv => kv.Value == maxFreq)
                   .Select(kv => kv.Key)
                   .OrderBy(x => x)
                   .ToList();
    }

    static void Print(string label, double value) =>
        Console.WriteLine(string.Format("{0,-40} = {1:F4}", label, value));

    static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 55));
        Console.WriteLine("  " + title);
        Console.WriteLine(new string('=', 55));
    }
}