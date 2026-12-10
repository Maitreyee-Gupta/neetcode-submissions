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
    int max=-10000000;
    public int MaxPathSum(TreeNode root) {

        MaxOf(root);
        return max;
       


    }

    public int MaxOf (TreeNode root)
    {
        if(root == null)
        return 0; 
        int c=0;
    //    if (root.val>0)
    
             int b =  MaxOf(root.left);
             int d =  MaxOf(root.right);
             int k=0;
             if(b>0)
             k+=b;
             if(d>0)
             k+=d;
             k+= root.val;
             //k= root.val + Math.Max(0, Math.Max(b, d));
             if(k>max)
             {max =k;}
             //if(k<0)
             //return 0;
             return root.val + Math.Max(0, Math.Max(b, d));
            
        //}
    }
}
