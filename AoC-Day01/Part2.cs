namespace AoC_Day01
{
    public class Part2
    {
        private List<string> _inputData = new();

        public Part2(List<string> inputData)
        {
            _inputData = inputData;
        }


        public void Run()
        {
            Dictionary<string, int> histogram = new();

            foreach (var line in _inputData)
            {
                if (histogram.Keys.Contains(line))
                {
                    histogram[line]++;
                }
                else
                {
                    histogram.Add(line, 1);
                }
            }

            var top3 = histogram.OrderBy(v => v.Value).Take(3).Select((k, v) => k);

            int product = 1;

            foreach (var item in top3)
            {
                if (!int.TryParse(item.Key, out int num))
                {
                    throw new InvalidCastException($"Not an integer value: {item.Key}");
                }
                else
                {
                    product *= num;

                }
            }

            Console.WriteLine($"Product is {product}.");

        }
    }
}
