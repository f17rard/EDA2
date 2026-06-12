
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DemoPilas2026
{

    internal class MyStack<T>
    {
        private Node<T>? Top;
        public int Size { get; set; }

        public MyStack()
        {
            this.Top = null;
            this.Size = 0;
        }

        public bool IsEmpty()
        {
            return this.Top == null;
        }

        public void Push(T value)
        {
            Node<T> aux = new Node<T>(value);
            if (IsEmpty())
            {
                Top = aux;
                Size++;
                return;
            }

            aux.Next = Top;
            Top = aux;
            Size++;
        }

        public bool Pop()
        {
            if (IsEmpty()) { return false; }
            Node<T>? aux = Top;
            Top = aux.Next;
            aux.Next = null;
            Size--;
            return true;
        }

        public void Print()
        {
            if (IsEmpty())
            {
                Console.WriteLine("La pila esta vacía");
                return;
            }
            Node<T>? current = Top;
            while (current != null)
            {
                Console.Write(current.Data + " -> ");
                current = current.Next;
            }
            Console.WriteLine("");
        }

        public Node<T>? Peek()
        {
            return Top;
        }

        public void Clear()
        {
            Top = null;
            Size = 0;
        }
    }
}
