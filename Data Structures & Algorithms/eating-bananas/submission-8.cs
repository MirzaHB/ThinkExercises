public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int r=0;
        int ans = int.MaxValue;
        foreach(int pile in piles) r = Math.Max(r,pile);

        int l=1;
        while(l<=r){
            int m = l + (r-l)/2;
            var hoursRequired = 0;
            foreach(int pile in piles){
                hoursRequired += (int)Math.Ceiling((double)pile/m);
                if(hoursRequired>h){
                    hoursRequired = int.MaxValue;
                    break;
                }
            }

            if(hoursRequired>h) l=m+1;
            else if(hoursRequired<=h){
                ans = Math.Min(ans,m);
                r=m-1;
            }
        }
        return ans;
    }
}
