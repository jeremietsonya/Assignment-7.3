using System;
using System.Collections.Generic;

// Simple TreeNode for a binary search tree
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;

    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}

// Search for a node with the given value in a BST and return the subtree rooted at that node.
public static class Solution
{
    public static TreeNode SearchBST(TreeNode root, int val)
    {
        var node = root;
        while (node != null) // Traverse the tree until we find the value or reach a null node.
        {
            if (val == node.val) return node; //If the value matches → return the node.
            node = val < node.val ? node.left : node.right; //If the value is less than the current node's value, go left; otherwise, go right.
        }
        return null; // If we reach a null node, the value is not in the tree, so return null.
    }
}

// Small test harness
public static class Program
{
    static TreeNode BuildSample()
    {
        // Build BST:      4
        //               /   \
        //              2     7
        //             / \
        //            1   3
        var n1 = new TreeNode(1);
        var n3 = new TreeNode(3);
        var n2 = new TreeNode(2, n1, n3);
        var n7 = new TreeNode(7);
        var root = new TreeNode(4, n2, n7);
        return root; // Return the root of the tree.
    }

    static void PrintPreOrder(TreeNode node)
    {
        if (node == null) return;
        Console.Write(node.val + " ");
        PrintPreOrder(node.left);
        PrintPreOrder(node.right);
    }

    public static void Main()
    {
        var root = BuildSample();

        Console.WriteLine("Search for 2:"); // Search for a node with value 2
        var res = Solution.SearchBST(root, 2); // Should return the subtree rooted at node with value 2
        if (res != null)
        {
            Console.Write("Subtree preorder: ");
            PrintPreOrder(res);
            Console.WriteLine();
        }
        else Console.WriteLine("Not found");

        Console.WriteLine("Search for 5:"); // Search for a node with value 5
        res = Solution.SearchBST(root, 5);
        Console.WriteLine(res == null ? "Not found" : "Found"); // Should return null since 5 is not in the tree
    }
}
