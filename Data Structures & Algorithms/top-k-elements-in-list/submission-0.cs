public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var map = new Dictionary<int, int>();

        foreach(int num in nums)
        {
            if(map.ContainsKey(num))
            {
                map[num] ++;
            }
            else
            {
                map[num] = 1;
            }
        }

        var sortedDictionary = map
            .OrderByDescending(v => v.Value)
            .ToDictionary(kvp=>kvp.Key, kvp=>kvp.Value);

        
        return sortedDictionary.Keys.Take(k).ToArray();
    }
}
