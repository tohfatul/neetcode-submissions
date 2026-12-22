public class Solution {

    public string Encode(IList<string> strs) {

        var sb = new StringBuilder();

        foreach(string word in strs)
        {
            sb.Append(word.Length);
            sb.Append("#");
            sb.Append(word);
        }

        return sb.ToString();
       
    }

    public List<string> Decode(string s) {
       var result = new List<string>();
       int i =0;

       while(i<s.Length){
        int j = i;

        while(s[j] != '#'){
            j++;
        }

        int length = int.Parse(s.Substring(i, j-i));
        string word = s.Substring(j+1, length);
        result.Add(word);
        i= j+1+length;
       }

       return result;
   }
}
