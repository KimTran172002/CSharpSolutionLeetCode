namespace TwoSum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = [2, 7, 11, 15];
            int target = 9;
            var dic = TwoSum(nums, target);
            Console.WriteLine($"[{string.Join(",", dic)}]");
        }

        static int[] TwoSum(int[] nums, int target)
        {
            var dic = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int t = target - nums[i];

                // If the dictionary contains the key t, return the index of t and the current index i

                if (dic.ContainsKey(t))
                    return new int[] { dic[t], i };

                dic[nums[i]] = i;
            }

            return new int[] { };
        }
    }
}
