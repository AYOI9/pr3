TreeNode P1 = new TreeNode(1);

TreeNode n2 = new TreeNode(2);
TreeNode n3 = new TreeNode(3);
TreeNode n4 = new TreeNode(4);

P1.Children.Add(n2);
P1.Children.Add(n3);
P1.Children.Add(n4);

TreeNode n5 = new TreeNode(5);
TreeNode n6 = new TreeNode(6);
TreeNode n7 = new TreeNode(7);

n2.Children.Add(n5);
n2.Children.Add(n6);
n4.Children.Add(n7);

int leftChildrenCount = CountLeftChildren(P1);
Console.WriteLine(leftChildrenCount);

int CountLeftChildren(TreeNode node)
{
    if (node == null) return 0;

    int count = 0;

    if (node.Children.Count > 0)
    {
        count++;
    }

    foreach (TreeNode child in node.Children)
    {
        count += CountLeftChildren(child);
    }

    return count;
}