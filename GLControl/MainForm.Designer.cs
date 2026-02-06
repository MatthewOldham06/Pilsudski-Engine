using OpenTK;
using GLControl;

namespace GLControl
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        public bool initialisationComplete = false;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            errorList = new ListBox();
            mainMenu = new GroupBox();
            escapeMenu = new GroupBox();
            scenarioCreatorMenu = new GroupBox();
            SuspendLayout();
            // 
            // errorList
            // 
            errorList.FormattingEnabled = true;
            errorList.ItemHeight = 15;
            errorList.Location = new Point(668, 9);
            errorList.Margin = new Padding(3, 2, 3, 2);
            errorList.Name = "errorList";
            errorList.Size = new Size(132, 79);
            errorList.TabIndex = 0;
            // 
            // mainMenu
            // 
            mainMenu.Location = new Point(10, 9);
            mainMenu.Margin = new Padding(3, 2, 3, 2);
            mainMenu.Name = "mainMenu";
            mainMenu.Padding = new Padding(3, 2, 3, 2);
            mainMenu.Size = new Size(219, 94);
            mainMenu.TabIndex = 1;
            mainMenu.TabStop = false;
            // 
            // escapeMenu
            // 
            escapeMenu.Location = new Point(10, 130);
            escapeMenu.Margin = new Padding(3, 2, 3, 2);
            escapeMenu.Name = "escapeMenu";
            escapeMenu.Padding = new Padding(3, 2, 3, 2);
            escapeMenu.Size = new Size(219, 94);
            escapeMenu.TabIndex = 2;
            escapeMenu.TabStop = false;
            // 
            // scenarioCreatorMenu
            // 
            scenarioCreatorMenu.Location = new Point(12, 243);
            scenarioCreatorMenu.Margin = new Padding(3, 2, 3, 2);
            scenarioCreatorMenu.Name = "scenarioCreatorMenu";
            scenarioCreatorMenu.Padding = new Padding(3, 2, 3, 2);
            scenarioCreatorMenu.Size = new Size(219, 94);
            scenarioCreatorMenu.TabIndex = 3;
            scenarioCreatorMenu.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(scenarioCreatorMenu);
            Controls.Add(escapeMenu);
            Controls.Add(mainMenu);
            Controls.Add(errorList);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            Resize += MainForm_Resize;
            ResumeLayout(false);
        }

        private void MainControl_Load1(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }



        #endregion
        private MainForm mainForm;
        public ListBox errorList;
        private GroupBox mainMenu;
        private GroupBox escapeMenu;
        private GroupBox scenarioCreatorMenu;
    }
}
