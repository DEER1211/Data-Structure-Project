using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Data_Structure_B_Trio_Plenger
{
    public partial class Form1 : Form
    {
        System.Media.SoundPlayer suaraPop = new System.Media.SoundPlayer(Properties.Resources.Pop);
        int diameter = 40;
        Node nodeHide = null;

        Node nodeHapus = null;

        public Form1()
        {
            InitializeComponent();
        }

        BinarySearchTree tree;

        private int DapatkanKecepatan()
        {
            return 800;
        }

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
                    nodeHide = tree.SearchTrack.Last();

                if (tree.SearchTrack.Count > 0)
                {
                    progressBar1.Minimum = 0;
                    progressBar1.Maximum = Math.Max(1, tree.SearchTrack.Count - 1);
                    progressBar1.Value = 0;
                    progressBar1.Visible = true;
                    progressBar1.Refresh();

                    labelStatus.Text = "Inserting...";
                    labelStatus.Visible = true;
                    labelStatus.Refresh();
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

                    suaraPop.Play(); // Audio saat menelusuri node
                    await Task.Delay(DapatkanKecepatan());
                }

                tree.NodeSorot = nodeHide;
                nodeHide = null;
                panelTree.Invalidate();

                if (tree.SearchTrack.Count > 0)
                {
                    labelStatus.Text = "Done!";
                    labelStatus.Refresh();
                }
                while (indexLangkah < tree.Langkah.Count)
                {
                    listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    indexLangkah++;
                }

                if (hasil == true)
                {
                    listBoxOut.Items.Add(" ✓ Insert " + nilai + " berhasil!");
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    suaraPop.Play(); // Audio sukses
                }
                else
                {
                    suaraPop.Play(); // Audio gagal (duplikat)
                }

                await Task.Delay(1000);

                progressBar1.Visible = false;
                progressBar1.Value = 0;
                labelStatus.Visible = false;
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
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (tree.Root == null)
            {
                panelTree.AutoScrollMinSize = new Size(0, 0);
                string teksKosong = "Tree masih kosong T_T";
                Font font = new Font("Segoe UI", 12, FontStyle.Italic);
                SizeF ukuranTeks = g.MeasureString(teksKosong, font);
                float x = (panelTree.Width - ukuranTeks.Width) / 2;
                float y = (panelTree.Height - ukuranTeks.Height) / 2;
                g.DrawString(teksKosong, font, Brushes.Gray, x, y);
                return;
            }

            int jumlahNode = tree.JumlahNode();
            int tinggiPohon = tree.TinggiPohon();

            int butuhLebar = Math.Max(panelTree.ClientSize.Width, jumlahNode * 60);
            int butuhTinggi = HitungY(tinggiPohon) + 100;

            panelTree.AutoScroll = true;
            panelTree.AutoScrollMinSize = new Size(butuhLebar, butuhTinggi);

            g.TranslateTransform(panelTree.AutoScrollPosition.X, panelTree.AutoScrollPosition.Y);

            int posisi = 0;
            DrawLineTree(g, tree.Root, 0, jumlahNode, ref posisi);
            posisi = 0;
            DrawNodeTree(g, tree.Root, 0, jumlahNode, ref posisi);
        }

        private void TampilkanLangkah()
        {
            listBoxOut.Items.Clear();
            for (int i = 0; i < tree.Langkah.Count; i++)
                listBoxOut.Items.Add(tree.Langkah[i]);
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

                BinarySearchTree pohonLama = new BinarySearchTree(tree.IsAVL);
                List<Node> nodesLama = tree.Preorder();
                foreach (Node n in nodesLama) pohonLama.Insert(n.Data);

                bool ditemukan = pohonLama.Search(nilai);

                if (ditemukan && pohonLama.SearchTrack.Count > 0)
                {
                    progressBar1.Minimum = 0;
                    progressBar1.Maximum = Math.Max(1, pohonLama.SearchTrack.Count);
                    progressBar1.Value = 0;
                    progressBar1.Visible = true;
                    progressBar1.Refresh();

                    labelStatus.Text = "Searching to Delete...";
                    labelStatus.Visible = true;
                    labelStatus.Refresh();

                    for (int i = 0; i < pohonLama.SearchTrack.Count; i++)
                    {
                        if (tree.SearchTrack.Count > i)
                        {
                            tree.NodeSorot = tree.SearchTrack[i];
                        }
                        else
                        {
                            tree.NodeSorot = pohonLama.SearchTrack[i];
                        }
                        panelTree.Invalidate();

                        if (progressBar1.Value < progressBar1.Maximum)
                        {
                            progressBar1.Value += 1;
                            progressBar1.Value -= 1;
                            progressBar1.Value += 1;
                        }

                        suaraPop.Play(); // Audio saat menelusuri node
                        await Task.Delay(DapatkanKecepatan());
                    }

                    tree.NodeSorot = null;
                    nodeHapus = pohonLama.SearchTrack.Last();

                    labelStatus.Text = "Deleting Node " + nilai + "...";
                    labelStatus.Refresh();
                    panelTree.Invalidate();

                    suaraPop.Play(); // Suara peringatan merah
                    await Task.Delay(1500);

                    nodeHapus = null;
                }

                bool hasil = tree.Delete(nilai);

                tree.NodeSorot = null;
                panelTree.Invalidate();

                if (tree.SearchTrack.Count > 0 || ditemukan)
                {
                    labelStatus.Text = "Done!";
                    labelStatus.Refresh();
                }

                int indexLangkah = 0;
                while (indexLangkah < tree.Langkah.Count)
                {
                    listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    indexLangkah++;
                }

                if (hasil == true)
                {
                    listBoxOut.Items.Add(" ✓ Delete " + nilai + " berhasil!");
                    suaraPop.Play(); // Audio sukses
                }
                else
                {
                    listBoxOut.Items.Add(" ❌ Nilai " + nilai + " tidak ditemukan!");
                    suaraPop.Play(); // Audio gagal
                }
                listBoxOut.TopIndex = listBoxOut.Items.Count - 1;

                await Task.Delay(1000);
                progressBar1.Visible = false;
                labelStatus.Visible = false;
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

                    labelStatus.Text = "Searching...";
                    labelStatus.Visible = true;
                    labelStatus.Refresh();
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

                    suaraPop.Play(); // Audio saat menelusuri node
                    await Task.Delay(DapatkanKecepatan());
                }

                if (tree.SearchTrack.Count > 0)
                {
                    labelStatus.Text = "Done!";
                    labelStatus.Refresh();
                }

                while (indexLangkah < tree.Langkah.Count)
                {
                    listBoxOut.Items.Add(tree.Langkah[indexLangkah]);
                    listBoxOut.TopIndex = listBoxOut.Items.Count - 1;
                    indexLangkah++;
                }

                if (hasil == true)
                {
                    listBoxOut.Items.Add(" ✓ Nilai " + nilai + " ditemukan!");
                    suaraPop.Play(); // Audio sukses
                }
                else
                {
                    listBoxOut.Items.Add(" ❌ Nilai " + nilai + " tidak ditemukan!");
                    suaraPop.Play(); // Audio gagal
                }

                listBoxOut.TopIndex = listBoxOut.Items.Count - 1;

                await Task.Delay(1000);

                progressBar1.Visible = false;
                labelStatus.Visible = false;
                progressBar1.Value = 0;

                if (hasil == false)
                {
                    tree.NodeSorot = null;
                }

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

        private async void buttonReset_Click(object sender, EventArgs e)
        {
            buttonReset.Enabled = false;

            labelStatus.Text = "Resetting Tree...";
            labelStatus.Visible = true;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
            progressBar1.Visible = true;

            listBoxOut.Items.Clear();

            for (int i = 0; i <= 100; i += 20)
            {
                progressBar1.Value = i;
                progressBar1.Refresh();

                suaraPop.Play(); // Audio beep pelan beruntun saat loading reset
                await Task.Delay(200);
            }

            tree = new BinarySearchTree(checkBoxModeAVL.Checked);
            textBoxNilai.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            listBoxOut.Items.Add(" 🗑 Tree berhasil di-reset (dikosongkan).");

            panelTree.Invalidate();

            suaraPop.Play(); // Audio sukses

            labelStatus.Text = "Done!";
            labelStatus.Refresh();

            await Task.Delay(800);

            progressBar1.Visible = false;
            labelStatus.Visible = false;
            progressBar1.Value = 0;

            buttonReset.Enabled = true;
            textBoxNilai.Focus();
        }

        private void DrawLineTree(Graphics g, Node node, int level, int jumlahNode, ref int posisi)
        {
            if (node == null) return;

            DrawLineTree(g, node.Left, level + 1, jumlahNode, ref posisi);

            int posisiNode = posisi;
            posisi++;

            DrawLineTree(g, node.Right, level + 1, jumlahNode, ref posisi);

            if (node != nodeHide)
            {
                int x = HitungX(posisiNode, jumlahNode);
                int y = HitungY(level);

                if (node.Left != null && node.Left != nodeHide)
                {
                    int posisiKiri = CariPosisiInorder(node.Left);
                    int xKiri = HitungX(posisiKiri, jumlahNode);
                    int yKiri = HitungY(level + 1);

                    Pen penGaris;

                    if (node.Left == tree.NodeSorot)
                    {
                        penGaris = new Pen(Color.DarkOrange, 3);
                    }
                    else if (node.Left.Data == nodeHapus?.Data)
                    {
                        penGaris = new Pen(Color.Red, 3);
                    }
                    else
                    {
                        penGaris = Pens.Black;
                    }

                    g.DrawLine(penGaris, x, y, xKiri, yKiri);
                    g.DrawLine(penGaris, x, y, xKiri, yKiri);
                }

                if (node.Right != null && node.Right != nodeHide)
                {
                    int posisiKanan = CariPosisiInorder(node.Right);
                    int xKanan = HitungX(posisiKanan, jumlahNode);
                    int yKanan = HitungY(level + 1);

                    Pen penGaris;

                    if (node.Right == tree.NodeSorot)
                    {
                        penGaris = new Pen(Color.DarkOrange, 3);
                    }
                    else if (node.Right.Data == nodeHapus?.Data)
                    {
                        penGaris = new Pen(Color.Red, 3);
                    }
                    else
                    {
                        penGaris = Pens.Black;
                    }

                    g.DrawLine(penGaris, x, y, xKanan, yKanan);
                    g.DrawLine(penGaris, x, y, xKanan, yKanan);
                }
            }
        }

        private void DrawNodeTree(Graphics g, Node node, int level, int jumlahNode, ref int posisi)
        {
            if (node == null) return;

            DrawNodeTree(g, node.Left, level + 1, jumlahNode, ref posisi);

            int posisiNode = posisi;
            posisi++;

            if (node != nodeHide)
            {
                int x = HitungX(posisiNode, jumlahNode);
                int y = HitungY(level);

                Brush brushNode = Brushes.LightBlue;
                int bf = node.BalanceFactor();

                if (tree.IsAVL)
                {
                    if (bf == 1 || bf == -1)
                    {
                        brushNode = Brushes.LightGoldenrodYellow;
                    }
                    else if (bf > 1 || bf < -1)
                    {
                        brushNode = Brushes.LightCoral;
                    }
                }

                if (node == tree.NodeSorot)
                {
                    brushNode = Brushes.LimeGreen;
                }
                else if (nodeHapus != null && node.Data == nodeHapus.Data)
                {
                    brushNode = Brushes.Red;
                }

                g.FillEllipse(brushNode, x - diameter / 2, y - diameter / 2, diameter, diameter);
                g.DrawEllipse(Pens.Black, x - diameter / 2, y - diameter / 2, diameter, diameter);

                string teks = node.Data.ToString();
                Font font = new Font("Segoe UI", 10, FontStyle.Bold);
                SizeF ukuran = g.MeasureString(teks, font);

                Brush warnaTeks = (node == tree.NodeSorot || (nodeHapus != null && node.Data == nodeHapus.Data)) ? Brushes.White : Brushes.Black;
                g.DrawString(teks, font, warnaTeks, x - ukuran.Width / 2, y - ukuran.Height / 2);

                string info = "H:" + node.Height + " BF:" + node.BalanceFactor();
                Font fontInfo = new Font("Segoe UI", 8);
                SizeF ukuranInfo = g.MeasureString(info, fontInfo);
                g.DrawString(info, fontInfo, Brushes.DimGray, x - ukuranInfo.Width / 2, y + 23);
            }

            DrawNodeTree(g, node.Right, level + 1, jumlahNode, ref posisi);
        }

        private int HitungX(int posisi, int jumlahNode)
        {
            int lebarKanvas = Math.Max(panelTree.Width, panelTree.AutoScrollMinSize.Width);
            return (posisi + 1) * lebarKanvas / (jumlahNode + 1);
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
            panelTree.Scroll += (s, args) => panelTree.Invalidate();
            UpdateTraversal();
            panelTree.Invalidate();
        }

        private async void checkBoxModeAVL_CheckedChanged(object sender, EventArgs e)
        {
            if (tree.Root != null)
            {
                checkBoxModeAVL.Enabled = false;

                labelStatus.Text = checkBoxModeAVL.Checked ? "Converting to AVL..." : "Converting to BST...";
                labelStatus.Visible = true;

                progressBar1.Minimum = 0;
                progressBar1.Maximum = 100;
                progressBar1.Value = 0;
                progressBar1.Visible = true;

                listBoxOut.Items.Clear();

                for (int i = 0; i <= 100; i += 20)
                {
                    progressBar1.Value = i;
                    progressBar1.Refresh();
                    await Task.Delay(200);
                }

                List<Node> curNode = tree.Preorder();
                tree = new BinarySearchTree(checkBoxModeAVL.Checked);

                foreach (Node n in curNode)
                {
                    tree.Insert(n.Data);
                }

                TampilkanLangkah();

                if (checkBoxModeAVL.Checked)
                {
                    listBoxOut.Items.Add(" 🔄 Mode AVL Aktif:");
                    listBoxOut.Items.Add("     ↳ Tree diubah & diseimbangkan");
                }
                else
                {
                    listBoxOut.Items.Add(" 🔄 Mode AVL Non-aktif: ");
                    listBoxOut.Items.Add("     ↳Tree diubah menjadi BST");
                }

                UpdateTraversal();
                panelTree.Invalidate();

                suaraPop.Play(); // Audio sukses

                labelStatus.Text = "Done!";
                labelStatus.Refresh();

                await Task.Delay(800);

                progressBar1.Visible = false;
                labelStatus.Visible = false;
                checkBoxModeAVL.Enabled = true;
            }
            else
            {
                tree.IsAVL = checkBoxModeAVL.Checked;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}