public class Solution {
    public void islandsAndTreasure(int[][] grid) {
        int rows = grid.Length;
        int cols = grid[0].Length;
        HashSet<(int,int)> set = new();
        Queue<(int, int)> q = new();
        for(int r=0; r<rows; r++)
            for(int c=0; c<cols; c++){
                if(grid[r][c]==0){
                    q.Enqueue((r,c));
                    set.Add((r,c));
                }
            }

        int distance = 0;
        var directions = new List<(int,int)>{(-1,0), (1,0), (0,-1), (0,1)};
        while(q.Any()){
            var qlen = q.Count;
            for(int i=0; i<qlen; i++){
                var (r,c) = q.Dequeue();
                if(grid[r][c]==int.MaxValue) grid[r][c] = distance;
                foreach(var dir in directions){
                    int nr = r+dir.Item1;
                    int nc = c+dir.Item2;

                    if(Math.Min(nr,nc)<0 || nr>=rows || nc>=cols || set.Contains((nr,nc)) || grid[nr][nc]==-1) continue;
                    q.Enqueue((nr,nc));
                    set.Add((nr,nc));
                }
            }
            distance+=1;
        }
    }
}
