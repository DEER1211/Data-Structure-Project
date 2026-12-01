using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Data_Structure_B_Trio_Plenger
{
    public partial class Form1 : Form
    {
        int diameter = 40;

        public Form1()
        {
            InitializeComponent();
        }

        BinarySearchTree tree;       

        private void buttonInsert_Click(object sender, EventArgs e)
        {
            int nilai;
            if (int.TryParse(textBoxNilai.Text, out nilai))
            {
                tree.IsAVL = checkBoxModeAVL.Checked;

                bool hasil = tree.Insert(nilai);

                TampilkanLangkah();

                if (hasil == true)
                {
                    listBoxOut.Items.Add("Insert " + nilai + " berhasil");
                }

                UpdateTraversal();
                panelTree.Invalidate();

                textBoxNilai.Clear();
                textBoxNilai.Focus();
            }
            else
            {
                MessageBox.Show("Masukkan angka yang valid!");
                textBoxNilai.Focus();
            }
        }

        private void panelTree_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.Clear(panelTree.BackColor);

            if (tree.Root == null)
            {
                g.DrawString(
                    "Tree masih kosong",
                    new Font("Arial", 12),
                    Brushes.Gray,
                    110,
                    120
                );

                return;
            }

            int jumlahNode = tree.JumlahNode();

            int posisi = 0;

            // Menggambar garis terlebih dahulu
            DrawLineTree(g, tree.Root, 0, jumlahNode, ref posisi);

            posisi = 0;

            // Menggambar node
            DrawNodeTree(g, tree.Root, 0, jumlahNode, ref posisi);
        }

        private void TampilkanLangkah()
        {
            listBoxOut.Items.Clear();

            for (int i = 0; i < tree.Langkah.Count; i++)
            {
                listBoxOut.Items.Add(tree.Langkah[i]);
            }
        }

        private void UpdateTraversal()
        {
            List<Node> hasilPreorder = tree.Preorder();
            List<Node> hasilInorder = tree.Inorder();
            List<Node> hasilPostorder = tree.Postorder();

            textBox1.Text = TampilkanTraversal(hasilPreorder);
            textBox2.Text = TampilkanTraversal(hasilInorder);
            textBox3.Text = TampilkanTraversal(hasilPostorder);
        }

        private string TampilkanTraversal(List<Node> hasil)
        {
            string teks = "";

            for (int i = 0; i < hasil.Count; i++)
            {
                teks += hasil[i].Data;

                if (i < hasil.Count - 1)
                {
                    teks += " ";
                }
            }

            return teks;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int nilai;

            if (int.TryParse(textBoxNilai.Text, out nilai))
            {
                tree.IsAVL = checkBoxModeAVL.Checked;

                bool hasil = tree.Delete(nilai);

                TampilkanLangkah();

                if (hasil == true)
                {
                    listBoxOut.Items.Add("Delete " + nilai + " berhasil");
                }

                UpdateTraversal();
                panelTree.Invalidate();

                textBoxNilai.Clear();
                textBoxNilai.Focus();
            }
            else
            {
                MessageBox.Show("Masukkan angka yang valid!");
                textBoxNilai.Focus();
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            int nilai;

            if (int.TryParse(textBoxNilai.Text, out nilai))
            {
                buttonSearch.Enabled = false;

                bool hasil = tree.Search(nilai);
                TampilkanLangkah();
                UpdateTraversal();

                foreach (Node n in tree.SearchTrack)
                {
                    tree.NodeSorot = n;
                    panelTree.Invalidate();
                    await Task.Delay(1500);
                }

                if (hasil == true)
                {
                    listBoxOut.Items.Add("\nNilai " + nilai + " ditemukan");
                    MessageBox.Show("Nilai " + nilai + " ditemukan!");
                }
                else
                {
                    tree.NodeSorot = null;
                    panelTree.Invalidate();
                    listBoxOut.Items.Add("\nNilai " + nilai + " tidak ditemukan");
                    MessageBox.Show("Nilai " + nilai + " tidak ditemukan!");
                }

                textBoxNilai.Enabled = true;
                textBoxNilai.Focus();
                buttonSearch.Enabled = true;

                //if (hasil == true)
                //{
                //    listBoxOut.Items.Add("Nilai " + nilai + " ditemukan");

                //    MessageBox.Show("Nilai " + nilai + " ditemukan!");
                //}
                //else
                //{
                //    listBoxOut.Items.Add("Nilai " + nilai + " tidak ditemukan");

                //    MessageBox.Show("Nilai " + nilai + " tidak ditemukan!");
                //}

                //UpdateTraversal();
                //panelTree.Invalidate();

                //textBoxNilai.Clear();
                //textBoxNilai.Focus();
            }
            else
            {
                MessageBox.Show("Masukkan angka yang valid!");
                textBoxNilai.Focus();
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            tree = new BinarySearchTree(checkBoxModeAVL.Checked);

            listBoxOut.Items.Clear();

            textBoxNilai.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            panelTree.Invalidate();

            textBoxNilai.Focus();
        }

        private void DrawLineTree(
            Graphics g,
            Node node,
            int level,
            int jumlahNode,
            ref int posisi)
        {
            if (node == null)
            {
                return;
            }

            int posisiNode = posisi;

            // Inorder untuk menentukan posisi horizontal
            DrawLineTree(g, node.Left, level + 1, jumlahNode, ref posisi);

            posisiNode = posisi;
            posisi++;

            DrawLineTree(g, node.Right, level + 1, jumlahNode, ref posisi);

            // Menggambar garis dari node ke anak
            int x = HitungX(posisiNode, jumlahNode);
            int y = HitungY(level);

            if (node.Left != null)
            {
                int posisiKiri = CariPosisiInorder(node.Left);
                int xKiri = HitungX(posisiKiri, jumlahNode);
                int yKiri = HitungY(level + 1);

                g.DrawLine(
                    Pens.Black,
                    x,
                    y + diameter / 20, // kalau pakai 20 nanti waktu lagi balancing nodenya gambar nodenya bisa aja dibawah parentnya 
                    xKiri,
                    yKiri - 20
                );
            }

            if (node.Right != null)
            {
                int posisiKanan = CariPosisiInorder(node.Right);
                int xKanan = HitungX(posisiKanan, jumlahNode);
                int yKanan = HitungY(level + 1);

                g.DrawLine(
                    Pens.Black,
                    x,
                    y + diameter / 2,
                    xKanan,
                    yKanan - 20
                );
            }
        }

        private void DrawNodeTree(
            Graphics g,
            Node node,
            int level,
            int jumlahNode,
            ref int posisi)
        {
            if (node == null)
            {
                return;
            }

            DrawNodeTree(g, node.Left, level + 1, jumlahNode, ref posisi);

            int posisiNode = posisi;
            posisi++;

            int x = HitungX(posisiNode, jumlahNode);
            int y = HitungY(level);

            Brush brushNode = Brushes.LightBlue;

            if (node == tree.NodeSorot)
            {
                brushNode = Brushes.LightGreen;
            }

            // Lingkaran node
            g.FillEllipse(
                brushNode,
                x - diameter / 2,
                y - diameter / 2,
                diameter,
                diameter
            );

            g.DrawEllipse(
                Pens.Black,
                x - diameter / 2,
                y - diameter / 2,
                diameter,
                diameter
            );

            // Data node
            string teks = node.Data.ToString();

            Font font = new Font("Arial", 10, FontStyle.Bold);

            SizeF ukuran = g.MeasureString(teks, font);

            g.DrawString(
                teks,
                font,
                Brushes.Black,
                x - ukuran.Width / 2,
                y - ukuran.Height / 2
            );

            // Height dan Balance Factor
            string info = "H:" + node.Height + " BF:" + node.BalanceFactor();

            Font fontInfo = new Font("Arial", 8);

            SizeF ukuranInfo = g.MeasureString(info, fontInfo);

            g.DrawString(
                info,
                fontInfo,
                Brushes.Black,
                x - ukuranInfo.Width / 2,
                y + 23
            );

            DrawNodeTree(g, node.Right, level + 1, jumlahNode, ref posisi);
        }

        private int HitungX(int posisi, int jumlahNode)
        {
            int lebar = panelTree.Width;

            int x = (posisi + 1) * lebar / (jumlahNode + 1);

            return x;
        }

        private int HitungY(int level)
        {
            int y = 30 + (level * 65);

            return y;
        }

        private int CariPosisiInorder(Node node)
        {
            List<Node> hasil = tree.Inorder();

            for (int i = 0; i < hasil.Count; i++)
            {
                if (hasil[i] == node)
                {
                    return i;
                }
            }

            return 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tree = new BinarySearchTree(checkBoxModeAVL.Checked);

            UpdateTraversal();

            panelTree.Invalidate();
        }

        private void checkBoxModeAVL_CheckedChanged(object sender, EventArgs e) // supaya otomatis ubah jadi AVL Tree walau ga insert atau delete data
        {
            if (checkBoxModeAVL.Checked && tree.Root != null)
            {
                List<Node> curNode = tree.Preorder();
                tree = new BinarySearchTree(true);

                foreach(Node n in curNode)
                {
                    tree.Insert(n.Data);
                }

                TampilkanLangkah();
                listBoxOut.Items.Add("Tree di rebalance menjadi AVL Tree");
                UpdateTraversal();
                panelTree.Invalidate();
            }
        }

        private void textBoxNilai_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
