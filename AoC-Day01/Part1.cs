namespace AoC_Day01
{
    public class Part1
    {
        private List<string> _inputData = new();

        /// <summary>
        /// Get the top 3 most common numbers and multiply them together.
        /// </summary>
        /// <param name="inputData"></param>
        public Part1(List<string> inputData)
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

            var top3 = histogram.OrderByDescending(v => v.Value).Take(3).Select((k,v) => k);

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
