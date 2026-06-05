using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Text;

namespace AniColorChanger
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private Label lblFile;
        private TextBox txtFilePath;
        private Button btnBrowse;
        
        private Label lblColorA;
        private TextBox txtColorA;
        private Button btnColorPickerA;

        private Label lblColorB;
        private TextBox txtColorB;
        private Button btnColorPickerB;

        private Button btnConvert;
        private Label lblStatus;
        private Label lblDragTip;
        private Label lblVersion;

        // Base color of the yellow-green squid cursor (#e6fc3a)
        private const double OrigYellowH = 66.8;
        private const double OrigYellowS = 0.770;
        private const double OrigYellowV = 0.988;

        // Base color of the blue-purple Loading cursor shadow (#5f3aff / #603bff)
        private const double OrigPurpleH = 251.3;
        private const double OrigPurpleS = 1.0;
        private const double OrigPurpleV = 1.0;

        // Target HSV variables for Yellow-green
        private double targetYellowH = 214.2;
        private double targetYellowS = 0.749;
        private double targetYellowV = 1.0;

        // Target HSV variables for Blue-purple
        private double targetPurpleH = 214.2;
        private double targetPurpleS = 0.749;
        private double targetPurpleV = 1.0;

        private double hShiftYellow;
        private double sScaleYellow;
        private double vScaleYellow;

        private double hShiftPurple;
        private double sScalePurple;
        private double vScalePurple;

        private bool hasYellowGreen = false;
        private bool hasBluePurple = false;

        public MainForm()
        {
            InitializeComponent();
            
            // Dynamically load software icon from self to show Lily icon on title bar and taskbar
            try
            {
                this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                // Fallback to default
            }
        }

        private void InitializeComponent()
        {
            this.lblFile = new Label();
            this.txtFilePath = new TextBox();
            this.btnBrowse = new Button();
            
            this.lblColorA = new Label();
            this.txtColorA = new TextBox();
            this.btnColorPickerA = new Button();

            this.lblColorB = new Label();
            this.txtColorB = new TextBox();
            this.btnColorPickerB = new Button();

            this.btnConvert = new Button();
            this.lblStatus = new Label();
            this.lblDragTip = new Label();
            this.lblVersion = new Label();

            this.SuspendLayout();

            // Form Layout
            this.Text = "Splat3光标颜色修改器";
            this.Size = new Size(580, 340);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(Form_DragEnter);
            this.DragDrop += new DragEventHandler(Form_DragDrop);

            // Drag-drop prompt
            this.lblDragTip.Text = "💡 提示：可以直接把 .ani 或 .cur 文件拖拽到本窗口中";
            this.lblDragTip.Location = new Point(25, 15);
            this.lblDragTip.Size = new Size(400, 20);
            this.lblDragTip.ForeColor = Color.Gray;

            // Version prompt (placed at the right side of drag tip)
            this.lblVersion.Text = "v2.2";
            this.lblVersion.Location = new Point(445, 15);
            this.lblVersion.Size = new Size(90, 20);
            this.lblVersion.ForeColor = Color.Gray;
            this.lblVersion.TextAlign = ContentAlignment.TopRight;

            // File Label
            this.lblFile.Text = "光标文件 (.ani / .cur):";
            this.lblFile.Location = new Point(25, 45);
            this.lblFile.Size = new Size(150, 20);

            // File Path TextBox
            this.txtFilePath.Location = new Point(25, 70);
            this.txtFilePath.Size = new Size(410, 25);
            this.txtFilePath.ReadOnly = true;

            // Browse Button
            this.btnBrowse.Text = "浏览...";
            this.btnBrowse.Location = new Point(445, 68);
            this.btnBrowse.Size = new Size(90, 28);
            this.btnBrowse.Click += new EventHandler(BtnBrowse_Click);

            // Color A (Yellow-green) Label
            this.lblColorA.Text = "修改黄绿色部分 (A):";
            this.lblColorA.Location = new Point(25, 115);
            this.lblColorA.Size = new Size(180, 20);
            this.lblColorA.Visible = false;

            // Color A TextBox
            this.txtColorA.Text = "#4092ff";
            this.txtColorA.Location = new Point(25, 140);
            this.txtColorA.Size = new Size(150, 25);
            this.txtColorA.Visible = false;
            this.txtColorA.TextChanged += new EventHandler(TxtColorA_TextChanged);

            // Color A Picker Button
            this.btnColorPickerA.Text = "调色板...";
            this.btnColorPickerA.Location = new Point(185, 138);
            this.btnColorPickerA.Size = new Size(90, 28);
            this.btnColorPickerA.Visible = false;
            this.btnColorPickerA.Click += new EventHandler(BtnColorPickerA_Click);

            // Color B (Blue-purple) Label
            this.lblColorB.Text = "修改蓝紫色部分 (B):";
            this.lblColorB.Location = new Point(290, 115);
            this.lblColorB.Size = new Size(180, 20);
            this.lblColorB.Visible = false;

            // Color B TextBox
            this.txtColorB.Text = "#1f10a0";
            this.txtColorB.Location = new Point(290, 140);
            this.txtColorB.Size = new Size(150, 25);
            this.txtColorB.Visible = false;
            this.txtColorB.TextChanged += new EventHandler(TxtColorB_TextChanged);

            // Color B Picker Button
            this.btnColorPickerB.Text = "调色板...";
            this.btnColorPickerB.Location = new Point(450, 138);
            this.btnColorPickerB.Size = new Size(90, 28);
            this.btnColorPickerB.Visible = false;
            this.btnColorPickerB.Click += new EventHandler(BtnColorPickerB_Click);

            // Convert Button
            this.btnConvert.Text = "开始转换";
            this.btnConvert.Location = new Point(25, 195);
            this.btnConvert.Size = new Size(510, 40);
            this.btnConvert.Font = new Font("Microsoft YaHei", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnConvert.BackColor = Color.FromArgb(64, 146, 255);
            this.btnConvert.ForeColor = Color.White;
            this.btnConvert.FlatStyle = FlatStyle.Flat;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.Click += new EventHandler(BtnConvert_Click);

            // Status Label
            this.lblStatus.Text = "就绪。请选择或拖入 .ani / .cur 文件。";
            this.lblStatus.Location = new Point(25, 255);
            this.lblStatus.Size = new Size(510, 40);
            this.lblStatus.ForeColor = Color.DimGray;

            // Add Controls
            this.Controls.Add(this.lblDragTip);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblFile);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.lblColorA);
            this.Controls.Add(this.txtColorA);
            this.Controls.Add(this.btnColorPickerA);
            this.Controls.Add(this.lblColorB);
            this.Controls.Add(this.txtColorB);
            this.Controls.Add(this.btnColorPickerB);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.lblStatus);

            this.ResumeLayout(false);
        }

        private void Form_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void Form_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                string ext = Path.GetExtension(files[0]).ToLower();
                if (ext == ".ani" || ext == ".cur")
                {
                    txtFilePath.Text = files[0];
                    OnFileLoaded(files[0]);
                }
                else
                {
                    MessageBox.Show("请拖入 .ani 动态光标 或 .cur 静态光标文件！", "格式错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "光标文件 (*.ani, *.cur)|*.ani;*.cur";
                ofd.Title = "选择 Splat3 动态或静态光标文件";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;
                    OnFileLoaded(ofd.FileName);
                }
            }
        }

        private void OnFileLoaded(string path)
        {
            try
            {
                lblStatus.Text = "正在解析文件色彩特征，请稍候...";
                lblStatus.ForeColor = Color.Chocolate;
                Application.DoEvents();

                PreScanFile(path);

                lblStatus.Text = string.Format("解析成功！已识别颜色组：\n" +
                    "1. 黄绿色(主色)：{0}  " +
                    "2. 蓝紫色(副色)：{1}", 
                    hasYellowGreen ? "【存在】" : "【无】", 
                    hasBluePurple ? "【存在】" : "【无】");
                lblStatus.ForeColor = Color.DarkBlue;
            }
            catch (Exception ex)
            {
                MessageBox.Show("解析光标文件失败！错误信息：\n" + ex.Message, "解析错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "解析失败，就绪。";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void PreScanFile(string path)
        {
            hasYellowGreen = false;
            hasBluePurple = false;

            byte[] fileData = File.ReadAllBytes(path);
            if (fileData.Length < 4) return;

            string header = Encoding.ASCII.GetString(fileData, 0, 4);
            if (header == "RIFF")
            {
                // Process as ANI file - Scan ALL frames to guarantee we find colors in later frames (like Loading.ani)
                string form = Encoding.ASCII.GetString(fileData, 8, 4);
                if (form != "ACON") throw new Exception("无效的 ANI 文件");

                int offset = 12;
                uint riffSize = BitConverter.ToUInt32(fileData, 4);
                int endOffset = (int)riffSize + 8;

                while (offset < endOffset && offset < fileData.Length)
                {
                    if (offset + 8 > fileData.Length) break;
                    string chunkId = Encoding.ASCII.GetString(fileData, offset, 4);
                    uint chunkSize = BitConverter.ToUInt32(fileData, offset + 4);
                    offset += 8;

                    int paddedSize = (int)chunkSize + (int)(chunkSize % 2);

                    if (chunkId == "LIST")
                    {
                        string listType = Encoding.ASCII.GetString(fileData, offset, 4);
                        if (listType == "fram")
                        {
                            int listOffset = offset + 4;
                            int listEnd = offset + (int)chunkSize;

                            while (listOffset < listEnd && listOffset < fileData.Length)
                            {
                                if (listOffset + 8 > fileData.Length) break;
                                string subId = Encoding.ASCII.GetString(fileData, listOffset, 4);
                                uint subSize = BitConverter.ToUInt32(fileData, listOffset + 4);
                                listOffset += 8;

                                int subPaddedSize = (int)subSize + (int)(subSize % 2);

                                if (subId == "icon")
                                {
                                    byte[] iconData = new byte[subSize];
                                    Array.Copy(fileData, listOffset, iconData, 0, subSize);
                                    ScanCurBuffer(iconData);
                                }
                                listOffset += subPaddedSize;
                            }
                        }
                    }
                    offset += paddedSize;
                }
            }
            else
            {
                // Process as standard CUR file
                ScanCurBuffer(fileData);
            }

            UpdateUIByScanResults();
        }

        private void ScanCurBuffer(byte[] curData)
        {
            if (curData.Length < 6) return;
            ushort count = BitConverter.ToUInt16(curData, 4);

            for (int i = 0; i < count; i++)
            {
                int entryOffset = 6 + i * 16;
                if (entryOffset + 16 > curData.Length) break;

                uint bytesInRes = BitConverter.ToUInt32(curData, entryOffset + 8);
                uint imageOffset = BitConverter.ToUInt32(curData, entryOffset + 12);

                if (imageOffset + bytesInRes > curData.Length) continue;

                byte[] imgData = new byte[bytesInRes];
                Array.Copy(curData, (int)imageOffset, imgData, 0, (int)bytesInRes);

                ScanImageBuffer(imgData);
            }
        }

        private void ScanImageBuffer(byte[] imgData)
        {
            if (IsPng(imgData))
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(imgData))
                    {
                        using (Bitmap bmp = new Bitmap(ms))
                        {
                            for (int y = 0; y < bmp.Height; y++)
                            {
                                for (int x = 0; x < bmp.Width; x++)
                                {
                                    Color c = bmp.GetPixel(x, y);
                                    if (c.A > 15)
                                    {
                                        if (IsYellowGreen(c.R, c.G, c.B)) hasYellowGreen = true;
                                        if (IsBluePurpleToReplace(c.R, c.G, c.B)) hasBluePurple = true;
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }
            }
            else
            {
                // BMP
                if (imgData.Length < 40) return;
                uint biSize = BitConverter.ToUInt32(imgData, 0);
                int biWidth = BitConverter.ToInt32(imgData, 4);
                int biHeight = BitConverter.ToInt32(imgData, 8);
                ushort biBitCount = BitConverter.ToUInt16(imgData, 14);

                if (biBitCount == 32)
                {
                    int pixelsOffset = (int)biSize;
                    int numPixels = biWidth * (biHeight / 2);

                    for (int p = 0; p < numPixels; p++)
                    {
                        int idx = pixelsOffset + p * 4;
                        if (idx + 4 <= imgData.Length)
                        {
                            byte b = imgData[idx];
                            byte g = imgData[idx + 1];
                            byte r = imgData[idx + 2];
                            byte a = imgData[idx + 3];

                            if (a > 15)
                            {
                                if (IsYellowGreen(r, g, b)) hasYellowGreen = true;
                                if (IsBluePurpleToReplace(r, g, b)) hasBluePurple = true;
                            }
                        }
                    }
                }
            }
        }

        // Precise color range detection functions
        private bool IsYellowGreen(byte r, byte g, byte b)
        {
            double h, s, v;
            ColorToHsv(r, g, b, out h, out s, out v);
            return h >= 50 && h <= 90 && s > 0.1 && v > 0.05;
        }

        private bool IsBluePurpleToReplace(byte r, byte g, byte b)
        {
            // Precise target: #5f3aff / #603bff (Hue ~251°, Saturation ~100%, Brightness/Value >= 50%)
            // We want to EXCLUDE #1e1e54 (Hue 240°, Saturation 47%, Brightness/Value 22%)
            double h, s, v;
            ColorToHsv(r, g, b, out h, out s, out v);
            
            // Filter out #1e1e54 by checking saturation and brightness
            // #5f3aff is extremely saturated (S > 0.7) and bright (V > 0.4)
            return h >= 240 && h <= 265 && s > 0.7 && v > 0.4;
        }

        private void UpdateUIByScanResults()
        {
            this.SuspendLayout();

            // Default hide everything
            lblColorA.Visible = false;
            txtColorA.Visible = false;
            btnColorPickerA.Visible = false;
            lblColorB.Visible = false;
            txtColorB.Visible = false;
            btnColorPickerB.Visible = false;

            if (hasYellowGreen && hasBluePurple)
            {
                // Display both color inputs (A and B side-by-side)
                lblColorA.Text = "修改黄绿色部分 (A):";
                lblColorA.Location = new Point(25, 115);
                txtColorA.Location = new Point(25, 140);
                btnColorPickerA.Location = new Point(185, 138);

                lblColorA.Visible = true;
                txtColorA.Visible = true;
                btnColorPickerA.Visible = true;

                lblColorB.Text = "修改蓝紫色部分 (B):";
                lblColorB.Location = new Point(290, 115);
                txtColorB.Location = new Point(290, 140);
                btnColorPickerB.Location = new Point(450, 138);

                lblColorB.Visible = true;
                txtColorB.Visible = true;
                btnColorPickerB.Visible = true;

                this.btnConvert.Location = new Point(25, 195);
                this.lblStatus.Location = new Point(25, 255);
                this.Size = new Size(580, 340);
            }
            else if (hasBluePurple)
            {
                // Only blue-purple exists
                lblColorA.Text = "修改蓝紫色部分 (B):";
                lblColorA.Location = new Point(25, 115);
                txtColorA.Location = new Point(25, 140);
                btnColorPickerA.Location = new Point(185, 138);

                lblColorA.Visible = true;
                txtColorA.Visible = true;
                btnColorPickerA.Visible = true;

                this.btnConvert.Location = new Point(25, 195);
                this.lblStatus.Location = new Point(25, 255);
                this.Size = new Size(580, 340);
            }
            else
            {
                // Only yellow-green exists (or default fallback)
                lblColorA.Text = "修改黄绿色部分 (A):";
                lblColorA.Location = new Point(25, 115);
                txtColorA.Location = new Point(25, 140);
                btnColorPickerA.Location = new Point(185, 138);

                lblColorA.Visible = true;
                txtColorA.Visible = true;
                btnColorPickerA.Visible = true;

                this.btnConvert.Location = new Point(25, 195);
                this.lblStatus.Location = new Point(25, 255);
                this.Size = new Size(580, 340);
            }

            this.ResumeLayout(false);
        }

        private void BtnColorPickerA_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                byte r, g, b;
                if (ParseHexColor(txtColorA.Text, out r, out g, out b))
                {
                    cd.Color = Color.FromArgb(r, g, b);
                }
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    txtColorA.Text = "#" + cd.Color.R.ToString("X2") + cd.Color.G.ToString("X2") + cd.Color.B.ToString("X2");
                }
            }
        }

        private void BtnColorPickerB_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                byte r, g, b;
                if (ParseHexColor(txtColorB.Text, out r, out g, out b))
                {
                    cd.Color = Color.FromArgb(r, g, b);
                }
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    txtColorB.Text = "#" + cd.Color.R.ToString("X2") + cd.Color.G.ToString("X2") + cd.Color.B.ToString("X2");
                }
            }
        }

        private void TxtColorA_TextChanged(object sender, EventArgs e)
        {
            byte r, g, b;
            if (ParseHexColor(txtColorA.Text, out r, out g, out b))
            {
                btnConvert.BackColor = Color.FromArgb(r, g, b);
                double brightness = (r * 299 + g * 587 + b * 114) / 1000.0;
                btnConvert.ForeColor = brightness > 130 ? Color.Black : Color.White;
            }
        }

        private void TxtColorB_TextChanged(object sender, EventArgs e)
        {
            // Keeping Color A as primary style indicator
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            string filepath = txtFilePath.Text;
            if (string.IsNullOrEmpty(filepath) || !File.Exists(filepath))
            {
                MessageBox.Show("请先选择有效的 .ani 或 .cur 光标文件！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte trA = 0, tgA = 0, tbA = 0;
            byte trB = 0, tgB = 0, tbB = 0;

            if (lblColorA.Visible)
            {
                if (!ParseHexColor(txtColorA.Text, out trA, out tgA, out tbA))
                {
                    MessageBox.Show("请输入正确的16进制颜色值A（如：#4092ff）！", "颜色错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (lblColorB.Visible)
            {
                if (!ParseHexColor(txtColorB.Text, out trB, out tgB, out tbB))
                {
                    MessageBox.Show("请输入正确的16进制颜色值B（如：#1f10a0）！", "颜色错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            try
            {
                lblStatus.Text = "正在进行高保真色彩重构，请稍候...";
                lblStatus.ForeColor = Color.Chocolate;
                this.Enabled = false;
                Application.DoEvents();

                // Compute Color Shifts based on active scan results
                if (hasYellowGreen && hasBluePurple)
                {
                    ColorToHsv(trA, tgA, tbA, out targetYellowH, out targetYellowS, out targetYellowV);
                    hShiftYellow = targetYellowH - OrigYellowH;
                    sScaleYellow = targetYellowS / OrigYellowS;
                    vScaleYellow = targetYellowV / OrigYellowV;

                    ColorToHsv(trB, tgB, tbB, out targetPurpleH, out targetPurpleS, out targetPurpleV);
                    hShiftPurple = targetPurpleH - OrigPurpleH;
                    sScalePurple = targetPurpleS / OrigPurpleS;
                    vScalePurple = targetPurpleV / OrigPurpleV;
                }
                else if (hasBluePurple) // Only blue-purple exists (mapped to Input A box!)
                {
                    ColorToHsv(trA, tgA, tbA, out targetPurpleH, out targetPurpleS, out targetPurpleV);
                    hShiftPurple = targetPurpleH - OrigPurpleH;
                    sScalePurple = targetPurpleS / OrigPurpleS;
                    vScalePurple = targetPurpleV / OrigPurpleV;
                }
                else // Only yellow-green exists (mapped to Input A box!)
                {
                    ColorToHsv(trA, tgA, tbA, out targetYellowH, out targetYellowS, out targetYellowV);
                    hShiftYellow = targetYellowH - OrigYellowH;
                    sScaleYellow = targetYellowS / OrigYellowS;
                    vScaleYellow = targetYellowV / OrigYellowV;
                }

                byte[] rawData = File.ReadAllBytes(filepath);
                byte[] modifiedData;

                string header = Encoding.ASCII.GetString(rawData, 0, 4);
                if (header == "RIFF")
                {
                    modifiedData = ProcessAniFile(rawData);
                }
                else
                {
                    modifiedData = ProcessCurFile(rawData);
                }

                // Determine final output naming pattern
                string dir = Path.GetDirectoryName(filepath);
                string nameWithoutExt = Path.GetFileNameWithoutExtension(filepath);
                string finalName;

                if (hasYellowGreen && hasBluePurple)
                {
                    finalName = string.Format("{0}_{1}_{2}.ani", nameWithoutExt, txtColorA.Text.Trim(), txtColorB.Text.Trim());
                }
                else if (hasBluePurple)
                {
                    finalName = string.Format("{0}_{1}.cur", nameWithoutExt, txtColorA.Text.Trim());
                }
                else
                {
                    string ext = Path.GetExtension(filepath);
                    finalName = string.Format("{0}_{1}{2}", nameWithoutExt, txtColorA.Text.Trim(), ext);
                }

                string outputPath = Path.Combine(dir, finalName);
                File.WriteAllBytes(outputPath, modifiedData);

                lblStatus.Text = string.Format("色彩修改成功！已生成新文件：\n{0}", finalName);
                lblStatus.ForeColor = Color.Green;

                MessageBox.Show("转换成功！已在同目录下生成修改后的文件。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "出错: " + ex.Message;
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show("转换失败！错误信息：\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Enabled = true;
            }
        }

        private bool ParseHexColor(string hex, out byte r, out byte g, out byte b)
        {
            r = 0; g = 0; b = 0;
            if (string.IsNullOrEmpty(hex)) return false;
            hex = hex.Trim().Replace("#", "");
            if (hex.Length != 6) return false;
            try
            {
                r = Convert.ToByte(hex.Substring(0, 2), 16);
                g = Convert.ToByte(hex.Substring(2, 2), 16);
                b = Convert.ToByte(hex.Substring(4, 2), 16);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void ColorToHsv(double r, double g, double b, out double h, out double s, out double v)
        {
            r /= 255.0; g /= 255.0; b /= 255.0;
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double d = max - min;

            v = max;
            s = max == 0 ? 0 : d / max;

            if (max == min)
            {
                h = 0;
            }
            else
            {
                if (max == r)
                {
                    h = (g - b) / d + (g < b ? 6 : 0);
                }
                else if (max == g)
                {
                    h = (b - r) / d + 2;
                }
                else
                {
                    h = (r - g) / d + 4;
                }
                h /= 6.0;
            }
            h *= 360.0;
        }

        private void HsvToRgb(double h, double s, double v, out byte r, out byte g, out byte b)
        {
            h = ((h % 360) + 360) % 360;
            double r1 = 0, g1 = 0, b1 = 0;
            int i = (int)Math.Floor(h / 60.0);
            double f = h / 60.0 - i;
            double p = v * (1.0 - s);
            double q = v * (1.0 - f * s);
            double t = v * (1.0 - (1.0 - f) * s);

            switch (i % 6)
            {
                case 0: r1 = v; g1 = t; b1 = p; break;
                case 1: r1 = q; g1 = v; b1 = p; break;
                case 2: r1 = p; g1 = v; b1 = t; break;
                case 3: r1 = p; g1 = q; b1 = v; break;
                case 4: r1 = t; g1 = p; b1 = v; break;
                case 5: r1 = v; g1 = p; b1 = q; break;
            }

            r = (byte)Math.Round(r1 * 255.0);
            g = (byte)Math.Round(g1 * 255.0);
            b = (byte)Math.Round(b1 * 255.0);
        }

        private void MapColor(byte r, byte g, byte b, out byte nr, out byte ng, out byte nb)
        {
            // 1. Check Yellow-Green Part
            if (hasYellowGreen && IsYellowGreen(r, g, b))
            {
                double h, s, v;
                ColorToHsv(r, g, b, out h, out s, out v);
                double newH = h + hShiftYellow;
                double newS = Math.Min(1.0, s * sScaleYellow);
                double newV = Math.Min(1.0, v * vScaleYellow);
                HsvToRgb(newH, newS, newV, out nr, out ng, out nb);
            }
            // 2. Check Blue-Purple Part (Precise match to exclude #1e1e54)
            else if (hasBluePurple && IsBluePurpleToReplace(r, g, b))
            {
                double h, s, v;
                ColorToHsv(r, g, b, out h, out s, out v);
                double newH = h + hShiftPurple;
                double newS = Math.Min(1.0, s * sScalePurple);
                double newV = Math.Min(1.0, v * vScalePurple);
                HsvToRgb(newH, newS, newV, out nr, out ng, out nb);
            }
            else
            {
                nr = r;
                ng = g;
                nb = b;
            }
        }

        private bool IsPng(byte[] data)
        {
            if (data.Length < 8) return false;
            return data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47 &&
                   data[4] == 0x0D && data[5] == 0x0A && data[6] == 0x1A && data[7] == 0x0A;
        }

        private byte[] ProcessImageData(byte[] imgData)
        {
            if (IsPng(imgData))
            {
                try
                {
                    using (MemoryStream inMs = new MemoryStream(imgData))
                    {
                        using (Bitmap srcBmp = new Bitmap(inMs))
                        {
                            using (Bitmap bmp = new Bitmap(srcBmp.Width, srcBmp.Height, PixelFormat.Format32bppArgb))
                            {
                                using (Graphics g = Graphics.FromImage(bmp))
                                {
                                    g.DrawImage(srcBmp, 0, 0);
                                }

                                for (int y = 0; y < bmp.Height; y++)
                                {
                                    for (int x = 0; x < bmp.Width; x++)
                                    {
                                        Color c = bmp.GetPixel(x, y);
                                        if (c.A > 0)
                                        {
                                            byte nr, ng, nb;
                                            MapColor(c.R, c.G, c.B, out nr, out ng, out nb);
                                            bmp.SetPixel(x, y, Color.FromArgb(c.A, nr, ng, nb));
                                        }
                                    }
                                }
                                using (MemoryStream outMs = new MemoryStream())
                                {
                                    bmp.Save(outMs, ImageFormat.Png);
                                    return outMs.ToArray();
                                }
                            }
                        }
                    }
                }
                catch
                {
                    return imgData;
                }
            }
            else
            {
                // BMP
                if (imgData.Length < 40) return imgData;
                uint biSize = BitConverter.ToUInt32(imgData, 0);
                int biWidth = BitConverter.ToInt32(imgData, 4);
                int biHeight = BitConverter.ToInt32(imgData, 8);
                ushort biBitCount = BitConverter.ToUInt16(imgData, 14);

                if (biBitCount == 32)
                {
                    byte[] modified = new byte[imgData.Length];
                    Array.Copy(imgData, modified, imgData.Length);

                    int pixelsOffset = (int)biSize;
                    int numPixels = biWidth * (biHeight / 2);

                    for (int p = 0; p < numPixels; p++)
                    {
                        int idx = pixelsOffset + p * 4;
                        if (idx + 4 <= modified.Length)
                        {
                            byte b = modified[idx];
                            byte g = modified[idx + 1];
                            byte r = modified[idx + 2];
                            byte a = modified[idx + 3];

                            if (a > 0)
                            {
                                byte nr, ng, nb;
                                MapColor(r, g, b, out nr, out ng, out nb);
                                modified[idx] = nb;
                                modified[idx + 1] = ng;
                                modified[idx + 2] = nr;
                            }
                        }
                    }
                    return modified;
                }
                return imgData;
            }
        }

        private byte[] ProcessCurFile(byte[] iconData)
        {
            if (iconData.Length < 6) return iconData;

            ushort reserved = BitConverter.ToUInt16(iconData, 0);
            ushort type = BitConverter.ToUInt16(iconData, 2);
            ushort count = BitConverter.ToUInt16(iconData, 4);

            List<CurEntry> entries = new List<CurEntry>();

            for (int i = 0; i < count; i++)
            {
                int entryOffset = 6 + i * 16;
                if (entryOffset + 16 > iconData.Length) break;

                CurEntry entry = new CurEntry();
                entry.Width = iconData[entryOffset];
                entry.Height = iconData[entryOffset + 1];
                entry.ColorCount = iconData[entryOffset + 2];
                entry.Res = iconData[entryOffset + 3];
                entry.Planes = BitConverter.ToUInt16(iconData, entryOffset + 4);
                entry.BitCount = BitConverter.ToUInt16(iconData, entryOffset + 6);
                entry.BytesInRes = BitConverter.ToUInt32(iconData, entryOffset + 8);
                entry.ImageOffset = BitConverter.ToUInt32(iconData, entryOffset + 12);

                byte[] imgData = new byte[entry.BytesInRes];
                Array.Copy(iconData, (int)entry.ImageOffset, imgData, 0, (int)entry.BytesInRes);

                byte[] modifiedImgData = ProcessImageData(imgData);
                entry.BytesInRes = (uint)modifiedImgData.Length;
                entry.Buffer = modifiedImgData;

                entries.Add(entry);
            }

            using (MemoryStream ms = new MemoryStream())
            {
                using (BinaryWriter bw = new BinaryWriter(ms))
                {
                    bw.Write(reserved);
                    bw.Write(type);
                    bw.Write((ushort)entries.Count);

                    uint currentOffset = (uint)(6 + entries.Count * 16);
                    for (int i = 0; i < entries.Count; i++)
                    {
                        var entry = entries[i];
                        bw.Write(entry.Width);
                        bw.Write(entry.Height);
                        bw.Write(entry.ColorCount);
                        bw.Write(entry.Res);
                        bw.Write(entry.Planes);
                        bw.Write(entry.BitCount);
                        bw.Write(entry.BytesInRes);
                        bw.Write(currentOffset);

                        currentOffset += entry.BytesInRes;
                    }

                    for (int i = 0; i < entries.Count; i++)
                    {
                        bw.Write(entries[i].Buffer);
                    }
                }
                return ms.ToArray();
            }
        }

        private byte[] ProcessAniFile(byte[] aniData)
        {
            if (aniData.Length < 12) throw new Exception("文件格式不正确（太短）");

            string riff = Encoding.ASCII.GetString(aniData, 0, 4);
            uint size = BitConverter.ToUInt32(aniData, 4);
            string form = Encoding.ASCII.GetString(aniData, 8, 4);

            if (riff != "RIFF" || form != "ACON")
            {
                throw new Exception("不是有效的 ANI 动态光标文件");
            }

            List<byte[]> outputChunks = new List<byte[]>();
            int offset = 12;
            int endOffset = (int)size + 8;

            while (offset < endOffset && offset < aniData.Length)
            {
                if (offset + 8 > aniData.Length) break;

                string chunkId = Encoding.ASCII.GetString(aniData, offset, 4);
                uint chunkSize = BitConverter.ToUInt32(aniData, offset + 4);
                offset += 8;

                int paddedSize = (int)chunkSize + (int)(chunkSize % 2);

                if (chunkId == "LIST")
                {
                    string listType = Encoding.ASCII.GetString(aniData, offset, 4);
                    if (listType == "fram")
                    {
                        int listOffset = offset + 4;
                        int listEnd = offset + (int)chunkSize;

                        List<SubChunk> subChunks = new List<SubChunk>();

                        while (listOffset < listEnd && listOffset < aniData.Length)
                        {
                            if (listOffset + 8 > aniData.Length) break;

                            string subId = Encoding.ASCII.GetString(aniData, listOffset, 4);
                            uint subSize = BitConverter.ToUInt32(aniData, listOffset + 4);
                            listOffset += 8;

                            int subPaddedSize = (int)subSize + (int)(subSize % 2);
                            byte[] subData = new byte[subSize];
                            Array.Copy(aniData, listOffset, subData, 0, subSize);

                            if (subId == "icon")
                            {
                                byte[] modifiedIcon = ProcessCurFile(subData);
                                subChunks.Add(new SubChunk { Id = "icon", Buffer = modifiedIcon });
                            }
                            else
                            {
                                subChunks.Add(new SubChunk { Id = subId, Buffer = subData });
                            }

                            listOffset += subPaddedSize;
                        }

                        int totalSubSize = 4;
                        foreach (var sub in subChunks)
                        {
                            totalSubSize += 8 + sub.Buffer.Length + (sub.Buffer.Length % 2);
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (BinaryWriter bw = new BinaryWriter(ms))
                            {
                                bw.Write(Encoding.ASCII.GetBytes("LIST"));
                                bw.Write((uint)totalSubSize);
                                bw.Write(Encoding.ASCII.GetBytes("fram"));

                                foreach (var sub in subChunks)
                                {
                                    bw.Write(Encoding.ASCII.GetBytes(sub.Id));
                                    bw.Write((uint)sub.Buffer.Length);
                                    bw.Write(sub.Buffer);
                                    if (sub.Buffer.Length % 2 != 0)
                                    {
                                        bw.Write((byte)0);
                                    }
                                }
                            }
                            outputChunks.Add(ms.ToArray());
                        }
                    }
                    else
                    {
                        byte[] chunkData = new byte[paddedSize];
                        Array.Copy(aniData, offset, chunkData, 0, paddedSize);

                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (BinaryWriter bw = new BinaryWriter(ms))
                            {
                                bw.Write(Encoding.ASCII.GetBytes(chunkId));
                                bw.Write(chunkSize);
                                bw.Write(chunkData);
                            }
                            outputChunks.Add(ms.ToArray());
                        }
                    }
                    offset += paddedSize;
                }
                else
                {
                    byte[] chunkData = new byte[paddedSize];
                    Array.Copy(aniData, offset, chunkData, 0, paddedSize);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (BinaryWriter bw = new BinaryWriter(ms))
                        {
                            bw.Write(Encoding.ASCII.GetBytes(chunkId));
                            bw.Write(chunkSize);
                            bw.Write(chunkData);
                        }
                        outputChunks.Add(ms.ToArray());
                    }
                    offset += paddedSize;
                }
            }

            uint totalRiffSize = 4;
            foreach (var chunk in outputChunks)
            {
                totalRiffSize += (uint)chunk.Length;
            }

            using (MemoryStream ms = new MemoryStream())
            {
                using (BinaryWriter bw = new BinaryWriter(ms))
                {
                    bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                    bw.Write(totalRiffSize);
                    bw.Write(Encoding.ASCII.GetBytes("ACON"));

                    foreach (var chunk in outputChunks)
                    {
                        bw.Write(chunk);
                    }
                }
                return ms.ToArray();
            }
        }
    }

    class CurEntry
    {
        public byte Width;
        public byte Height;
        public byte ColorCount;
        public byte Res;
        public ushort Planes;
        public ushort BitCount;
        public uint BytesInRes;
        public uint ImageOffset;
        public byte[] Buffer;
    }

    class SubChunk
    {
        public string Id;
        public byte[] Buffer;
    }
}
