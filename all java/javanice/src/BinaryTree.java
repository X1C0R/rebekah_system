import java.util.*;

public class BinaryTree {
    NODE root;

    public void inorder(NODE n, List<Integer> out){
        if (n == null)
            return;

        inorder(n.left, out);
        out.add(n.data);
        inorder(n.right, out);
    }

    public void PreOrder(NODE n, List<Integer> out ){
        if (n == null)
            return;

        PreOrder(n.left, out);
        PreOrder(n.right, out);
        out.add(n.data);
    }

    public void PostOrder(NODE n, List<Integer> out){
        if (n == null)
            return;

        PostOrder(n.left, out);
        PostOrder(n.right, out);
        out.add(n.data);
    }

    public List<Integer> LevelOrder(NODE n){
        List<Integer> out = new ArrayList<>();
        if (n == null)
            return out;

        Queue<NODE> q = new ArrayDeque<>();
        q.add(n);

        while (!q.isEmpty()){
            NODE cur = q.remove();
            out.add(cur.data);

            if (cur.left != null)
                q.add(cur.left);

            if (cur.right != null)
                q.add(cur.right);

        }
        return out;
    }
}
