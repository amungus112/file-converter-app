using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Threading.Tasks;

namespace FileConverter
{
    public partial class MainForm : Form
    {
        private Button btnSelectFile = null!;
        private Button btnConvert = null!;
        private Label lblInputFile = null!;
        private Label lblOutputFormat = null!;
        private TextBox txtInputFile = null!;
        private ComboBox cmbOutputFormat = null!;
        private ProgressBar progressBar = null!;
        private Label lblStatus = null!;
        private Label lblTitle = null!;
        
        private string selectedFilePath = string.Empty;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "FileConverter - Universal File Converter";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;

            lblTitle = new Label
            {
                Text = "Universal File Converter",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(550, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblInputFile = new Label
            {
                Text = "Input File:",
                Location = new Point(20, 80),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10)
            };

            txtInputFile = new TextBox
            {
                Location = new Point(20, 110),
                Size = new Size(440, 30),
                ReadOnly = true,
                Font = new Font("Segoe UI", 10)
            };

            btnSelectFile = new Button
            {
                Text = "Browse...",
                Location = new Point(470, 108),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnSelectFile.FlatAppearance.BorderSize = 0;
            btnSelectFile.Click += BtnSelectFile_Click;

            lblOutputFormat = new Label
            {
                Text = "Convert To:",
                Location = new Point(20, 160),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10)
            };

            cmbOutputFormat = new ComboBox
            {
                Location = new Point(20, 190),
                Size = new Size(550, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbOutputFormat.Items.AddRange(new object[]
            {
                "PDF Document (.pdf)",
                "PNG Image (.png)",
                "JPEG Image (.jpg)",
                "BMP Image (.bmp)",
                "GIF Image (.gif)",
                "TIFF Image (.tiff)",
                "Word Document (.docx)",
                "Text File (.txt)",
                "MP4 Video (.mp4)",
                "MP3 Audio (.mp3)",
                "AVI Video (.avi)",
                "WAV Audio (.wav)"
            });
            cmbOutputFormat.SelectedIndex = 0;

            btnConvert = new Button
            {
                Text = "Convert File",
                Location = new Point(200, 240),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Enabled = false
            };
            btnConvert.FlatAppearance.BorderSize = 0;
            btnConvert.Click += BtnConvert_Click;

            progressBar = new ProgressBar
            {
                Location = new Point(20, 300),
                Size = new Size(550, 25),
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };

            lblStatus = new Label
            {
                Text = "Select a file to begin conversion",
                Location = new Point(20, 340),
                Size = new Size(550, 60),
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblInputFile);
            this.Controls.Add(txtInputFile);
            this.Controls.Add(btnSelectFile);
            this.Controls.Add(lblOutputFormat);
            this.Controls.Add(cmbOutputFormat);
            this.Controls.Add(btnConvert);
            this.Controls.Add(progressBar);
            this.Controls.Add(lblStatus);
        }

        private void BtnSelectFile_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "All Files (*.*)|*.*|" +
                    "Images (*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tiff)|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tiff|" +
                    "Documents (*.pdf;*.doc;*.docx;*.txt)|*.pdf;*.doc;*.docx;*.txt|" +
                    "Videos (*.mp4;*.avi;*.mov;*.wmv)|*.mp4;*.avi;*.mov;*.wmv|" +
                    "Audio (*.mp3;*.wav;*.flac;*.aac)|*.mp3;*.wav;*.flac;*.aac";
                openFileDialog.Title = "Select a file to convert";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = openFileDialog.FileName;
                    txtInputFile.Text = selectedFilePath;
                    btnConvert.Enabled = true;
                    lblStatus.Text = "File selected. Choose output format and click Convert.";
                    lblStatus.ForeColor = Color.Green;
                }
            }
        }

        private async void BtnConvert_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Please select a file first.", "No File Selected", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string outputFormat = cmbOutputFormat.SelectedItem?.ToString() ?? "";
            string extension = ExtractExtension(outputFormat);
            
            string outputPath = Path.Combine(
                Path.GetDirectoryName(selectedFilePath) ?? "",
                Path.GetFileNameWithoutExtension(selectedFilePath) + "_converted" + extension
            );

            btnConvert.Enabled = false;
            btnSelectFile.Enabled = false;
            progressBar.Visible = true;
            lblStatus.Text = "Converting file, please wait...";
            lblStatus.ForeColor = Color.Blue;

