namespace WinForms1
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            statusStrip1 = new StatusStrip();
            menuStrip1 = new MenuStrip();
            fToolStripMenuItem = new ToolStripMenuItem();
            kkkToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            hjhjToolStripMenuItem = new ToolStripMenuItem();
            dfdfdToolStripMenuItem = new ToolStripMenuItem();
            dfdfdfToolStripMenuItem = new ToolStripMenuItem();
            canculToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fToolStripMenuItem, kkkToolStripMenuItem, toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // fToolStripMenuItem
            // 
            fToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { canculToolStripMenuItem });
            fToolStripMenuItem.Name = "fToolStripMenuItem";
            fToolStripMenuItem.Size = new Size(74, 20);
            fToolStripMenuItem.Text = "canculater";
            fToolStripMenuItem.Click += fToolStripMenuItem_Click;
            // 
            // kkkToolStripMenuItem
            // 
            kkkToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dfdfdfToolStripMenuItem });
            kkkToolStripMenuItem.Name = "kkkToolStripMenuItem";
            kkkToolStripMenuItem.Size = new Size(37, 20);
            kkkToolStripMenuItem.Text = "kkk";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { hjhjToolStripMenuItem, dfdfdToolStripMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(125, 20);
            toolStripMenuItem1.Text = "toolStripMenuItem1";
            // 
            // hjhjToolStripMenuItem
            // 
            hjhjToolStripMenuItem.Name = "hjhjToolStripMenuItem";
            hjhjToolStripMenuItem.Size = new Size(180, 22);
            hjhjToolStripMenuItem.Text = "hjhj";
            // 
            // dfdfdToolStripMenuItem
            // 
            dfdfdToolStripMenuItem.Name = "dfdfdToolStripMenuItem";
            dfdfdToolStripMenuItem.Size = new Size(180, 22);
            dfdfdToolStripMenuItem.Text = "dfdfd";
            // 
            // dfdfdfToolStripMenuItem
            // 
            dfdfdfToolStripMenuItem.Name = "dfdfdfToolStripMenuItem";
            dfdfdfToolStripMenuItem.Size = new Size(180, 22);
            dfdfdfToolStripMenuItem.Text = "dfdfdf";
            // 
            // canculToolStripMenuItem
            // 
            canculToolStripMenuItem.Name = "canculToolStripMenuItem";
            canculToolStripMenuItem.Size = new Size(180, 22);
            canculToolStripMenuItem.Text = "cancul";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form2";
            Text = "k";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fToolStripMenuItem;
        private ToolStripMenuItem kkkToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem hjhjToolStripMenuItem;
        private ToolStripMenuItem dfdfdToolStripMenuItem;
        private ToolStripMenuItem dfdfdfToolStripMenuItem;
        private ToolStripMenuItem canculToolStripMenuItem;
    }
}