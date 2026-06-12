using System;
using System.Collections.Generic;
using System.Text;

namespace DemoPilas2026
{
    internal class Node<T>
    {
        public T Data {  get; set; }
        public Node<T>? Next { get; set; }

        public Node(T data)
        {
            this.Data = data;
            this.Next = null;
        }
    }
}
