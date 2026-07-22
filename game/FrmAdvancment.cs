using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game
{
    public partial class FrmAdvancment : Form
    {
        bool isHome;
        int numForTirMiddle = 2;
        int numForTirRight = 3;
        int numForTirLeft = 1;
        byte numForNinja = 1;
        byte Alams=Parameters.Almas;
        byte shop;
        List<byte> shopTir = new List<byte> { 6, 7, 8, 9, 10, 30 };
        List<bool> isOpen = new List<bool> { true, false, false, false, false, false };
        public FrmAdvancment()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }
        private void FrmAdvancment_Load(object sender, EventArgs e)
        {
            ApplyEqualHeaderWidthAndHeight();
            lblAlmas.Text = Alams.ToString();
        }
        private void FrmAdvancment_Resize(object sender, EventArgs e)
        {
            ApplyEqualHeaderWidthAndHeight();
        }
        private void ApplyEqualHeaderWidthAndHeight()
        {
            if (tabControl1.TabPages.Count == 2)
            {
                int requiredWidth = tabControl1.Width / 2;
                int fixedWidth = requiredWidth - 1;

                int fixedHeight = 50;

                tabControl1.ItemSize = new Size(fixedWidth, fixedHeight);

                tabControl1.PerformLayout();

                tabControl1.Refresh();
            }
        }
        private void Home()
        {
            var frmHome = new FrmHome(isHome = true);
            this.Hide();
            frmHome.ShowDialog();
        }
        private void btnHome_Click(object sender, EventArgs e)
        {
            Home();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Home();
        }
        private void UpdateImages()
        {
            int left = numForTirMiddle - 1;
            int right = numForTirMiddle + 1;

            if (left == 0)
                left = 6;

            if (right > 6)
                right = 1;

            picboxTir1.ImageLocation = $"img2/shop{left}.png";
            picboxTir2.ImageLocation = $"img2/shop{numForTirMiddle}.png";
            picboxTir3.ImageLocation = $"img2/shop{right}.png";

            tabPage1.BackgroundImage =
                Image.FromFile($"img2/shopTir{numForTirMiddle}.png");

            Parameters.SelectedTir =
                ImageAddress.Tir[numForTirMiddle - 1];
        }
        private void picboxNext_Click(object sender, EventArgs e)
        {
            numForTirMiddle++;

            if (numForTirMiddle > 6)
                numForTirMiddle = 1;

            UpdateImages();
        }

        private void picboxPrew_Click(object sender, EventArgs e)
        {
            numForTirMiddle--;

            if (numForTirMiddle < 1)
                numForTirMiddle = 6;

            UpdateImages();
        }

        private void picboxNNext_Click(object sender, EventArgs e)
        {
            if (numForNinja == 3)
                numForNinja = 0;
            numForNinja++;
            tabPage2.BackgroundImage = Image.FromFile("img2/ninja" + numForNinja + ".png");
            if (numForNinja == 1)
            {
                Parameters.SelectedNinja = ImageAddress.ninja1;
                Parameters.SelectedNinjaReverse= ImageAddress.ninja1Reverse;
            }
            else if (numForNinja == 2)
            {
                Parameters.SelectedNinja = ImageAddress.ninja2;
                Parameters.SelectedNinjaReverse = ImageAddress.ninja2Reverse;
            }
            else
            {
                Parameters.SelectedNinja = ImageAddress.ninja3;
                Parameters.SelectedNinjaReverse = ImageAddress.ninja3Reverse;
            }

        }

        private void picboxNPrew_Click(object sender, EventArgs e)
        {
            if (numForNinja == 1)
                numForNinja = 4;
            numForNinja--;
            tabPage2.BackgroundImage = Image.FromFile("img2/ninja" + numForNinja + ".png");
            if (numForNinja == 1)
            {
                Parameters.SelectedNinja = ImageAddress.ninja1;
                Parameters.SelectedNinjaReverse = ImageAddress.ninja1Reverse;
            }
            else if (numForNinja == 2)
            {
                Parameters.SelectedNinja = ImageAddress.ninja2;
                Parameters.SelectedNinjaReverse = ImageAddress.ninja2Reverse;
            }
            else
            {
                Parameters.SelectedNinja = ImageAddress.ninja3;
                Parameters.SelectedNinjaReverse = ImageAddress.ninja3Reverse;
            }
        }

        private void picShop_Click(object sender, EventArgs e)
        {
            if (picGhofl.Visible)
            {
                if (shopTir[numForTirMiddle] <= Alams)
                {
                    picGhofl.Visible = false;
                    Parameters.Almas -= shop;
                    lblAlmas.Text =Parameters.Almas.ToString();
                }
                else
                    MessageBox.Show("تعداد الماس شما کافی نیست");
            }
            else return;

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
