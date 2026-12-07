public class Solution {
    public bool IsAnagram(string s, string t) {
        int[] ar = new int[26];
        int j=0;
        while (j<s.Length)
        {
            int num = (int)(s[j])-97;
            ar[num]+=1;
            j+=1;
        }
        j=0;
        while(j<t.Length)
        {
            int num = (int)(t[j])-97;
            ar[num]-=1;
            j+=1;
        }
        j=0;
        while(j<26)
        {
            if(ar[j]==0)
            j+=1;
            else
            return false;
        }
        return true;

    }
}
