public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var map = new Dictionary<int, int>();

        foreach(var num in nums)
        {
            map[num] = map.GetValueOrDefault(num) +1;
        }

        var bucket = new List<int>[nums.Length+1];

        foreach(var item in map)
        {
            var freq = item.Value;

            bucket[freq] ??= new List<int>();
            bucket[freq].Add(item.Key);
        }

        var res = new List<int>();

        for(int i = bucket.Length - 1; i >= 0; i--)
        {
            if(bucket[i] == null){
                continue;
            }

            foreach(var item in bucket[i])
            {
                res.Add(item);

                if(res.Count == k)
                {
                    return res.ToArray();
                }
            }

        }

        return res.ToArray();
    }
}
