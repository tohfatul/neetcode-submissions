public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        var result = new List<List<int>>();
        Array.Sort(nums);

        for(int i=0; i<nums.Length-2; i++)
        {
            //skip duplicate
            if(i>0 && nums[i]==nums[i-1]) continue;

            // no zero sum is possible at this point

            if(nums[i]>0) break;

            int left=i+1;
            int right=nums.Length-1;

            while(left<right)
            {
                long sum = (long) nums[i]+nums[left]+nums[right];

                if(sum<0)
                {
                    left++;
                }
                else if(sum>0)
                {
                    right--;
                }
                else
                {
                    result.Add(new List<int>
                    {
                        nums[i], nums[left], nums[right]
                    });

                    left++;
                    right--;

                    //skip duplicate from left
                    while(left<right && nums[left]==nums[left-1]) left++;
                    //skip duplicates from right
                    while(left<right && nums[right]==nums[right+1]) right--;
                }
            }
        }

        return result;
        
    }
}
