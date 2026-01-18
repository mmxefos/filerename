using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FileRename
{
    public partial class SubTitle : Form
    {

        public SubTitle()
        {
            InitializeComponent();
        }


        // プロパティ
        public string SubTitles { set; get; } = null;
        public string Brackets { set; get; } = null;



        private void SubTitle_Load(object sender, EventArgs e)
        {
            this.txtSubTitle.Text = SubTitles.Replace(",", Environment.NewLine);

            if(Brackets == null)
            {
                Brackets = "「」";
            }

            bool flg = false;
            foreach(string itm in cmbBracket.Items)
            {
                if(itm == Brackets)
                {
                    cmbBracket.SelectedItem = itm;
                    flg = true;
                    break;
                }
            }

            if(!flg)
            {
                cmbBracket.Items.Add(Brackets);
                cmbBracket.SelectedItem = Brackets;
            }
        }



        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSubTitle.Text = string.Empty;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SubTitles = this.txtSubTitle.Text.Replace(Environment.NewLine, ",");
            Brackets = this.cmbBracket.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
