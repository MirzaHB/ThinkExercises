public class Solution {
    public int FindDistance(TreeNode root, int p, int q) {
        if(p==q) return 0;
        int distance = -1;

        (int dist, TreeNode node, bool found) postOrderTraversal(TreeNode curr, int currDist){
            if(curr==null) return (-1, null, false);

            var (dist1, left, found1) = postOrderTraversal(curr.left, currDist+1);
            var (dist2, right, found2) = postOrderTraversal(curr.right, currDist+1);

            if(found1 && found2){
                distance = dist1-currDist+dist2-currDist;
            }
            else if((curr.val==p || curr.val==q) && (found1 || found2)){
                distance = found1 ? dist1-currDist : dist2-currDist;
            }
            if(distance == -1){
                if(curr.val==p || curr.val==q) return (currDist, curr, true);
                else if(found1 || found2){
                    if(found1) return (dist1, left, found1);
                    if(found2) return (dist2, right, found2);
                }
            }
            return (-1, null, false);
        }
        postOrderTraversal(root, 0);
     
        return distance;
    }
}
