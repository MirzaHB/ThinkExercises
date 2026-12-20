public class Solution {
    public int Rob(int[] nums) {
        Dictionary<int, int> money = new();
        int topDown(int i){
            if(i>=nums.Length) return 0;
            if(money.TryGetValue(i, out int val)) return val;

            int robCurr = topDown(i+2) + nums[i];
            int skipCurr = topDown(i+1);
            money[i] = Math.Max(robCurr, skipCurr);
            return money[i];
        }
        return Math.Max(topDown(0), topDown(1));
    }
}
