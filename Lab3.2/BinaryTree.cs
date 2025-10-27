using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3._2
{
    public class BinaryTree<T> : IEnumerable<T>
        where T : class, IComparable<T>
    {
        public TreeNode<T> Root { get; private set; }

        public void Add(T data)
        {
            TreeNode<T> newNode = new TreeNode<T>(data);

            if (Root == null)
            {
                Root = newNode;
                return;
            }

            TreeNode<T> current = Root;
            TreeNode<T> parent = null;

            while (current != null)
            {
                parent = current;
                if (data.CompareTo(current.Data) < 0)
                {
                    current = current.Left;
                    if (current == null)
                    {
                        parent.Left = newNode;
                        return;
                    }
                }
                else
                {
                    current = current.Right;
                    if (current == null)
                    {
                        parent.Right = newNode;
                        return;
                    }
                }
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return PreorderTraversal(Root).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private IEnumerable<T> PreorderTraversal(TreeNode<T> node)
        {
            if (node != null)
            {
                yield return node.Data;

                foreach (T item in PreorderTraversal(node.Left))
                {
                    yield return item;
                }

                foreach (T item in PreorderTraversal(node.Right))
                {
                    yield return item;
                }
            }
        }
    }
}
