using System;
using System.Collections.Generic;
using System.Text;
using TestCommon;

namespace A11
{
    public class Q5Rope : Processor
    {
        private sealed class Node
        {
            public char Ch;
            public int Size;
            public Node Left;
            public Node Right;
            public Node Parent;

            public Node(char ch)
            {
                Ch = ch;
                Size = 1;
            }
        }

        public Q5Rope(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, long[][], string>)Solve);

        public string Solve(string text, long[][] queries)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            Node root = BuildBalanced(text, 0, text.Length - 1, null);

            foreach (var q in queries)
            {
                int i = (int)q[0];
                int j = (int)q[1];
                int k = (int)q[2];

                var (left, midAndRight) = Split(root, i);
                var (mid, right) = Split(midAndRight, j - i + 1);
                Node remaining = Merge(left, right);
                var (remLeft, remRight) = Split(remaining, k);
                root = Merge(Merge(remLeft, mid), remRight);
            }

            var sb = new StringBuilder(text.Length);
            var stack = new Stack<Node>();
            Node cur = root;
            while (cur != null || stack.Count > 0)
            {
                while (cur != null)
                {
                    stack.Push(cur);
                    cur = cur.Left;
                }
                cur = stack.Pop();
                sb.Append(cur.Ch);
                cur = cur.Right;
            }
            return sb.ToString();
        }

        private static Node BuildBalanced(string s, int lo, int hi, Node parent)
        {
            if (lo > hi) return null;
            int mid = lo + (hi - lo) / 2;
            Node node = new Node(s[mid]) { Parent = parent };
            node.Left = BuildBalanced(s, lo, mid - 1, node);
            node.Right = BuildBalanced(s, mid + 1, hi, node);
            Update(node);
            return node;
        }

        private static int GetSize(Node v) => v?.Size ?? 0;

        private static void Update(Node v)
        {
            if (v == null) return;
            v.Size = 1 + GetSize(v.Left) + GetSize(v.Right);
            if (v.Left != null) v.Left.Parent = v;
            if (v.Right != null) v.Right.Parent = v;
        }

        private static void SmallRotation(Node v)
        {
            Node parent = v.Parent;
            if (parent == null) return;
            Node grandParent = parent.Parent;
            if (parent.Left == v)
            {
                Node m = v.Right;
                v.Right = parent;
                parent.Left = m;
            }
            else
            {
                Node m = v.Left;
                v.Left = parent;
                parent.Right = m;
            }
            Update(parent);
            Update(v);
            v.Parent = grandParent;
            if (grandParent != null)
            {
                if (grandParent.Left == parent) grandParent.Left = v;
                else grandParent.Right = v;
            }
        }

        private static void BigRotation(Node v)
        {
            if ((v.Parent.Left == v && v.Parent.Parent.Left == v.Parent) ||
                (v.Parent.Right == v && v.Parent.Parent.Right == v.Parent))
            {
                SmallRotation(v.Parent);
                SmallRotation(v);
            }
            else
            {
                SmallRotation(v);
                SmallRotation(v);
            }
        }

        private static Node Splay(Node v)
        {
            if (v == null) return null;
            while (v.Parent != null)
            {
                if (v.Parent.Parent == null)
                {
                    SmallRotation(v);
                    break;
                }
                BigRotation(v);
            }
            return v;
        }

        private static Node FindByIndex(Node root, int index)
        {
            Node v = root;
            while (v != null)
            {
                int leftSize = GetSize(v.Left);
                if (index == leftSize) return Splay(v);
                if (index < leftSize)
                {
                    v = v.Left;
                }
                else
                {
                    index -= leftSize + 1;
                    v = v.Right;
                }
            }
            return null;
        }

        private static (Node Left, Node Right) Split(Node root, int index)
        {
            if (root == null) return (null, null);
            if (index <= 0) return (null, root);
            if (index >= root.Size) return (root, null);

            Node right = FindByIndex(root, index);
            Node left = right.Left;
            right.Left = null;
            if (left != null) left.Parent = null;
            Update(left);
            Update(right);
            return (left, right);
        }

        private static Node Merge(Node left, Node right)
        {
            if (left == null) return right;
            if (right == null) return left;
            while (right.Left != null)
                right = right.Left;
            right = Splay(right);
            right.Left = left;
            Update(right);
            return right;
        }
    }
}
