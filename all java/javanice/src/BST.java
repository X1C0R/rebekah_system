public class BST {
    BSTNODE root;

    public BST(){
        root = null;
    }

    private BSTNODE insertRec(BSTNODE n, int x) {
        if (n == null)
            return new BSTNODE(x);

        if (x < n.key)
            n.left = insertRec(n.left, x);
        else if (x > n.key)
            n.rigth = insertRec(n.rigth, x);

        return n;
    }

    public void insert(int key) {
        root = insertRec(root, key);
    }




    public boolean search(BSTNODE n, int x){
        if (n == null)
            return false;
        if (n.key == x)
            return true;
        if (x < n.key)
            return search(n.left, x);
        else
            return search(n.rigth, x);
    }

    public void deleteKey(int key) {
        root = deleteRec(root, key);
    }
    private int minValue(BSTNODE n){
        while(n.left != null){
            n = n.left;
        }
        return  n.key;
    }

    private BSTNODE deleteRec(BSTNODE n, int x){
        if (n == null)
            return null;
        if (x < n.key)
            n.left = deleteRec(n.left, x);
        else if (x > n.key)
            n.rigth = deleteRec(n.rigth, x);
        else {
            if (n.left == null)
                return n.rigth;
            if (n.rigth == null)
                return n.left;

            n.key = minValue(n.left);
            n.rigth = deleteRec(n.rigth, n.key);

        }
        return n;
    }




    private void inorder(BSTNODE n){
        if (n != null){
            inorder(n.left);
            System.out.println(n.key + " ");
            inorder(n.rigth);
        }
    }

    public void InorderPrint(){
        inorder(root);
        System.out.println();
    }

}
