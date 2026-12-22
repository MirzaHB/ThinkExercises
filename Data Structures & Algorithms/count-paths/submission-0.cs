public class Solution {
    public int UniquePaths(int m, int n) {
        int[,] cache = new int[m,n];
        int topDown(int r, int c){
            if(Math.Min(r,c)<0 || r>=m || c>=n) return 0;
            if(cache[r,c] > 0 ) return cache[r,c];
            if(r==m-1 && c==n-1) return 1;

            int down = topDown(r+1,c);
            int right = topDown(r, c+1);
            cache[r,c] = down+right;
            return cache[r,c];
        }
        return topDown(0,0);
    }
}
