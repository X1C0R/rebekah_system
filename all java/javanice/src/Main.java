import java.util.ArrayList;
import java.util.List;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        BinaryTree binaryTree = new BinaryTree();

        // Build the tree
        binaryTree.root = new NODE(10);
        binaryTree.root.left = new NODE(5);
        binaryTree.root.right = new NODE(15);
        binaryTree.root.left.left = new NODE(2);
        binaryTree.root.left.right = new NODE(7);
        binaryTree.root.right.left = new NODE(12);

        // Create lists for traversals
        List<Integer> in = new ArrayList<>();
        List<Integer> pre = new ArrayList<>();
        List<Integer> post = new ArrayList<>();

        // Perform traversals
        binaryTree.inorder(binaryTree.root, in);
        binaryTree.PreOrder(binaryTree.root, pre);
        binaryTree.PostOrder(binaryTree.root, post);
        List<Integer> level = binaryTree.LevelOrder(binaryTree.root);

        // Print outputs
        System.out.println("Inorder     : " + in);
        System.out.println("Preorder    : " + pre);
        System.out.println("Postorder   : " + post);
        System.out.println("Level order : " + level);    }
}