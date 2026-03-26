namespace Week_11_Challenge_Labs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = [2, 0, 2, 1, 1, 0];

            SortColors(nums);

            foreach (int i in nums)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            int[] nums1 = [2, 0, 1];

            SortColors(nums1);

            foreach (int i in nums1)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            // 2.

            string text = "nlaebolko";

            Console.WriteLine(text+ ": " + CountBalloon(text));

            text = "loonbalxballpoon";

            Console.WriteLine(text + ": " + CountBalloon(text));

            text = "leetcode";

            Console.WriteLine(text + ": " + CountBalloon(text));
        }

        public static void SortColors(int[] nums)
        {
            int left = 0;
            int i = 0;
            int right = nums.Length - 1;

            while (i <= right)
            {
                if (nums[i] == 0)
                {
                    int temp = nums[left];
                    nums[left] = nums[i];
                    nums[i] = temp;

                    left++;
                    i++;
                }
                else if (nums[i] == 1)
                {
                    i++;
                }
                else 
                {
                    int temp = nums[right];
                    nums[right] = nums[i];
                    nums[i] = temp;

                    right--;
                }
            }
        }

        public static int CountBalloon(string s)
        {
            Dictionary<char, int> result = new Dictionary<char, int>(); 
            foreach (char c in s)
            {
                if(result.ContainsKey(c)) result[c]++;
                else result.Add(c, 1);
            }

            string checkString = "balon";

            int num = s.Length;

            foreach (char c in checkString)
            {
                if (!result.ContainsKey(c)) return 0;
                else { 
                    if(c == 'l' || c == 'o')
                    {
                        if (result[c] / 2 < num) num = result[c] / 2;
                        continue;
                    }
                    if (result[c] < num) num = result[c];
                }
            }
            return num;
        }
    }
}
