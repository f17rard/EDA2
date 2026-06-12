using DemoArboles2026;

BinarySearchTree bst  = new BinarySearchTree();
bst.Insert(120);
bst.Insert(87);
bst.Insert(43);
bst.Insert(65);
bst.Insert(140);
bst.InOrder(bst.Raiz);
bst.Search(65);
bst.Insert(99);
bst.InOrder(bst.Raiz);
bst.Delete(65);
bst.InOrder(bst.Raiz);