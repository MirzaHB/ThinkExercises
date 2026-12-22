public class Solution {
    public int OrangesRotting(int[][] grid) {
        int rows = grid.Length;
        int cols = grid[0].Length;
        Queue<(int,int)> q = new();
        HashSet<(int,int)> set = new();
        int freshOranges = 0;
        for(int r=0; r<rows; r++)
            for(int c=0; c<cols; c++){
                if(grid[r][c]==2){
                    q.Enqueue((r,c));
                    set.Add((r,c));
                }else if(grid[r][c]==1) freshOranges+=1;
            }
        if(freshOranges==0) return 0;
        List<(int,int)> directions = new List<(int,int)>{(-1,0),(1,0),(0,-1),(0,1)};
        int ans = -1;
        while(q.Any()){
            var qlen = q.Count;
            for(int i=0; i<qlen; i++){
                var (cr,cc) = q.Dequeue();
                foreach(var dir in directions){
                    int nr = cr+dir.Item1;
                    int nc = cc+dir.Item2;
                    if(Math.Min(nr,nc)<0 || nr>=rows || nc>=cols || set.Contains((nr,nc)) || grid[nr][nc]!=1) continue;
                    q.Enqueue((nr,nc));
                    set.Add((nr,nc));
                    if(grid[nr][nc]==1) freshOranges-=1;
                }
            }
            ans+=1;
        }
        return freshOranges>0 ? -1 : ans;
    }
}
