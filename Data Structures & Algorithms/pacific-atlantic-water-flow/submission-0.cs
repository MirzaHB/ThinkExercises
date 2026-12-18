public class Solution {
    public List<List<int>> PacificAtlantic(int[][] heights) {
        var rows = heights.Length;
        var cols = heights[0].Length;

        int[,] pac = new int[rows,cols];
        int[,] atl = new int[rows,cols];
        var neighbours = new List<(int,int)>{(-1,0), (1,0), (0,-1), (0,1)};

        void bfs(int r, int c, int[,] boolMat){
            Queue<(int,int)> q = new();
            HashSet<(int,int)> set = new();

            q.Enqueue((r,c));
            set.Add((r,c));

            while(q.Any()){
                var qlen = q.Count;
                for(int i=0; i<qlen; i++){
                    var (cr,cc) = q.Dequeue();
                    foreach(var nei in neighbours){
                        var nr = cr + nei.Item1;
                        var nc = cc + nei.Item2;
                        if(set.Contains((nr,nc)) || Math.Min(nr,nc)<0 || nr>=rows || nc>=cols || heights[nr][nc]<heights[cr][cc]) continue;
                        q.Enqueue((nr,nc));
                        set.Add((nr,nc));
                        boolMat[nr,nc] = 1;
                    }
                }
            }
        }
        for(int i=0; i<rows; i++){
            pac[i,0] = 1;
            atl[i,cols-1] = 1;
            bfs(i,0,pac);
            bfs(i, cols-1, atl);
        }
        for(int i=0; i<cols; i++){
            pac[0,i] = 1;
            atl[rows-1,i] = 1;
            bfs(0,i,pac);
            bfs(rows-1,i,atl);
        }
        List<List<int>> ans = new();
        for(int r=0; r<rows;r++){
            for(int c=0; c<cols; c++){
                if(pac[r,c]==1 && atl[r,c]==1) ans.Add(new List<int>{r,c});
            }
        }
        return ans;
    }
}
