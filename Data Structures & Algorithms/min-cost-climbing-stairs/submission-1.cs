public class Solution {
    public int MinCostClimbingStairs(int[] cost) {
        Dictionary<int,int> stepCosts = new();

        int topDown(int i){
            if(i>=cost.Length) return 0;
            if(stepCosts.TryGetValue(i, out int val)) return val;
            
            int cost1 = topDown(i+1);
            int cost2 = topDown(i+2);
            stepCosts[i] = Math.Min(cost1+cost[i], cost2+cost[i]);
            return stepCosts[i];
        }
        return Math.Min(topDown(0), topDown(1));
    }
}
