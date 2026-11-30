using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Structure_B_Trio_Plenger
{
    public class Node
    {
        #region Data member 
        private int data;
        private int height;
        private Node left;
        private Node right;
        #endregion

        #region Constructor 
        public Node(int newData)
        {
            this.Data = newData;
            this.Height = 1;
            this.Left = null;
            this.Right = null; 
        }
        #endregion

        #region Property 
        public int Data { get => data; set => data = value; }
        public int Height
        {
            get => height;
            set
            {
                if (value < 1)
                {
                    throw new Exception("Height minimal 1"); 
                }
                else
                {
                   height = value;
                }                
            }
        }
        public Node Left { get => left; set => left = value; }
        public Node Right { get => right; set => right = value; }
        #endregion

        #region Method 
        public int BalanceFactor()
        {
            int tinggiKiri = 0;
            int tinggiKanan = 0; 
            if (this.Left != null)
            {
                tinggiKiri = this.Left.Height; 
            }
            if (this.Right != null)
            {
                tinggiKanan = this.Right.Height;
            }
            // return tinggiKanan - tinggiKiri;
            // di ppt katanya sih kiri - kanan
            return tinggiKiri - tinggiKanan;
        }

        public void UpdateHeight()
        {
            int tinggiKiri = 0;
            int tinggiKanan = 0; 
            if (this.Left != null)
            {
                tinggiKiri = this.Left.Height; 
            }
            if (this.Right != null)
            {
                tinggiKanan = this.Right.Height; 
            }
            this.Height = Math.Max(tinggiKiri, tinggiKanan) + 1; 
        }
        #endregion 
    }
}
