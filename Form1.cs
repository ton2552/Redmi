using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RandomPrizeWinForms
{
    public partial class Form1 : Form
    {
        private List<string> participants = new List<string>();
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                participants.Add(name);
                lstParticipants.Items.Add(name);
                txtName.Clear();
                txtName.Focus();
                lblWinner.Text = "ผู้ได้รับรางวัล: -";
            }
            else
            {
                MessageBox.Show("กรุณากรอกชื่อก่อนเพิ่ม", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            if (participants.Count > 0)
            {
                int index = random.Next(participants.Count);
                string winner = participants[index];
                lblWinner.Text = $"ผู้ได้รับรางวัล: {winner} 🎉";
            }
            else
            {
                MessageBox.Show("ไม่มีรายชื่อให้สุ่ม กรุณาเพิ่มชื่อก่อน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            participants.Clear();
            lstParticipants.Items.Clear();
            lblWinner.Text = "ผู้ได้รับรางวัล: -";
        }
    }
}
