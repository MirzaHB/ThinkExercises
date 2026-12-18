public class Solution {
    public List<List<int>> Subsets(int[] nums) {
        List<List<int>> ans = new();
        
        void backTrack(List<int> curr, int i){
            if(i==nums.Length){
                ans.Add(curr.ToList());
                return;
            }

            curr.Add(nums[i]);
            backTrack(curr, i+1);
            curr.RemoveAt(curr.Count-1);
            backTrack(curr,i+1);
            return;
        }
        backTrack([],0);
        return ans;
    }
}
