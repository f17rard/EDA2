using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace DemoArboles2026
{
    internal class BinarySearchTree
    {
        public Node? Raiz { get; set; }
        private int iterator = 1;

        private Node InsertRec(Node? node, int value)
        {
            if (node == null)
            {
                return new Node(value);
            }
            if (value < node.Data)
            {
                node.Left = InsertRec(node.Left, value);
            }
            else if (value > node.Data) 
            { 
                node.Right = InsertRec(node.Right, value);
            }

            return node;
        }

        public void Insert(int value)
        {
            Raiz = InsertRec(Raiz, value);
        }
        private bool SearchRec(int value, Node? node)
        {
            //caso base
            if (node == null)
            {
                return false;
            }
            if (value < node.Data)
            {
                iterator++;
                return SearchRec(value, node.Left);
            }
            else if (value > node.Data)
            {
                iterator++;
                return SearchRec(value, node.Right);
            }
            return true;
        }

        public void Search(int value)
        {
            bool comprobante = SearchRec(value, Raiz);
            if (comprobante)
            {
                Console.WriteLine($"Se encontró el valor en la comparación: {iterator}");
            }
            else
            {
                Console.WriteLine("No se encontró el valor ingresado.");
            }
        }

        private Node? DeleteRec(Node node, int value)
        {
            if (node == null) return null; //no hay nada weon

            //caso base
            if (value == node.Data)
            {
                if(node.Right == null) return node.Left;
                if(node.Left == null) return node.Right;

                Node sig = node.Right;
                while (sig.Left != null)
                    sig = sig.Left;

                node.Data = sig.Data;
                node.Right = DeleteRec(node.Right, value);
                return node;
            }
            else if (value < node.Data)
            {
                node.Left = DeleteRec(node.Left, value);
            } else if (value > node.Data)
            {
                node.Right = DeleteRec(node.Right, value);
            }

            return node;
        }

        public void Delete(int value)
        {
            DeleteRec(Raiz, value);
        }

        public void InOrder(Node? n)
        {
            if (n == null) return;
            InOrder (n.Left);
            Console.Write(n.Data + " ");
            InOrder (n.Right);
        }

        public void PreOrder(Node? n)
        {
            if (n == null) return;
            Console.Write(n.Data + " ");
            PreOrder (n.Left);
            PreOrder (n.Right);
        }

        public void PostOrder(Node? n)
        {
            if (n == null) return;
            PostOrder (n.Left);
            PostOrder (n.Right);
            Console.Write(n.Data + " ");
        }
    }
}
