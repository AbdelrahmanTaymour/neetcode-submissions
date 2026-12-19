public class Solution {

    public string Encode(IList<string> strs) {
        if(strs.Count == 0) return "";

        List<int> sizes = new List<int>();
        StringBuilder res = new StringBuilder();
        foreach(var str in strs){
            sizes.Add(str.Length);
        }
        foreach(var sz in sizes){
            res.Append(sz).Append(',');
        }
        res.Append('#');
        foreach(var str in strs){
            res.Append(str);
        }
        return res.ToString();
    }

    public List<string> Decode(string s) {
        if(s.Length == 0) return new List<string>();

        List<int> sizes = new List<int>();
        int i = 0;
        while(s[i] != '#'){
            int j = i;
            while(s[j] != ','){
                j++;
            }
            sizes.Add(int.Parse(s.Substring(i, j - i)));
            i = j + 1;
        }

        i++;

        List<string> res = new List<string>();
        foreach(var size in sizes){
            res.Add(s.Substring(i, size));
            i += size;
        }
        return res;
   }
}
