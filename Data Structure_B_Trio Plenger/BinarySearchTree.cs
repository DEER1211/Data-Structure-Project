using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Data_Structure_B_Trio_Plenger
{
    public class BinarySearchTree
    {
        #region Data member 
        private Node root;
        private bool isAVL;
        private List<string> langkah;
        private Node nodeSorot;
        
        private string davetua;
        #endregion

        #region Constructor
        public BinarySearchTree(bool newIsAVL)
        {
            this.Root = null;
            this.IsAVL = newIsAVL;
            this.Langkah = new List<string>();
            this.NodeSorot = null; 
        }
        #endregion

        #region Property 
        public Node Root { get => root; set => root = value; }
        public bool IsAVL { get => isAVL; set => isAVL = value; }
        public List<string> Langkah { get => langkah; set => langkah = value; }
        public Node NodeSorot { get => nodeSorot; set => nodeSorot = value; }
        #endregion

        #region Method 
        public int JumlahNode()
        {
            return this.HitungNode(this.Root); 
        }
        
        public int TinggiPohon()
        {
            int hasil = 0; 
            if (this.Root != null)
            {
                hasil = this.Root.Height; 
            }
            return hasil; 
        }

        private int HitungNode(Node node)
        {
            int hasil = 0; 
            if (node != null)
            {
                hasil = 1 + this.HitungNode(node.Left) + this.HitungNode(node.Right); 
            }
            return hasil;   
        }

        // helper
        private Node CariNode(int nilai)
        {
            Node bantu = this.Root; 
            while (bantu != null && bantu.Data != nilai)
            {
                if (nilai < bantu.Data)
                {
                    bantu = bantu.Left; 
                }
                else
                {
                    bantu = bantu.Right;
                }
            }
            return bantu; 
        }

        private Node NodeMin(Node node)
        {
            Node bantu = node; 
            while(bantu.Left != null)
            {
                bantu = bantu.Left; 
            }
            return bantu; 
        }

        private string CatatUpdate(Node node)
        {
            string hasil;
            hasil = "Update Node: " + node.Data +
                    "\nHeight: " + node.Height +
                    "\nBalance Factor: " + node.BalanceFactor();
            return hasil; 
        }

        // Rotasi AVL 
        private Node RotasiKanan(Node y)
        {
            Node x = y.Left; 
            Node t2 = x.Right;

            x.Right = y;
            y.Left = t2; 

            y.UpdateHeight();   
            x.UpdateHeight();
            return x; 
        }

        private Node RotasiKiri(Node x)
        {
            Node y = x.Right;
            Node t2 = y.Left;

            y.Left = x;
            x.Right = t2;

            x.UpdateHeight();
            y.UpdateHeight();
            return y;
        }

        private Node Rebalance(Node node)
        {
            int bf = node.BalanceFactor();

            if (bf < -1) 
            {
                if (node.Left.BalanceFactor() > 0)
                {
                    this.Langkah.Add("Node " + node.Data + " tidak seimbang (BF = " + bf + "), kasus Left-Right: rotasi kiri pada " + node.Left.Data + ", lalu rotasi kanan pada " + node.Data);
                    node.Left = this.RotasiKiri(node.Left);
                }
                else
                {
                    this.Langkah.Add("Node " + node.Data + " tidak seimbang (BF = " + bf + "), kasus Left-Left: rotasi kanan pada " + node.Data);
                }
                node = this.RotasiKanan(node);
                this.Langkah.Add("Setelah rotasi, node " + node.Data + " jadi akar subtree ini (height = " + node.Height + ")");
            }
            else if (bf > 1) 
            {
                if (node.Right.BalanceFactor() < 0)
                {
                    this.Langkah.Add("Node " + node.Data + " tidak seimbang (BF = " + bf + "), kasus Right-Left: rotasi kanan pada " + node.Right.Data + ", lalu rotasi kiri pada " + node.Data);
                    node.Right = this.RotasiKanan(node.Right);
                }
                else
                {
                    this.Langkah.Add("Node " + node.Data + " tidak seimbang (BF = " + bf + "), kasus Right-Right: rotasi kiri pada " + node.Data);
                }
                node = this.RotasiKiri(node);
                this.Langkah.Add("Setelah rotasi, node " + node.Data + " jadi akar subtree ini (height = " + node.Height + ")");
            }
            return node;
        }

        // Operasi
        public bool Insert(int nilai)
        {
            bool hasil = false;
            this.Langkah.Clear();
            this.NodeSorot = null;

            if (this.CariNode(nilai) != null)
            {
                this.Langkah.Add("Nilai " + nilai + " sudah ada di pohon, BST tidak menerima nilai duplikat");
            }
            else
            {
                this.Root = this.InsertRekursif(this.Root, nilai);
                hasil = true;
            }
            return hasil;
        }

        private Node InsertRekursif(Node node, int nilai)
        {
            if (node == null)
            {
                Node baru = new Node(nilai);
                this.NodeSorot = baru;
                if (this.Root == null)
                {
                    this.Langkah.Add("Pohon masih kosong, node " + nilai + " menjadi root");
                }
                else
                {
                    this.Langkah.Add("Ketemu posisi kosong, untuk node " + nilai + " di sini");
                }
                return baru;
            }

            if (nilai < node.Data)
            {
                this.Langkah.Add("Bandingkan " + nilai + " dengan " + node.Data + ": " + nilai + " < " + node.Data + ", turun ke anak kiri");
                node.Left = this.InsertRekursif(node.Left, nilai);
            }
            else
            {
                this.Langkah.Add("Bandingkan " + nilai + " dengan " + node.Data + ": " + nilai + " > " + node.Data + ", turun ke anak kanan");
                node.Right = this.InsertRekursif(node.Right, nilai);
            }

            node.UpdateHeight();
            this.Langkah.Add(this.CatatUpdate(node));

            if (this.IsAVL)
            {
                node = this.Rebalance(node);
            }
            return node;
        }

        public bool Delete(int nilai)
        {
            bool hasil = false;
            this.Langkah.Clear();
            this.NodeSorot = null;

            if (this.CariNode(nilai) == null)
            {
                this.Langkah.Add("Nilai " + nilai + " tidak ditemukan, tidak ada node yang dihapus");
            }
            else
            {
                this.Root = this.DeleteRekursif(this.Root, nilai);
                hasil = true;
            }
            return hasil;
        }

        private Node DeleteRekursif(Node node, int nilai)
        {
            if (node == null)
            {
                return null;
            }

            if (nilai < node.Data)
            {
                this.Langkah.Add("Bandingkan " + nilai + " dengan " + node.Data + ": " + nilai + " < " + node.Data + ", cari di anak kiri");
                node.Left = this.DeleteRekursif(node.Left, nilai);
            }
            else if (nilai > node.Data)
            {
                this.Langkah.Add("Bandingkan " + nilai + " dengan " + node.Data + ": " + nilai + " > " + node.Data + ", cari di anak kanan");
                node.Right = this.DeleteRekursif(node.Right, nilai);
            }
            else
            {
                this.Langkah.Add("Node " + node.Data + " ditemukan");
                if (node.Left == null && node.Right == null)
                {
                    this.Langkah.Add("Node " + node.Data + " adalah leaf (tanpa anak), langsung dihapus");
                    return null;
                }
                else if (node.Left == null)
                {
                    this.Langkah.Add("Node " + node.Data + " hanya punya anak kanan (" + node.Right.Data + "), digantikan oleh anak kanannya");
                    return node.Right;
                }
                else if (node.Right == null)
                {
                    this.Langkah.Add("Node " + node.Data + " hanya punya anak kiri (" + node.Left.Data + "), digantikan oleh anak kirinya");
                    return node.Left;
                }
                else
                {
                    Node pengganti = this.NodeMin(node.Right);
                    this.Langkah.Add("Node " + node.Data + " punya dua anak, ambil successor inorder (nilai terkecil di subtree kanan) = " + pengganti.Data);
                    node.Data = pengganti.Data;
                    this.Langkah.Add("Nilai node diganti menjadi " + pengganti.Data + ", lalu hapus node successor aslinya di subtree kanan");
                    node.Right = this.DeleteRekursif(node.Right, pengganti.Data);
                }
            }

            node.UpdateHeight();
            this.Langkah.Add(this.CatatUpdate(node));

            if (this.IsAVL)
            {
                node = this.Rebalance(node);
            }
            return node;
        }

        public bool Search(int nilai)
        {
            bool hasil = false;
            this.Langkah.Clear();
            this.NodeSorot = null;

            Node bantu = this.Root;
            if (bantu == null)
            {
                this.Langkah.Add("Pohon masih kosong");
            }

            while (bantu != null && !hasil)
            {
                if (nilai == bantu.Data)
                {
                    this.Langkah.Add("Bandingkan " + nilai + " dengan " + bantu.Data + ": sama, nilai ditemukan");
                    this.NodeSorot = bantu;
                    hasil = true;
                }
                else if (nilai < bantu.Data)
                {
                    this.Langkah.Add("Bandingkan " + nilai + " dengan " + bantu.Data + ": " + nilai + " < " + bantu.Data + ", ke anak kiri");
                    bantu = bantu.Left;
                }
                else
                {
                    this.Langkah.Add("Bandingkan " + nilai + " dengan " + bantu.Data + ": " + nilai + " > " + bantu.Data + ", ke anak kanan");
                    bantu = bantu.Right;
                }
            }

            if (!hasil && this.Root != null)
            {
                this.Langkah.Add("Sampai di node kosong (null), nilai " + nilai + " tidak ada di pohon");
            }
            return hasil;
        }

        // Traversal
        public List<Node> Preorder()
        {
            List<Node> hasil = new List<Node>();
            this.PreorderRekursif(this.Root, hasil);
            return hasil;
        }

        private void PreorderRekursif(Node node, List<Node> hasil)
        {
            if (node != null)
            {
                hasil.Add(node);
                this.PreorderRekursif(node.Left, hasil);
                this.PreorderRekursif(node.Right, hasil);
            }
        }

        public List<Node> Inorder()
        {
            List<Node> hasil = new List<Node>();
            this.InorderRekursif(this.Root, hasil);
            return hasil;
        }

        private void InorderRekursif(Node node, List<Node> hasil)
        {
            if (node != null)
            {
                this.InorderRekursif(node.Left, hasil);
                hasil.Add(node);
                this.InorderRekursif(node.Right, hasil);
            }
        }

        public List<Node> Postorder()
        {
            List<Node> hasil = new List<Node>();
            this.PostorderRekursif(this.Root, hasil);
            return hasil;
        }

        private void PostorderRekursif(Node node, List<Node> hasil)
        {
            if (node != null)
            {
                this.PostorderRekursif(node.Left, hasil);
                this.PostorderRekursif(node.Right, hasil);
                hasil.Add(node);
            }
        }
        #endregion 
    }
}
