public class Solution {
    public long[] MaximumCoins(int[] heroes, int[] monsters, int[] coins) {
        Array.Sort(monsters,coins);
        int l=0;
        long total = 0;
        List<(int,long)> rewards = new();
        for(int r=0; r<monsters.Length; r++){
            total += coins[r];
            while((r+1<monsters.Length && monsters[l] == monsters[r+1])){
                r++;
                total+=coins[r];
            }
            rewards.Add((monsters[l],total));
            l=r+1;
        }
        long[] ans = new long[heroes.Length];
        for(int i=0; i<heroes.Length; i++){
            ans[i] = bSearch(heroes[i]);
        }

        long bSearch(int strength){
            int l=0;
            int r = rewards.Count-1;
            long currReward = 0;
            while(l<=r){
                int m = l + (r-l)/2;
                var (reqStrength, potReward) = rewards[m];
                if(strength>= reqStrength){
                    currReward = potReward;
                    l=m+1;
                }else{
                    r=m-1;
                }
            }
            return currReward;
        }
        return ans;
    }
}