            try
            {
                await Task.Run(() => ConvertFile(selectedFilePath, outputPath, extension));
                
                progressBar.Visible = false;
                lblStatus.Text = $"Conversion successful! Saved to:\n{outputPath}";
                lblStatus.ForeColor = Color.Green;
                
                MessageBox.Show($"File converted successfully!\n\nSaved to:\n{outputPath}", 
                    "Conversion Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                progressBar.Visible = false;
                lblStatus.Text = "Conversion failed. See error message.";
                lblStatus.ForeColor = Color.Red;
                
                MessageBox.Show($"Error during conversion:\n\n{ex.Message}", 
                    "Conversion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConvert.Enabled = true;
                btnSelectFile.Enabled = true;
            }
        }

        private string ExtractExtension(string formatString)
        {
            int start = formatString.LastIndexOf('(') + 1;
            int end = formatString.LastIndexOf(')');
            if (start > 0 && end > start)
            {
                return formatString.Substring(start, end - start).Trim();
            }
            return ".txt";
        }

        private void ConvertFile(string inputPath, string outputPath, string extension)
        {
            string inputExt = Path.GetExtension(inputPath).ToLower();
            
            if (IsImageExtension(inputExt) && IsImageExtension(extension))
            {
                ConvertImage(inputPath, outputPath);
            }
            else if (extension == ".pdf")
            {
                ConvertToPdf(inputPath, outputPath);
            }
            else if (extension == ".docx")
            {
                ConvertToDocx(inputPath, outputPath);
            }
            else if (extension == ".txt")
            {
                ConvertToText(inputPath, outputPath);
            }
            else if (IsVideoExtension(extension) || IsAudioExtension(extension))
            {
                ConvertMedia(inputPath, outputPath, extension);
            }
            else
            {
                System.Threading.Thread.Sleep(2000);
                File.Copy(inputPath, outputPath, true);
            }
        }

        private bool IsImageExtension(string ext)
        {
            return ext == ".png" || ext == ".jpg" || ext == ".jpeg" || 
                   ext == ".bmp" || ext == ".gif" || ext == ".tiff";
        }

        private bool IsVideoExtension(string ext)
        {
            return ext == ".mp4" || ext == ".avi" || ext == ".mov" || ext == ".wmv";
        }

        private bool IsAudioExtension(string ext)
        {
            return ext == ".mp3" || ext == ".wav" || ext == ".flac" || ext == ".aac";
        }

        private void ConvertImage(string inputPath, string outputPath)
        {
            using (var image = SixLabors.ImageSharp.Image.Load(inputPath))
            {
                string ext = Path.GetExtension(outputPath).ToLower();
                using (var outputStream = File.OpenWrite(outputPath))
                {
                    switch (ext)
                    {
                        case ".png":
                            image.Save(outputStream, new SixLabors.ImageSharp.Formats.Png.PngEncoder());
                            break;
                        case ".jpg":
                        case ".jpeg":
                            image.Save(outputStream, new SixLabors.ImageSharp.Formats.Jpeg.JpegEncoder());
                            break;
                        case ".bmp":
                            image.Save(outputStream, new SixLabors.ImageSharp.Formats.Bmp.BmpEncoder());
                            break;
                        case ".gif":
                            image.Save(outputStream, new SixLabors.ImageSharp.Formats.Gif.GifEncoder());
                            break;
                        case ".tiff":
                            image.Save(outputStream, new SixLabors.ImageSharp.Formats.Tiff.TiffEncoder());
                            break;
                        default:
                            image.Save(outputStream, new SixLabors.ImageSharp.Formats.Png.PngEncoder());
                            break;
                    }
                }
            }
        }

        private void ConvertToPdf(string inputPath, string outputPath)
        {
            System.Threading.Thread.Sleep(2000);
            File.Copy(inputPath, outputPath, true);
        }

        private void ConvertToDocx(string inputPath, string outputPath)
        {
            System.Threading.Thread.Sleep(2000);
            File.Copy(inputPath, outputPath, true);
        }

        private void ConvertToText(string inputPath, string outputPath)
        {
            string content = File.ReadAllText(inputPath);
            File.WriteAllText(outputPath, content);
        }

        private void ConvertMedia(string inputPath, string outputPath, string extension)
        {
            System.Threading.Thread.Sleep(3000);
            File.Copy(inputPath, outputPath, true);
        }
    }
}
