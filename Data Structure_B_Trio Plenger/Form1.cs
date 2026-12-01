using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Data_Structure_B_Trio_Plenger
{
    public partial class Form1 : Form
    {
        int diameter = 40;
        Node nodeHide = null;

        public Form1()
        {
            InitializeComponent();
        }

        BinarySearchTree tree;

        private async void buttonInsert_Click(object sender, EventArgs e)
        {
            int nilai;
            if (int.TryParse(textBoxNilai.Text, out nilai))
            {
                buttonInsert.Enabled = false;
                tree.IsAVL = checkBoxModeAVL.Checked;
                listBoxOut.Items.Clear();

                bool hasil = tree.Insert(nilai);

                if (hasil == true && tree.SearchTrack.Count > 0)
                {
                    nodeHide = tree.SearchTrack.Last();
                }

                if (tree.SearchTrack.Count > 0)
                {
                    progressBar1.Minimum = 0;
                    progressBar1.Maximum = Math.Max(1, tree.SearchTrack.Count - 1);
                    progressBar1.Value = 0;
                    progressBar1.Visible = true;
                    progressBar1.Refresh();
                }

                int indexLangkah = 0;

                for (int i = 0; i < tree.SearchTrack.Count - 1; i++)
                {
                    Node n = tree.SearchTrack[i];
                    tree.NodeSorot = n;
                    panelTree.Invalidate();

                    if (indexLangkah < tree.Langkah.Count)
                    {
                        listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                        listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                        indexLangkah++;
                    }

                    if (progressBar1.Value < progressBar1.Maximum)
                    {
                        progressBar1.Value += 1;
                        progressBar1.Value -= 1;
                        progressBar1.Value += 1;
                    }
                    await Task.Delay(1000);
                }

                tree.NodeSorot = nodeHide;
                nodeHide = null;
                panelTree.Invalidate();

                while (indexLangkah < tree.Langkah.Count)
                {
                    listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    indexLangkah++;
                }

                if (hasil == true)
                {
                    listBoxOut.Items.Add("Insert " + nilai + " berhasil");
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                }

                await Task.Delay(1000);

                progressBar1.Visible = false;
                progressBar1.Value = 0;
                tree.NodeSorot = null;
                panelTree.Invalidate();

                UpdateTraversal();
                textBoxNilai.Clear();
                textBoxNilai.Focus();
                buttonInsert.Enabled = true;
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
                g.DrawString("Tree masih kosong", new Font("Arial", 12), Brushes.Gray, 110, 120);
                return;
            }

            int jumlahNode = tree.JumlahNode();
            int posisi = 0;

            DrawLineTree(g, tree.Root, 0, jumlahNode, ref posisi);
            posisi = 0;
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
            textBox1.Text = TampilkanTraversal(tree.Preorder());
            textBox2.Text = TampilkanTraversal(tree.Inorder());
            textBox3.Text = TampilkanTraversal(tree.Postorder());
        }

        private string TampilkanTraversal(List<Node> hasil)
        {
            string teks = "";
            for (int i = 0; i < hasil.Count; i++)
            {
                teks += hasil[i].Data;
                if (i < hasil.Count - 1) teks += " ";
            }
            return teks;
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            int nilai;

            if (int.TryParse(textBoxNilai.Text, out nilai))
            {
                buttonDelete.Enabled = false;
                tree.IsAVL = checkBoxModeAVL.Checked;
                listBoxOut.Items.Clear();

                bool hasil = tree.Delete(nilai);

                if (tree.SearchTrack.Count > 0)
                {
                    progressBar1.Minimum = 0;
                    progressBar1.Maximum = tree.SearchTrack.Count;
                    progressBar1.Value = 0;
                    progressBar1.Visible = true;
                    progressBar1.Refresh();
                }

                int indexLangkah = 0;

                for (int i = 0; i < tree.SearchTrack.Count; i++)
                {
                    Node n = tree.SearchTrack[i];
                    if (n != null)
                    {
                        tree.NodeSorot = n;
                        panelTree.Invalidate();

                        if (indexLangkah < tree.Langkah.Count)
                        {
                            listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                            listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                            indexLangkah++;
                        }

                        if (progressBar1.Value < progressBar1.Maximum)
                        {
                            progressBar1.Value += 1;
                            progressBar1.Value -= 1;
                            progressBar1.Value += 1;
                        }
                        await Task.Delay(1000);
                    }
                }

                tree.NodeSorot = null;
                panelTree.Invalidate();

                while (indexLangkah < tree.Langkah.Count)
                {
                    listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    indexLangkah++;
                }

                if (hasil == true)
                {
                    listBoxOut.Items.Add("Delete " + nilai + " berhasil");
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                }

                await Task.Delay(1000);
                progressBar1.Visible = false;
                progressBar1.Value = 0;

                UpdateTraversal();
                textBoxNilai.Clear();
                textBoxNilai.Focus();
                buttonDelete.Enabled = true;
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
                listBoxOut.Items.Clear();

                bool hasil = tree.Search(nilai);

                if (tree.SearchTrack.Count > 0)
                {
                    progressBar1.Minimum = 0;
                    progressBar1.Maximum = tree.SearchTrack.Count;
                    progressBar1.Value = 0;
                    progressBar1.Visible = true;
                    progressBar1.Refresh();
                }

                int indexLangkah = 0;

                for (int i = 0; i < tree.SearchTrack.Count; i++)
                {
                    Node n = tree.SearchTrack[i];
                    tree.NodeSorot = n;
                    panelTree.Invalidate();

                    if (indexLangkah < tree.Langkah.Count)
                    {
                        listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                        listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                        indexLangkah++;
                    }

                    if (progressBar1.Value < progressBar1.Maximum)
                    {
                        progressBar1.Value += 1;
                        progressBar1.Value -= 1;
                        progressBar1.Value += 1;
                    }
                    await Task.Delay(1000);
                }

                while (indexLangkah < tree.Langkah.Count)
                {
                    listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    indexLangkah++;
                }

                if (hasil == true)
                {
                    listBoxOut.Items.Add("\nNilai " + nilai + " ditemukan");
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    MessageBox.Show("Nilai " + nilai + " ditemukan!");
                }
                else
                {
                    tree.NodeSorot = null;
                    panelTree.Invalidate();
                    listBoxOut.Items.Add("\nNilai " + nilai + " tidak ditemukan");
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    MessageBox.Show("Nilai " + nilai + " tidak ditemukan!");
                }

                await Task.Delay(1000);
                progressBar1.Visible = false;
                progressBar1.Value = 0;

                tree.NodeSorot = null;
                panelTree.Invalidate();
                UpdateTraversal();

                textBoxNilai.Enabled = true;
                textBoxNilai.Focus();
                buttonSearch.Enabled = true;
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

        private void DrawLineTree(Graphics g, Node node, int level, int jumlahNode, ref int posisi)
        {
            if (node == null) return;
            if (node == nodeHide) return;

            int posisiNode = posisi;

            DrawLineTree(g, node.Left, level + 1, jumlahNode, ref posisi);
            posisiNode = posisi;
            posisi++;
            DrawLineTree(g, node.Right, level + 1, jumlahNode, ref posisi);

            int x = HitungX(posisiNode, jumlahNode);
            int y = HitungY(level);

            if (node.Left != null)
            {
                int posisiKiri = CariPosisiInorder(node.Left);
                int xKiri = HitungX(posisiKiri, jumlahNode);
                int yKiri = HitungY(level + 1);
                g.DrawLine(Pens.Black, x, y + diameter / 20, xKiri, yKiri - 20);
            }

            if (node.Right != null)
            {
                int posisiKanan = CariPosisiInorder(node.Right);
                int xKanan = HitungX(posisiKanan, jumlahNode);
                int yKanan = HitungY(level + 1);
                g.DrawLine(Pens.Black, x, y + diameter / 2, xKanan, yKanan - 20);
            }
        }

        private void DrawNodeTree(Graphics g, Node node, int level, int jumlahNode, ref int posisi)
        {
            if (node == null) return;
            if (node == nodeHide) return;

            DrawNodeTree(g, node.Left, level + 1, jumlahNode, ref posisi);

            int posisiNode = posisi;
            posisi++;

            int x = HitungX(posisiNode, jumlahNode);
            int y = HitungY(level);

            Brush brushNode = Brushes.LightBlue;
            if (node == tree.NodeSorot) brushNode = Brushes.LightGreen;

            g.FillEllipse(brushNode, x - diameter / 2, y - diameter / 2, diameter, diameter);
            g.DrawEllipse(Pens.Black, x - diameter / 2, y - diameter / 2, diameter, diameter);

            string teks = node.Data.ToString();
            Font font = new Font("Arial", 10, FontStyle.Bold);
            SizeF ukuran = g.MeasureString(teks, font);
            g.DrawString(teks, font, Brushes.Black, x - ukuran.Width / 2, y - ukuran.Height / 2);

            string info = "H:" + node.Height + " BF:" + node.BalanceFactor();
            Font fontInfo = new Font("Arial", 8);
            SizeF ukuranInfo = g.MeasureString(info, fontInfo);
            g.DrawString(info, fontInfo, Brushes.Black, x - ukuranInfo.Width / 2, y + 23);

            DrawNodeTree(g, node.Right, level + 1, jumlahNode, ref posisi);
        }

        private int HitungX(int posisi, int jumlahNode)
        {
            return (posisi + 1) * panelTree.Width / (jumlahNode + 1);
        }

        private int HitungY(int level)
        {
            return 30 + (level * 65);
        }

        private int CariPosisiInorder(Node node)
        {
            List<Node> hasil = tree.Inorder();
            for (int i = 0; i < hasil.Count; i++)
            {
                if (hasil[i] == node) return i;
            }
            return 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tree = new BinarySearchTree(checkBoxModeAVL.Checked);
            UpdateTraversal();
            panelTree.Invalidate();
        }

        private void checkBoxModeAVL_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxModeAVL.Checked && tree.Root != null)
            {
                List<Node> curNode = tree.Preorder();
                tree = new BinarySearchTree(true);

                foreach (Node n in curNode)
                {
                    tree.Insert(n.Data);
                }

                TampilkanLangkah();
                listBoxOut.Items.Add("Tree di rebalance menjadi AVL Tree");
                UpdateTraversal();
                panelTree.Invalidate();
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}