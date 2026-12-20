public class Solution {
    public int ClimbStairs(int n) {     
        Dictionary<int,int> store = new();
        int backTrack(int k){
            if(k>n) return 0;
            if(k==n) return 1;
            if(store.TryGetValue(k, out var steps)) return steps;
            int oneStep = backTrack(k+1);
            int twoStep = backTrack(k+2);
            store[k] = oneStep+twoStep;
            return oneStep+twoStep;
        }
        return backTrack(1)+backTrack(2);
    }
}
