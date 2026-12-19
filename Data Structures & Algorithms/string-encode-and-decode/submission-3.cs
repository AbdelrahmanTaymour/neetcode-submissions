public class Solution {

    public string Encode(IList<string> strs) {
        if(strs.Count == 0) return "";

        List<int> sizes = new List<int>();
        StringBuilder res = new StringBuilder();

        foreach(var str in strs){
            res.Append(str.Length).Append('#').Append(str);
        }
        return res.ToString();
    }

    public List<string> Decode(string s) {
        if(s.Length == 0) return [];

        List<string> res = new List<string>();
        int i = 0;
        while(i < s.Length){
            int j = i;
            while(s[j] != '#'){
                j++;
            }
            int len = int.Parse(s.Substring(i, j - i));
            i = j + 1;
            res.Add(s.Substring(i, len));
            i += len;
        }
        return res;
   }
}
