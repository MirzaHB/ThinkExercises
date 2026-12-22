public class Solution {
    public List<int> FindMinHeightTrees(int n, int[][] edges) {
        Dictionary<int, List<int>> adjl = new();
        for(int i=0;i<n;i++) adjl[i] = new List<int>();
        foreach(var edge in edges){
            adjl[edge[0]].Add(edge[1]);
            adjl[edge[1]].Add(edge[0]);
        }
        int min = int.MaxValue;
        int[] heights = new int[n];

        for(int i=0;i<n;i++){
            heights[i] = bfs(i);
            min = Math.Min(min, heights[i]);
        }
        List<int> ans = new();
        for(int i=0;i<n;i++){
            if(heights[i]==min) ans.Add(i);
        }
        int bfs(int i){
            int maxHeight = 0;
            Queue<int> q = new();
            HashSet<int> set = new();
            set.Add(i);
            q.Enqueue(i);

            while(q.Any()){
                var qlen = q.Count;
                for(int j=0; j<qlen; j++){
                    int curr = q.Dequeue();
                    foreach(var k in adjl[curr])
                        if(!set.Contains(k)){ 
                            q.Enqueue(k);
                            set.Add(k);
                        }
                }
                maxHeight +=1;
            }
            return maxHeight;
        }
        return ans;
    }
}