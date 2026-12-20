public class Solution {
    public int Rob(int[] nums) {
        Dictionary<(int, bool), int> money = new();
        int topDown(int i, bool robbedFirst){
            if(i>=nums.Length) return 0;
            if(money.TryGetValue((i,robbedFirst), out int val)) return val;

            int robNext = topDown(i+1, robbedFirst);

            int robCurr = topDown(i+2, (i>0?robbedFirst:true)) + nums[i];

            money[(i,robbedFirst)] = Math.Max(((i==nums.Length-1 && robbedFirst )?0:robCurr), robNext);
            return money[(i,robbedFirst)];
        }
        return Math.Max(topDown(0, false), topDown(1, false));
    }
}
