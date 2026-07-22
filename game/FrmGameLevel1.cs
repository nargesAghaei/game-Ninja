using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace game
{
    public partial class FrmGameLevel1 : Form
    {
        bool isHome;
        string jahat = "R";
        byte num = 1;
        byte speadForTir = 10;
        byte hearts = 3;
        byte spead = 10;
        byte almas = 0;
        byte second = 60;
        byte minute = 1;
        byte key = 0;
        List<PictureBox> listTir;
        List<PictureBox> listDoshman;
        int speadForJump = 100;
        bool isFalling=true;
        
        public FrmGameLevel1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, panel1, new object[] { true });

        }
        private void FrmGameLevel1_Load(object sender, EventArgs e)
        {
            listTir=new List<PictureBox> { picTirD1,picTirD2,picTirD3 };
            listDoshman =new List<PictureBox> { picDoshman1, picDoshman2, picDoshman3 };
            picTir.Left = picNinja.Left;
            //timerT.Enabled = true;
            picTir.ImageLocation = Parameters.SelectedTir;
        }
        public OperationResult<bool> Win()
        {
            if (picNinja.Bounds.IntersectsWith(lblEnd.Bounds))
            {
                if (key == 5)
                {
                    picZendan.Visible = false;
                    return OperationResult<bool>.Success("بردی",true);
                }
                else
                    return OperationResult<bool>.Success("کلید های شما کافی نیست", false);
            }
            return OperationResult<bool>.Failed("");
        }
        public void Point()
        {
            List<PictureBox> picList = FoundControls<PictureBox>.Found(panel1);
            foreach(PictureBox pic in picList)
            {
                if (!pic.Visible) continue;
                if (pic.Tag?.ToString() == "Key" && picNinja.Bounds.IntersectsWith(pic.Bounds))
                {
                    key++;
                    lblKey.Text = key.ToString();
                    pic.Visible = false;
                }
                else if (pic.Tag?.ToString() == "Almas" && picNinja.Bounds.IntersectsWith(pic.Bounds))
                {
                    almas++;
                    lblAlmas.Text = almas.ToString();
                    pic.Visible = false;
                }
                
            }
            
        }
        private void btnHome_Click(object sender, EventArgs e)
        {
            FrmHome frmHome = new FrmHome(isHome=true);
            frmHome.Show();
            this.Close();
        }
        public OperationResult Lose()
        {
            foreach (Control heart in this.Controls)
            {
                if (heart is PictureBox h &&
                    h.Tag?.ToString() == "heart" &&
                    h.Visible)
                {
                    h.Visible = false;
                    hearts--;
                    break;
                }
            }

            if (hearts <= 0)
                return OperationResult.Success("باختی");

            return OperationResult.Failed("");

        }
        private void timerMove_Tick(object sender, EventArgs e)
        {
            
            int oldLeft = picNinja.Left;
            int oldTop = picNinja.Top;
            num++;
            if (num == 2)
                num = 0;

            
            if (jahat == "R")
            {
                picNinja.Left += spead;
                picTir.Left += spead;
                picNinja.ImageLocation = Parameters.SelectedNinja[num];
            }
            else
            {
                picNinja.Left -= spead;
                picTir.Left -= spead;
                picNinja.ImageLocation = Parameters.SelectedNinjaReverse[num];
            }

            Point();
            List<PictureBox> piclist = FoundControls<PictureBox>.Found(panel1);
            foreach(PictureBox pic in piclist)
            {
                if (pic.Tag?.ToString() == "doshman" && picNinja.Bounds.IntersectsWith(pic.Bounds))
                {
                    picNinja.Location = lblSatrt.Location;
                    var lose = Lose();
                    if (lose.IsSuccess)
                    {
                        timerMove.Enabled = true;
                        btnLeft.Enabled = false;
                        btnRight.Enabled = false;
                        DialogResult r = MessageBox.Show(lose.Message);
                        
                        if (r == DialogResult.OK)
                        {
                            var frmChoseLevel = new FrmChoseLevel();
                            frmChoseLevel.Show();
                            this.Close();
                        }
                            
                    }
                    else
                    {
                        picNinja.Location = lblSatrt.Location;
                        timerMove.Enabled = true;
                    }
                }
            }
            List<Label> list = FoundControls<Label>.Found(panel1);
            foreach (Label label in list)
            {
                if (label.Tag?.ToString() == "Tigh" && picNinja.Bounds.IntersectsWith(label.Bounds))
                {
                    label.Left = -500;
                    var lose = Lose();
                    picNinja.Left = oldLeft;
                    picNinja.Top = oldTop;
                    if (lose.IsSuccess)
                        {
                            timerMove.Enabled = true;
                            btnLeft.Enabled = false;
                            btnRight.Enabled = false;
                            DialogResult r= MessageBox.Show(lose.Message);
                        
                        if (r == DialogResult.OK)
                        {
                            var frmChoseLevel = new FrmChoseLevel();
                            frmChoseLevel.Show();
                            this.Close();
                        }
                                
                        }
                    else
                    {
                        picNinja.Location=lblSatrt.Location;
                        timerMove.Enabled = true;
                    }
                }
                else if (label.Tag?.ToString() == "bridge")
                {
                    
                    if (picNinja.Bounds.IntersectsWith(label.Bounds))//برای عبور نکردن از صخره
                    {
                        picNinja.Left = oldLeft;
                        picNinja.Top = oldTop;
                    }
                    
                    if (picNinja.Bottom == label.Top &&
                        (picNinja.Right <= label.Left || picNinja.Left >= label.Right))
                    {

                        Label bridgeBelow = null;
                        foreach (Label lbl in list)  
                        {
                            if (lbl.Tag?.ToString() == "bridge" &&
                                lbl.Top >= picNinja.Bottom &&
                                picNinja.Right > lbl.Left &&
                                picNinja.Left < lbl.Right)
                            {
                                bridgeBelow = lbl;
                                break;  
                            }
                        }

                        if (bridgeBelow != null)
                        {
                            picNinja.Top = bridgeBelow.Top - picNinja.Height;
                        }
                        else
                        {
                            picNinja.Top = lblZamin.Top - picNinja.Height;
                        }

                        return;

                    }
                }
            }

            timerMove.Enabled = false;
            
            var win = Win();
            if (win.IsSuccess)
            {
                if (win.Data)
                {
                    picZendan.Visible = false;
                    Parameters.Almas = almas;
                    Parameters.Win = true;
                    Parameters.NextLevel = 2;
                    DialogResult r = MessageBox.Show(win.Message);
                    if (r == DialogResult.OK)
                    {
                        var frmChoseLevel = new FrmChoseLevel();
                        frmChoseLevel.Show();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show(win.Message);
                    return;
                }
            }
            else
                return;
        }
        private void btnLeft_Click(object sender, EventArgs e)
        {
            jahat = "L";
        }
        private void btnRight_Click(object sender, EventArgs e)
        {
            jahat = "R";
        }
        private void FrmGame_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                timerJump.Enabled = false;
                picNinja.ImageLocation = Parameters.SelectedNinja[2];
            }
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Left)
            {
                timerMove.Enabled = false;
                picNinja.ImageLocation = Parameters.SelectedNinja[3];
            }

        }
        private void btnLeft_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                timerMove.Enabled = true;
            }
        }
        private void btnLeft_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                timerMove.Enabled = false;
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left)
            {
                jahat = "L";
                timerMove.Enabled = true;
                return true;
            }
            else if (keyData == Keys.Right)
            {
                jahat = "R";
                timerMove.Enabled = true;
                return true;
            }
            else if (keyData == Keys.Up)
            {
                timerJump.Enabled = true;
                return true;
            }
            else if(keyData == Keys.Space)
            {
                picTir.Location = picNinja.Location;
                picTir.Visible = true;
                timerTigh.Enabled = true;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void timerJump_Tick(object sender, EventArgs e)
        {
            
                if (isFalling)
                {
                    if(picNinja.Bottom!=lblZamin.Top)
                        picNinja.Top -= speadForJump;
                    if (jahat == "L")
                        picNinja.Left -= 25;
                    else if (jahat == "R")
                        picNinja.Left += 25;
                    Point();
                    timerJump.Enabled = false;
                    timerFall.Enabled = true;
                }
                
                isFalling = false;
            
        }
        private void timerFall_Tick(object sender, EventArgs e)
        {
            Point();
            isFalling = true;
            List<Label> list = FoundControls<Label>.Found(panel1);
            
            list = list.OrderBy(l => Math.Abs(l.Top - picNinja.Bottom)).ToList();
            foreach (Label label in list)
            {
                picNinja.Left += 5;
                if (label.Tag?.ToString().Trim().ToLower() == "bridge")
                {
                    if (picNinja.Right >= label.Left && picNinja.Left < label.Right )
                    {
                        picNinja.Top = label.Top - picNinja.Height;
                        //picNinja.Left = label.Left;
                        timerFall.Enabled = false;
                        return;
                    }
                    else
                    {
                        picNinja.Top = lblZamin.Top - picNinja.Height;
                        timerFall.Enabled = false;
                    }
                    
                }
            }
        }
        private void btnTigh_Click(object sender, EventArgs e)
        {
            picTir.Location = picNinja.Location;
            picTir.Visible = true;
            timerTigh.Enabled = true;
        }
        private void timerTigh_Tick(object sender, EventArgs e)
        {
            List<PictureBox> picList=FoundControls<PictureBox>.Found(panel1);
            foreach (PictureBox pic in picList)
            {
                if (pic.Tag?.ToString() == "doshman" && picTir.Bounds.IntersectsWith(pic.Bounds))
                {
                    timerTigh.Enabled = false;
                    pic.Visible = false;
                    pic.Top = -6000;
                    pic.Left = -6000;
                    picTir.Visible = false;
                    
                    return;
                }
            }
            if (jahat == "L")
                picTir.Left -= speadForTir;
            else if (jahat == "R")
                picTir.Left += speadForTir;
        }
        
        private void timerTirDoshman_Tick(object sender, EventArgs e)
        {
            bool allFinished = true;

            for (int i = 0; i < listTir.Count; i++)
            {
                if (!listTir[i].Visible)
                    continue;

                listTir[i].Left -= speadForTir;

                if (listTir[i].Bounds.IntersectsWith(picNinja.Bounds))
                {
                    var lose = Lose();
                    if (lose.IsSuccess)
                    {
                        TurnOffTimer();
                        MessageBox.Show(lose.Message);
                        new FrmChoseLevel().Show();
                        this.Close();
                        return;
                    }

                    picNinja.Location = lblSatrt.Location;
                    listTir[i].Visible = false;
                }
                else if (listTir[i].Right < 0)
                {
                    listTir[i].Visible = false;
                }

                if (listTir[i].Visible)
                    allFinished = false;
            }

            if (allFinished)
            {
                timerTirDoshman.Enabled = false;
                timerT.Enabled = true;
            }

        }
        public void TurnOffTimer()
        {
            timerMove.Enabled = false;
            timerJump.Enabled = false;
            timerFall.Enabled = false;
            timerT.Enabled = false;
            timerTigh.Enabled = false;
            //timerTime.Enabled = false;
            timerTirDoshman.Enabled = false;
        }
        private void timerT_Tick(object sender, EventArgs e)
        {
            timerT.Enabled = false;

            for (int i = 0; i < listTir.Count; i++)
            {
                listTir[i].Location = listDoshman[i].Location;
                listTir[i].Visible = true;
            }

            timerTirDoshman.Enabled = true;
        }
        private void timerTime_Tick(object sender, EventArgs e)
        {
            while (second > 0)
            {
                second--;
                lblMinute.Text = "0" + minute;
                lblSecond.Text = second < 10 ? "0" + second : second.ToString();
                return;
            }
            if (second == 0 && minute == 0)
            {
                timerTime.Enabled = false;
                DialogResult r = MessageBox.Show("باختی");
                if (r == DialogResult.OK)
                {
                    var frmChoseLevel = new FrmChoseLevel();
                    frmChoseLevel.Show();
                    this.Close();
                }
                    
            }
            minute--;
            second = 59;
            lblMinute.Text = "0" + minute;
            lblSecond.Text = second.ToString();

        }
        private void btnParesh_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isFalling)
            {
                timerJump.Enabled = false;
            }
        }
        private void btnParesh_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                timerJump.Enabled = false;
                timerFall.Enabled = true;
            }
        }

    }
}
