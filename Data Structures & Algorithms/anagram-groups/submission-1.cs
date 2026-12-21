public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
       
       var res = new Dictionary<string, List<string>>();

       foreach(string word in strs)
       {
        char[] chars = word.ToCharArray();
        Array.Sort(chars);

        string key = new string(chars);

        if(!res.ContainsKey(key))
        {
            res[key] = new List<string>();
        }
        res[key].Add(word);
       }

       return res.Values.ToList();
    }
}
