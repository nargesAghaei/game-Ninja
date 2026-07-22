using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game
{
    public partial class FrmChoseLevel : Form
    {
        private byte _currentLevel = 1;
        private bool _isHome;

        private string _selectedTir = ImageAddress.Tir[1];
        private List<string> _selectedNinja = ImageAddress.ninja1;
        private List<string> _selectedNinjaReverse = ImageAddress.ninja1Reverse;
        private byte _diamonds;

        private const byte MinLevel = 1;
        private const byte MaxLevel = 3;

        public FrmChoseLevel()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void FrmChoseLevel_Load(object sender, EventArgs e)
        {
            if (_currentLevel == MinLevel)
                picGhofl.Visible = false;
        }

        private void pictureBoxLevel_Click(object sender, EventArgs e)
        {
            if (picGhofl.Visible)
            {
                MessageBox.Show("این مرحله برای شما باز نیست");
                return;
            }

            Form frmGame;
            if (_currentLevel == 1)
                frmGame = new FrmGameLevel1();
            else if (_currentLevel == 2)
                frmGame = new FrmGameLevel2();
            else
                frmGame = new FrmGameLevel3();

            frmGame.Show();
            Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _currentLevel = _currentLevel == MaxLevel ? MinLevel : (byte)(_currentLevel + 1);
            UpdateLevelDisplay();
        }

        private void btnPrew_Click(object sender, EventArgs e)
        {
            _currentLevel = _currentLevel == MinLevel ? MaxLevel : (byte)(_currentLevel - 1);
            UpdateLevelDisplay();
        }

        private void UpdateLevelDisplay()
        {
            UpdateLockVisibility();

            picTxtL.ImageLocation = "img/L" + _currentLevel + ".png";
            pictureBoxLevel.ImageLocation = "img2/choseLevel" + _currentLevel + ".png";
        }

        private void UpdateLockVisibility()
        {
            if (Parameters.Win)
            {
                if ((Parameters.NextLevel == 2 && _currentLevel == 2) ||
                    (Parameters.NextLevel == 3 && _currentLevel == 3))
                    picGhofl.Visible = false;
            }
            else
            {
                picGhofl.Visible = true;
            }

            if (_currentLevel == MinLevel)
                picGhofl.Visible = false;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            _isHome = true;
            var frmHome = new FrmHome(_isHome);
            Close();
            frmHome.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
