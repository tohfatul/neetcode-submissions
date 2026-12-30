public class Solution {
    public int[] TwoSum(int[] numbers, int target) {

        var compliments = new Dictionary<int, int>();

        for(int i=0; i<numbers.Length; i++)
        {
            var compliment = target-numbers[i];

            if(compliments.ContainsKey(compliment))
            {
                return new int []{ compliments[compliment] +1, i+1};
            }

            compliments[numbers[i]] =i;
        }

        return new int[]{-1,-1};
        
    }
}
