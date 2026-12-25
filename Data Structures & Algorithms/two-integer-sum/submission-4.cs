public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var dic = new Dictionary<int, int>(); // complement, index

        for(int i=0; i<nums.Length; i++)
        {
            var complement = target - nums[i];
            if(dic.ContainsKey(complement))
            {
                return new int[] {dic[complement], i};
            }
            dic[nums[i]] = i;

        }

        return new int[]{-1,-1};

    }
}
