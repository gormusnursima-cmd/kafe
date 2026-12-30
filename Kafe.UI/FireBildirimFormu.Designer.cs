using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Kafe.BLL;
using Kafe.Entities;

namespace Kafe.UI
{
    partial class FireBildirimFormu
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // FireBildirimFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "FireBildirimFormu";
            Text = "FireBildirimFormu";
            Load += FireBildirimFormu_Load_1;
            ResumeLayout(false);
        }
    }
}