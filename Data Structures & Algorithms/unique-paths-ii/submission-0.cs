public class Solution {
    public int UniquePathsWithObstacles(int[][] obstacleGrid) {
        int rows = obstacleGrid.Length;
        int cols = obstacleGrid[0].Length;
        int[,] cache = new int[rows,cols];

        int topDown(int r, int c){
            if(Math.Min(r,c)<0 || r>=rows || c>=cols || obstacleGrid[r][c] ==1) return 0;
            if(r==rows-1 && c==cols-1) return 1;
            if(cache[r,c]>0) return cache[r,c];

            int down = topDown(r+1,c);
            int right = topDown(r,c+1);
            cache[r,c] = down+right;
            return cache[r,c];
        }
        return topDown(0,0);
    }
}