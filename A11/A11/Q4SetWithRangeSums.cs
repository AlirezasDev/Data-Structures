using System;
using System.Collections.Generic;
using TestCommon;

namespace A11
{
    public class Q4SetWithRangeSums : Processor
    {
        private const long Mod = 1000000001;

        private sealed class Node
        {
            public long Key;
            public long Sum;
            public Node Left;
            public Node Right;
            public Node Parent;

            public Node(long key)
            {
                Key = key;
                Sum = key;
            }
        }

        private Node _root;

        public Q4SetWithRangeSums(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string[], string[]>)Solve);

        public string[] Solve(string[] lines)
        {
            _root = null;
            long lastSum = 0;
            var output = new List<string>();

            foreach (string line in lines)
            {
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;
                char op = parts[0][0];
                long x = (long.Parse(parts[1]) + lastSum) % Mod;

                if (op == '+')
                {
                    Insert(x);
                }
                else if (op == '-')
                {
                    Erase(x);
                }
                else if (op == '?')
                {
                    output.Add(Find(x) ? "Found" : "Not found");
                }
                else if (op == 's')
                {
                    long r = (long.Parse(parts[2]) + lastSum) % Mod;
                    long ans = RangeSum(x, r);
                    lastSum = ans % Mod;
                    output.Add(ans.ToString());
                }
            }
            return output.ToArray();
        }

        private static void Update(Node v)
        {
            if (v == null) return;
            v.Sum = v.Key + (v.Left?.Sum ?? 0) + (v.Right?.Sum ?? 0);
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

        private static (Node Found, Node Root) FindNode(Node root, long key)
        {
            Node v = root;
            Node last = root;
            Node next = null;
            while (v != null)
            {
                if (v.Key >= key && (next == null || v.Key < next.Key))
                    next = v;
                last = v;
                if (v.Key == key) break;
                v = v.Key < key ? v.Right : v.Left;
            }
            root = Splay(last);
            return (next, root);
        }

        private static (Node Left, Node Right) Split(Node root, long key)
        {
            var (result, newRoot) = FindNode(root, key);
            if (result == null) return (newRoot, null);
            Node right = Splay(result);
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

        private void Insert(long x)
        {
            var (left, right) = Split(_root, x);
            if (right != null && right.Key == x)
            {
                _root = Merge(left, right);
                return;
            }
            Node newNode = new Node(x);
            _root = Merge(Merge(left, newNode), right);
        }

        private void Erase(long x)
        {
            var (found, root) = FindNode(_root, x);
            _root = root;
            if (found == null || found.Key != x) return;
            _root = Splay(found);
            Node left = _root.Left;
            Node right = _root.Right;
            if (left != null) left.Parent = null;
            if (right != null) right.Parent = null;
            _root = Merge(left, right);
        }

        private bool Find(long x)
        {
            var (found, root) = FindNode(_root, x);
            _root = root;
            return found != null && found.Key == x;
        }

        private long RangeSum(long l, long r)
        {
            if (l > r) return 0;
            var (left, middle) = Split(_root, l);
            var (mid, right) = Split(middle, r + 1);
            long ans = mid?.Sum ?? 0;
            _root = Merge(Merge(left, mid), right);
            return ans;
        }
    }
}
