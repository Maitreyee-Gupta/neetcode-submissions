public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        int[] count=new int[26];
        List<List<string>> output = new List<List<string>>();
        Dictionary<string,List<string>> map = new Dictionary<string,List<string>>();
        int j =0;
        while (j<strs.Length)
        {
            int s=0;
            while(s<strs[j].Length)
            {
                int ascii = (int)strs[j][s]-'a';
                s++;
                count[ascii]++;
            }
            string new_string ="";
            s=0;
            while (s<26)
            {
                new_string= new_string+count[s]+":";
                s++;
            }
            count = new int[26];
            //j++;
            s=0;
            if (map.TryGetValue(new_string, out List<string> value))
            {
                value.Add(strs[j]);
                map[new_string]=value;

            }
            else
            {
                List<string> a =new List<string>();
                a.Add(strs[j]);
                //value=strs[j]};
                //map[new_string]=value;
                map.Add(new_string,a);
            }
            j++;
        }
        foreach (var a in map)
        {
            output.Add(a.Value);
        }
        return output;
    }
}
