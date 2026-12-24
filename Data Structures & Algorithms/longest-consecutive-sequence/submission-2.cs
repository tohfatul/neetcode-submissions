public class Solution {
    public int LongestConsecutive(int[] nums) {
       var set = new HashSet<int>(nums);
       int maxLength = 0;

       foreach(int num in set)
       {
            // check if num is the begining of the sequence
            if(!set.Contains(num-1))
            {
                int current = num;
                int length = 1;

                while(set.Contains(current+1))
                {
                    current++;
                    length++;
                }

                maxLength = Math.Max(maxLength, length);
            }
       }

       return maxLength;
    }
}
