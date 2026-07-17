using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FileRename
{
    public partial class FileRename : Form
    {
        private string subTitle = string.Empty;
        private string Bracket = null;




        //------------------------------------------------------------------
        // コンストラクター
        //------------------------------------------------------------------
        public FileRename()
        {
            InitializeComponent();

            // 初期値読み込み

            // 
        }


        //------------------------------------------------------------------
        // メニュー
        //------------------------------------------------------------------
        // 「終了」押下
        private void MenuEnd_Click(object sender, EventArgs e)
        {
            Close();
        }

        // 「タイトル入力...」押下
        private void MenuTitle_Click(object sender, EventArgs e)
        {
            using(SubTitle st = new SubTitle())
            {
                st.SubTitles = subTitle;
                st.Brackets = Bracket;
                DialogResult dr = st.ShowDialog();

                if(dr == DialogResult.OK)
                {
                    subTitle = st.SubTitles;
                    Bracket = st.Brackets;
                }

                Console.WriteLine("");
            }
        }

        private void MenuOption_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExec_Click(object sender, EventArgs e)
        {
            try
            {
                // チェック状態チェック
                bool flg = false;
                foreach(DataGridViewRow row  in dgDisp.Rows)
                {
                    if ((bool)row.Cells["clmCheck"].Value == true)
                    {
                        flg = true;
                        break;
                    }
                }

                if(flg == false)
                {
                    return;
                }

                // 実行確認メッセージ
                string msg = "変換します。大丈夫?";
                DialogResult dr = MessageBox.Show(msg, "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (dr == DialogResult.OK)
                {
                    foreach(DataGridViewRow row in dgDisp.Rows)
                    {
                        if((bool)row.Cells["clmCheck"].Value == true)
                        {
                            // 名称変更実行
                            Tool.Rename(this.txtFolder.Text, (string)row.Cells["clmBefore"].Value, (string)row.Cells["clmAfter"].Value);
                        }
                    }
                }

                // 再表示(更新ボタン押下処理)
                btnUpdate_Click(this.btnUpdate, null);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // チェック
                if (this.txtFolder.Text.Trim() == string.Empty)
                {
                    Tool.ErrorMsg("フォルダが指定されていません");
                    return;
                }


                if (File.Exists(this.txtFolder.Text.Trim()))
                {
                    Tool.ErrorMsg("指定のフォルダが存在しません");
                    return;
                }


                // 指定フォルダ以下のファイルをすべて取得
                System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(this.txtFolder.Text.Trim());
                IEnumerable<System.IO.FileInfo> files = di.EnumerateFiles("*", System.IO.SearchOption.TopDirectoryOnly);


                List<Info> lst = new List<Info>();

                // ファイル名取得
                foreach (System.IO.FileInfo f in files)
                {
                    Info info = new Info(f.Name, f.LastWriteTime, f.Name);
                    lst.Add(info);
                }



                // ソート
                if (this.rdoSortName.Checked)
                {
                    // OrderBy を使ったほうが直感的で、比較演算のミスを防げます
                    lst = lst.OrderBy(x => Tool.getNum(x.name)).ToList();
                }
                else
                {
                    // 日時ソート
                    lst.Sort((a, b) =>
                    {
                        // まず日時で比較
                        int res = a.dt.CompareTo(b.dt);

                        // 日時が同じ(0)なら、名前（数値）で比較した結果を返す
                        if (res == 0)
                        {
                            res = Tool.getNum(a.name).CompareTo(Tool.getNum(b.name));
                        }

                        return res;
                    });
                }

                // サブタイトル取得
                string[] subtitle = null;
                if (subTitle != string.Empty)
                {
                    subtitle = subTitle.Split(',');
                }

                // 括弧取得
                string[] bracket = new string[2]{ string.Empty, string.Empty };
                if (Bracket != string.Empty)
                {
                    string[] bkt = Tool.Split(Bracket, 1);
                    if(bkt != null)
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            if (bkt.Length > i)
                            {
                                bracket[i] = bkt[i];
                            }
                            //else
                            //{
                            //    bracket[i] = string.Empty;
                            //}
                        }
                    }
                }


                // 変換
                int index = 0;
                foreach (Info info in lst)
                {
                    // 置換
                    if (ckModeReplace.Checked)
                    {
                        if(txtSearch.Text != string.Empty)
                        {
                            info.ex_name = Regex.Replace(info.name, txtSearch.Text, txtReplace.Text);
                        }
                    }

                    // サブタイトル
                    if (ckModeSubtitle.Checked)
                    {
                        string name = Path.GetFileNameWithoutExtension(info.ex_name);
                        string ext = Path.GetExtension(info.ex_name);
                        string sub = string.Empty;
                        if(subtitle != null && subtitle.Length > index)
                        {
                            sub = string.Format("{1}{0}{2}", subtitle[index], bracket[0], bracket[1]);
                            info.ex_name = string.Format("{0} {1}{2}", name, sub, ext);
                        }

                    }

                    index++;
                }


                // グリッドに表示
                DispGrid(lst);


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }


        // ドラッグ&ドロップ

        private void txtFolder_DragDrop(object sender, DragEventArgs e)
        {
            // ファイルが渡されていなければ、何もしない
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            // 渡されたファイルに対して処理を行う
            foreach (var filePath in (string[])e.Data.GetData(DataFormats.FileDrop))
            {
                this.txtFolder.Text = filePath;
            }
        }


        private void txtFolder_DragEnter(object sender, DragEventArgs e)
        {
            // ドラッグドロップ時にカーソルの形状を変更
            e.Effect = DragDropEffects.All;
        }



        private void btnFolderDialog_Click(object sender, EventArgs e)
        {
            using(FolderBrowserDialog fbDialog = new FolderBrowserDialog())
            {
                // ダイアログの説明文を指定する
                fbDialog.Description = "フォルダを開く";

                // デフォルトのフォルダを指定する
                fbDialog.SelectedPath = @"C:";

                // 「新しいフォルダーの作成する」ボタンを表示する
                //fbDialog.ShowNewFolderButton = true;

                //フォルダを選択するダイアログを表示する
                if (fbDialog.ShowDialog() == DialogResult.OK)
                {
                    this.txtFolder.Text = fbDialog.SelectedPath;
                    Console.WriteLine(fbDialog.SelectedPath);
                }
                else
                {
                    Console.WriteLine("キャンセルされました");
                }

                // オブジェクトを破棄する
                //fbDialog.Dispose();

            }

        }



        private void DispGrid(List<Info> lst)
        {
            // グリッドに表示
            dgDisp.Rows.Clear();


            foreach (Info info in lst)
            {
                bool check = false;
                if(info.name != info.ex_name)
                {
                    check = true;
                }
                dgDisp.Rows.Add(check, info.name, info.ex_name);
                if(!check)
                {
                    dgDisp.Rows[dgDisp.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightGray;
                }

            }

            // DataGridView1のすべての列の幅を自動調整
            dgDisp.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

        }


        private void FileRename_FormClosed(object sender, FormClosedEventArgs e)
        {
            // テキストボックスの値を設定に代入
            Properties.Settings.Default.Folder = txtFolder.Text;
            Properties.Settings.Default.SearchString = txtSearch.Text;
            Properties.Settings.Default.ReplaceString = txtReplace.Text;


            // 設定ファイルに強制保存
            Properties.Settings.Default.Save();
        }

        private void FileRename_Load(object sender, EventArgs e)
        {
            txtFolder.Text = Properties.Settings.Default.Folder;
            txtSearch.Text = Properties.Settings.Default.SearchString;
            txtReplace.Text = Properties.Settings.Default.ReplaceString;

        }
    }



    class Tool
    {
        internal static void ErrorMsg(string message)
        {
            MessageBox.Show(message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //throw new NotImplementedException();
        }


        internal static int getNum(string str)
        {
            try
            {
                Regex re = new Regex(@"[^0-9]");
                string ret = re.Replace(str, "");
                if(ret != string.Empty)
                {
                    return int.Parse(ret);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return -1;
        }


        internal static string[] Split(string str, int count)
        {
            try
            {
                if(str == null)
                {
                    return null;
                }


                var list = new List<string>();
                int length = (int)Math.Ceiling((double)str.Length / count);

                for (int i = 0; i < length; i++)
                {
                    int start = count * i;
                    if (str.Length <= start)
                    {
                        break;
                    }
                    if (str.Length < start + count)
                    {
                        list.Add(str.Substring(start));
                    }
                    else
                    {
                        list.Add(str.Substring(start, count));
                    }
                }

                return list.ToArray();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            return null;
        }


        internal static void Rename(string folder, string old_name, string new_name)
        {
            try
            {
                string filepath_old = Path.Combine(folder.Trim(), old_name.Trim());
                // ファイル有無
                if(File.Exists(filepath_old))
                {
                    string filepath_new = Path.Combine(folder.Trim(), new_name.Trim());
                    File.Move(filepath_old, filepath_new);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

    }



    class Info
    {
        public string name;
        public DateTime dt;
        public string ex_name;

        public Info(string name, DateTime dt, string ex_name)
        {
            this.name = name;
            this.dt = dt;
            this.ex_name = ex_name;
        }
    }

}
