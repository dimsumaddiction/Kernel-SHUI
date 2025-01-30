using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using sxlib;
using sxlib.Specialized;
using Newtonsoft;
using FastColoredTextBoxNS;
using SirHurtAPI;
using Newtonsoft.Json;

namespace Sexploit_Y
{
    public partial class krnlss : Form
    {
        public krnlss()
        {
            InitializeComponent();

            InitializeAsync();

            if (!SirHurtAPI.SirHurtAPI.BoostrapSirHurt())
            {
                MessageBox.Show("Failed to boostrap SirHurt API Please Check if SirHurt is Updated.");
                Environment.Exit(0);
            }
        }

        private async void InitializeAsync()
        {
            try
            {
                await editor.EnsureCoreWebView2Async(null);
                editor.CoreWebView2.Navigate(new Uri($"file:///{Directory.GetCurrentDirectory()}/Editor/index.html").ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing WebView2: {ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        Timer t1 = new Timer();

        private void krnlss_Load(object sender, EventArgs e)
        {
            Opacity = 0;      //first the opacity is 0

            t1.Interval = 5;  //we'll increase the opacity every 10ms
            t1.Tick += new EventHandler(fadeIn);  //this calls the function that changes opacity 
            t1.Start();
        }

        void fadeIn(object sender, EventArgs e)
        {
            if (Opacity >= 1)
                t1.Stop();   //this stops the timer if the form is completely displayed
            else
                Opacity += 0.05;
        }

        private void krnlss_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;    //cancel the event so the form won't be closed

            t1.Tick += new EventHandler(fadeOut);  //this calls the fade out function
            t1.Start();

            if (Opacity == 0)  //if the form is completly transparent
                e.Cancel = false;   //resume the event - the program can be closed

        }

        void fadeOut(object sender, EventArgs e)
        {
            if (Opacity <= 0)     //check if opacity is 0
            {
                t1.Stop();    //if it is, we stop the timer
                Close();   //and we try to close the form
            }
            else
                Opacity -= 0.05;
        }
        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Injectbtn_Click(object sender, EventArgs e)
        {
            SirHurtAPI.SirHurtAPI.LaunchExploit();
        }


        private async void SaveFile()
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog
                {
                    Filter = "Lua Files (*.lua)|*.lua|Text Files (*.txt)|*.txt",
                    DefaultExt = "lua",
                    Title = "Save Lua or Text File"
                };

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // Ensure the method is awaited
                    string textToSave = await editor.CoreWebView2.ExecuteScriptAsync("GetText();");

                    // WebView2's ExecuteScriptAsync returns a JSON string, so deserialize it
                    string rawText = JsonConvert.DeserializeObject<string>(textToSave);

                    File.WriteAllText(saveFileDialog1.FileName, rawText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void Openbtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Txt Files (*.txt)|*.txt|Lua Files (*.lua)|*.lua|All Files (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string script = File.ReadAllText(dialog.FileName);
                editor.CoreWebView2.ExecuteScriptAsync($"editor.setValue(`{script}`)");
            }
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            editor.ExecuteScriptAsync($"SetText(``);");
        }

        private async void Execute(object sender, EventArgs e)
        {
            string scriptToExecute = await editor.ExecuteScriptAsync("GetText();");
            string rawScript = JsonConvert.DeserializeObject<string>(scriptToExecute);
            SirHurtAPI.SirHurtAPI.Execute(rawScript, false);
        }
        private void Executebtn_Click(object sender, EventArgs e)
        {
            Execute(sender, e);
        }

        private void listbox1_SelectedIndexChanged(object sender, TreeViewEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void killRobloxToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void injectToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void creditsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            

        }

        private void creditsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void OptionsBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Coming Soon!");
        }

        private void joinDiscordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void gitHubToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void websiteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
