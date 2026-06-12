using System;
using System.Collections.Generic;
using System.Text;

namespace DemoArboles2026
{
    internal class Node
    {
        public int Data {  get; set; }
        //esto es lo mismo que propfull que hace lo siguiente
        /*
         * private int data;
         * 
         * public int Data;
         * {
         * get { return data; }
         * set { data = value }
         * }
         */
        public Node? Left { get; set; }
        public Node? Right { get; set; }

        public Node(int _value)
        {
            this.Data = _value;
            this.Left = this.Right = null;
        }
    }
}
