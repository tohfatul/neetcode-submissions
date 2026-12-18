public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        
        var result = new Dictionary<string, List<string>>();

        foreach(string word in strs)
        {
            char[] chars = word.ToCharArray();
            Array.Sort(chars);

            string key = new string (chars);

            if(!result.ContainsKey(key))
            {
                result[key] = new List<string>();
            }

            result[key].Add(word);
        }

        return result.Values.ToList();
    }
}
