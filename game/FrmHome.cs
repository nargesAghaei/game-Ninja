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
    public partial class FrmHome : Form
    {
        public FrmChoseLevel FrmChoseLevel;
        public FrmAdvancment FrmAdvancment;

        private bool _isSoundOn = true;
        private bool _isHome;
        private byte _diamonds;

        private string _selectedTir = ImageAddress.Tir[1];
        private List<string> _selectedNinja = ImageAddress.ninja1;
        private List<string> _selectedNinjaReverse = ImageAddress.ninja1Reverse;

        private const string StartBackgroundPath = "img/startBack.jpg";
        private const string MainBackgroundPath = "img/background.jpg";
        private const string SoundOnImagePath = "img/soundOn.png";
        private const string SoundOffImagePath = "img/soundOff.png";

        public FrmHome(bool isHome = default)
        {
            InitializeComponent();
            DoubleBuffered = true;
            _isHome = isHome;
        }

        private void FrmHome_Load(object sender, EventArgs e)
        {
            if (_isHome)
                return;

            SetIntroControlsVisible(false);
            BackgroundImage = Image.FromFile(StartBackgroundPath);
            pictureBoxLogo.Visible = true;
            timerAnimation.Enabled = true;
        }

        private void timerAnimation_Tick(object sender, EventArgs e)
        {
            timerAnimation.Enabled = false;
            BackgroundImage = Image.FromFile(MainBackgroundPath);
            pictureBoxLogo.Visible = false;
            SetIntroControlsVisible(true);
        }

        private void SetIntroControlsVisible(bool visible)
        {
            btnPlay.Visible = visible;
            btnExit.Visible = visible;
            btnSound.Visible = visible;
            btnShadowHaven.Visible = visible;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            var frmChoseLevel = new FrmChoseLevel();
            DoubleBuffered = true;
            Hide();
            frmChoseLevel.ShowDialog();
        }

        private void btnShadowHaven_Click(object sender, EventArgs e)
        {
            var frmAdvancment = new FrmAdvancment();
            Hide();
            frmAdvancment.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "آیا از خروج از برنامه مطمئن هستید؟",
                "خروج",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void btnSound_Click(object sender, EventArgs e)
        {
            _isSoundOn = !_isSoundOn;
            btnSound.BackgroundImage = Image.FromFile(
                _isSoundOn ? SoundOnImagePath : SoundOffImagePath);
        }
    }
}
