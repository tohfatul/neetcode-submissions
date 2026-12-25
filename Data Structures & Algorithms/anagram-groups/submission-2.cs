public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var result = new Dictionary<string, List<string>>();

        foreach(var word in strs)
        {
            var chars = word.ToCharArray();
            Array.Sort(chars);

            var key = new string(chars);

            if(!result.ContainsKey(key))
            {
                result[key] = new List<string>();
            }

            result[key].Add(word);
        }

        return result.Values.ToList();
    }
}
