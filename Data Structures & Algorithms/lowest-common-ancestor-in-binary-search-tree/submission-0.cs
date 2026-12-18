/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        TreeNode ans = null;
        bool POTraversal(TreeNode node){
            if(node==null) return false;

            var foundL = POTraversal(node.left);
            var foundR = POTraversal(node.right);

            if(foundL && foundR) {ans = node; return false;}
            else if((node==p || node==q) && (foundL || foundR)) {ans=node; return false;}
            
            if(node==p || node==q || foundL || foundR) return true;
            return false;
        }
        POTraversal(root);
        return ans;
    }
}
