using System;
using System.Collections.Generic;

namespace Data_Structure_B_Trio_Plenger
{
    public class BinarySearchTree
    {
        private Node root;
        private bool isAVL;
        private List<string> langkah;
        private Node nodeSorot;
        private List<Node> searchTrack;

        public BinarySearchTree(bool newIsAVL)
        {
            this.Root = null;
            this.IsAVL = newIsAVL;
            this.Langkah = new List<string>();
            this.NodeSorot = null;
            this.SearchTrack = new List<Node>();
        }

        public Node Root { get => root; set => root = value; }
        public bool IsAVL { get => isAVL; set => isAVL = value; }
        public List<string> Langkah { get => langkah; set => langkah = value; }
        public Node NodeSorot { get => nodeSorot; set => nodeSorot = value; }
        public List<Node> SearchTrack { get => searchTrack; set => searchTrack = value; }

        public int JumlahNode() => this.HitungNode(this.Root);

        public int TinggiPohon() => this.Root != null ? this.Root.Height : 0;

        private int HitungNode(Node node)
        {
            if (node == null) return 0;
            return 1 + this.HitungNode(node.Left) + this.HitungNode(node.Right);
        }

        private Node CariNode(int nilai)
        {
            Node bantu = this.Root;
            while (bantu != null && bantu.Data != nilai)
            {
                bantu = nilai < bantu.Data ? bantu.Left : bantu.Right;
            }
            return bantu;
        }

        private Node NodeMin(Node node)
        {
            Node bantu = node;
            while (bantu.Left != null) bantu = bantu.Left;
            return bantu;
        }

        private string CatatUpdate(Node node)
        {
            return " ⚙ Update Node " + node.Data + "  |  Height: " + node.Height + "  |  BF: " + node.BalanceFactor();
        }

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

            if (bf > 1)
            {
                if (node.Left != null && node.Left.BalanceFactor() < 0)
                {
                    this.Langkah.Add(" 🔄 Kasus Left-Right: Rotasi Kiri pada node " + node.Left.Data);
                    node.Left = this.RotasiKiri(node.Left);
                }
                this.Langkah.Add(" 🔄 Rotasi Kanan pada node " + node.Data);
                node = this.RotasiKanan(node);
            }
            else if (bf < -1)
            {
                if (node.Right != null && node.Right.BalanceFactor() > 0)
                {
                    this.Langkah.Add(" 🔄 Kasus Right-Left: Rotasi Kanan pada node " + node.Right.Data);
                    node.Right = this.RotasiKanan(node.Right);
                }
                this.Langkah.Add(" 🔄 Rotasi Kiri pada node " + node.Data);
                node = this.RotasiKiri(node);
            }
            return node;
        }

        public bool Insert(int nilai)
        {
            bool hasil = false;
            this.Langkah.Clear();
            this.SearchTrack.Clear();
            this.NodeSorot = null;

            if (this.CariNode(nilai) != null)
            {
                this.Langkah.Add(" ❌ Nilai " + nilai + " duplikat, BST menolak data yang sama.");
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
                this.SearchTrack.Add(baru);
                if (this.Root == null)
                    this.Langkah.Add(" 🎯 Pohon kosong, node " + nilai + " menjadi Root.");
                else
                    this.Langkah.Add(" 🎯 Posisi ditemukan! Node " + nilai + " disisipkan di sini.");
                return baru;
            }

            this.SearchTrack.Add(node);
            if (nilai < node.Data)
            {
                this.Langkah.Add(" ↳ Bandingkan " + nilai + " dgn " + node.Data + " (" + nilai + " < " + node.Data + ")  ➔  Turun ke Kiri");
                node.Left = this.InsertRekursif(node.Left, nilai);
            }
            else
            {
                this.Langkah.Add(" ↳ Bandingkan " + nilai + " dgn " + node.Data + " (" + nilai + " > " + node.Data + ")  ➔  Turun ke Kanan");
                node.Right = this.InsertRekursif(node.Right, nilai);
            }

            node.UpdateHeight();
            this.Langkah.Add(this.CatatUpdate(node));

            if (this.IsAVL) node = this.Rebalance(node);
            return node;
        }

        public bool Delete(int nilai)
        {
            bool hasil = false;
            this.Langkah.Clear();
            this.SearchTrack.Clear(); 
            this.NodeSorot = null;

            if (this.CariNode(nilai) == null)
            {
                this.Langkah.Add(" ❌ Nilai " + nilai + " tidak ditemukan.");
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
            if (node == null) return null;

            this.SearchTrack.Add(node);

            if (nilai < node.Data)
            {
                this.Langkah.Add(" ↳ Cari " + nilai + " dgn " + node.Data + "  ➔  Cari di Kiri");
                node.Left = this.DeleteRekursif(node.Left, nilai);
            }
            else if (nilai > node.Data)
            {
                this.Langkah.Add(" ↳ Cari " + nilai + " dgn " + node.Data + "  ➔  Cari di Kanan");
                node.Right = this.DeleteRekursif(node.Right, nilai);
            }
            else
            {
                this.Langkah.Add(" 🎯 Node " + node.Data + " ditemukan untuk dihapus!");
                if (node.Left == null && node.Right == null)
                {
                    this.Langkah.Add(" ✂ Node " + node.Data + " dihapus (Leaf).");
                    return null;
                }
                else if (node.Left == null)
                {
                    this.Langkah.Add(" ✂ Node " + node.Data + " digantikan anak kanannya.");
                    return node.Right;
                }
                else if (node.Right == null)
                {
                    this.Langkah.Add(" ✂ Node " + node.Data + " digantikan anak kirinya.");
                    return node.Left;
                }
                else
                {
                    Node pengganti = this.NodeMin(node.Right);
                    this.Langkah.Add(" 🔄 Node punya 2 anak. Mengambil Successor Inorder = " + pengganti.Data);
                    node.Data = pengganti.Data;
                    node.Right = this.DeleteRekursif(node.Right, pengganti.Data);
                }
            }

            node.UpdateHeight();
            this.Langkah.Add(this.CatatUpdate(node));

            if (this.IsAVL) node = this.Rebalance(node);
            return node;
        }

        public bool Search(int nilai)
        {
            bool hasil = false;
            this.Langkah.Clear();
            this.SearchTrack.Clear();
            this.NodeSorot = null;

            Node bantu = this.Root;
            if (bantu == null) this.Langkah.Add(" ⚠ Pohon masih kosong.");

            while (bantu != null && !hasil)
            {
                this.SearchTrack.Add(bantu);

                if (nilai == bantu.Data)
                {
                    this.Langkah.Add(" ✓ Nilai " + nilai + " sama dengan " + bantu.Data + ". Ditemukan!");
                    this.NodeSorot = bantu;
                    hasil = true;
                }
                else if (nilai < bantu.Data)
                {
                    this.Langkah.Add(" ↳ " + nilai + " < " + bantu.Data + "  ➔  Lanjut ke Kiri");
                    bantu = bantu.Left;
                }
                else
                {
                    this.Langkah.Add(" ↳ " + nilai + " > " + bantu.Data + "  ➔  Lanjut ke Kanan");
                    bantu = bantu.Right;
                }
            }

            if (!hasil && this.Root != null)
                this.Langkah.Add(" ❌ Mencapai ujung (null). Nilai " + nilai + " tidak ada.");

            return hasil;
        }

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
    }
}