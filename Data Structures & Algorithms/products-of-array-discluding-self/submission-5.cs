public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int totalProduct =1;
        var result = new int[nums.Length];

        int numberOfZeros = 0;

        foreach(int num in nums)
        {
            if(num == 0){
                numberOfZeros ++;
            }else{
                totalProduct *= num;
            }
        }

        if(nums.Length == 2 && numberOfZeros >0){
            result[0] = nums[1];
            result[1] = nums[0];
            return result;
        }
        
        for(int i=0; i<nums.Length; i++)
        {
            if(nums[i] == 0)
            {
                result[i] = numberOfZeros > 1? 0:totalProduct;
            }
            else
            {
                result[i] = numberOfZeros == 1? 0: totalProduct/ nums[i];
            }

            if(numberOfZeros > 1)
            {
                result[i] = 0;
            }
            else if (numberOfZeros == 1)
            {
                result [i] = nums[i] == 0? totalProduct:0;
            }
            else
            {
                result[i] = totalProduct / nums[i];
            }
        }

        return result;
    }
}
