public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> set = new();
        int l=0;
        int ans = 0;
        for(int r=0; r<s.Length; r++){
            while(set.Contains(s[r])){
                set.Remove(s[l]);
                l++;
            }
            set.Add(s[r]);
            ans = Math.Max(ans,  r-l+1);
        }
        return ans;
    }
}
