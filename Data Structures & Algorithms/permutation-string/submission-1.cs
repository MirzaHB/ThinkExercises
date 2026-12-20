public class Solution {
    public bool CheckInclusion(string s1, string s2) {
        Dictionary<char, int> s1Freq = new();
        foreach(char c in s1){
            if(!s1Freq.ContainsKey(c)) s1Freq[c]=0;
            s1Freq[c]+=1;
        }

        int l = 0;
        int windowCount = 0;
        Dictionary<char, int> s2Freq = new();
        for(int r=0; r<s2.Length; r++){
            if(s2Freq.TryGetValue(s2[r], out int val)) s2Freq[s2[r]] = val+1;
            else{
                s2Freq[s2[r]] = 1;
            }
            windowCount +=1;
            if(!s1Freq.ContainsKey(s2[r])){
                s2Freq.Clear();
                l=r+1;
                windowCount = 0;
                continue;
            }
            while(s2Freq[s2[r]]> s1Freq[s2[r]]){
                s2Freq[s2[l]] -=1;
                l++;
                windowCount-=1;
            }
            if(s1Freq.Count==s2Freq.Count && windowCount == s1.Length){
                if(checkFreqs(s2Freq)) return true;
            }
        }
        return false;

        bool checkFreqs(Dictionary<char, int> freqs){
            foreach(var (key,value) in freqs)
                if(s1Freq[key] != value) return false;
            return true;
        }
    }
}
