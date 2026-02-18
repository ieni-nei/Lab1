namespace Lab1
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            TabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnClear = new Button();
            listResult = new ListBox();
            btnRun = new Button();
            txtY = new TextBox();
            txtX = new TextBox();
            lblResult = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            tabPage2 = new TabPage();
            btnTriRun = new Button();
            listTriResult = new ListBox();
            txtC = new TextBox();
            txtB = new TextBox();
            txtA = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            tabPage3 = new TabPage();
            lblNumResult = new Label();
            txtN = new TextBox();
            label8 = new Label();
            btnNumCheck = new Button();
            label7 = new Label();
            tabPage4 = new TabPage();
            txtMoneyPaid = new TextBox();
            txtBookPrice = new TextBox();
            listBookstoreResult = new ListBox();
            btnProcessPayment = new Button();
            label10 = new Label();
            label9 = new Label();
            tabPage5 = new TabPage();
            listPerfectResult = new ListBox();
            txtNPerfect = new TextBox();
            label11 = new Label();
            btnFindPerfect = new Button();
            tabPage6 = new TabPage();
            listArrayResult = new ListBox();
            btnFilterArray = new Button();
            txtDigitK = new TextBox();
            txtArrayInput = new TextBox();
            label13 = new Label();
            label12 = new Label();
            tabPage7 = new TabPage();
            label14 = new Label();
            txtTextInput = new TextBox();
            btnAnalyzeText = new Button();
            listTextResult = new ListBox();
            TabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage6.SuspendLayout();
            tabPage7.SuspendLayout();
            SuspendLayout();
            // 
            // TabControl1
            // 
            TabControl1.Controls.Add(tabPage1);
            TabControl1.Controls.Add(tabPage2);
            TabControl1.Controls.Add(tabPage3);
            TabControl1.Controls.Add(tabPage4);
            TabControl1.Controls.Add(tabPage5);
            TabControl1.Controls.Add(tabPage6);
            TabControl1.Controls.Add(tabPage7);
            TabControl1.Location = new Point(0, 0);
            TabControl1.Name = "TabControl1";
            TabControl1.SelectedIndex = 0;
            TabControl1.Size = new Size(788, 438);
            TabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnClear);
            tabPage1.Controls.Add(listResult);
            tabPage1.Controls.Add(btnRun);
            tabPage1.Controls.Add(txtY);
            tabPage1.Controls.Add(txtX);
            tabPage1.Controls.Add(lblResult);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(pictureBox1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(780, 410);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "task1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(17, 261);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // listResult
            // 
            listResult.FormattingEnabled = true;
            listResult.ItemHeight = 15;
            listResult.Location = new Point(246, 105);
            listResult.Name = "listResult";
            listResult.Size = new Size(148, 109);
            listResult.TabIndex = 8;
            // 
            // btnRun
            // 
            btnRun.Location = new Point(99, 261);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(75, 23);
            btnRun.TabIndex = 7;
            btnRun.Text = "Run";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += btnRun_Click;
            // 
            // txtY
            // 
            txtY.Location = new Point(74, 156);
            txtY.Name = "txtY";
            txtY.Size = new Size(100, 23);
            txtY.TabIndex = 6;
            txtY.KeyPress += txtY_KeyPress;
            // 
            // txtX
            // 
            txtX.Location = new Point(74, 114);
            txtX.Name = "txtX";
            txtX.Size = new Size(100, 23);
            txtX.TabIndex = 5;
            txtX.KeyPress += txtX_KeyPress;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(78, 199);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 15);
            lblResult.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(17, 199);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 3;
            label3.Text = "result = ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 156);
            label2.Name = "label2";
            label2.Size = new Size(24, 15);
            label2.TabIndex = 2;
            label2.Text = "y =";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 117);
            label1.Name = "label1";
            label1.Size = new Size(24, 15);
            label1.TabIndex = 1;
            label1.Text = "x =";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(17, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(157, 70);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnTriRun);
            tabPage2.Controls.Add(listTriResult);
            tabPage2.Controls.Add(txtC);
            tabPage2.Controls.Add(txtB);
            tabPage2.Controls.Add(txtA);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(label4);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(780, 410);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "task2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnTriRun
            // 
            btnTriRun.Location = new Point(20, 185);
            btnTriRun.Name = "btnTriRun";
            btnTriRun.Size = new Size(75, 23);
            btnTriRun.TabIndex = 8;
            btnTriRun.Text = "Run";
            btnTriRun.UseVisualStyleBackColor = true;
            btnTriRun.Click += btnTriRun_Click;
            // 
            // listTriResult
            // 
            listTriResult.FormattingEnabled = true;
            listTriResult.ItemHeight = 15;
            listTriResult.Location = new Point(238, 40);
            listTriResult.Name = "listTriResult";
            listTriResult.Size = new Size(184, 109);
            listTriResult.TabIndex = 6;
            // 
            // txtC
            // 
            txtC.Location = new Point(102, 126);
            txtC.Name = "txtC";
            txtC.Size = new Size(100, 23);
            txtC.TabIndex = 5;
            // 
            // txtB
            // 
            txtB.Location = new Point(102, 85);
            txtB.Name = "txtB";
            txtB.Size = new Size(100, 23);
            txtB.TabIndex = 4;
            // 
            // txtA
            // 
            txtA.Location = new Point(102, 47);
            txtA.Name = "txtA";
            txtA.Size = new Size(100, 23);
            txtA.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(35, 126);
            label6.Name = "label6";
            label6.Size = new Size(24, 15);
            label6.TabIndex = 2;
            label6.Text = "c =";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 85);
            label5.Name = "label5";
            label5.Size = new Size(25, 15);
            label5.TabIndex = 1;
            label5.Text = "b =";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 50);
            label4.Name = "label4";
            label4.Size = new Size(24, 15);
            label4.TabIndex = 0;
            label4.Text = "a =";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(lblNumResult);
            tabPage3.Controls.Add(txtN);
            tabPage3.Controls.Add(label8);
            tabPage3.Controls.Add(btnNumCheck);
            tabPage3.Controls.Add(label7);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(780, 410);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "task3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblNumResult
            // 
            lblNumResult.AutoSize = true;
            lblNumResult.Location = new Point(107, 82);
            lblNumResult.Name = "lblNumResult";
            lblNumResult.Size = new Size(0, 15);
            lblNumResult.TabIndex = 4;
            // 
            // txtN
            // 
            txtN.Location = new Point(107, 23);
            txtN.Name = "txtN";
            txtN.Size = new Size(100, 23);
            txtN.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(21, 77);
            label8.Name = "label8";
            label8.Size = new Size(62, 20);
            label8.TabIndex = 2;
            label8.Text = "answer: ";
            // 
            // btnNumCheck
            // 
            btnNumCheck.Location = new Point(21, 133);
            btnNumCheck.Name = "btnNumCheck";
            btnNumCheck.Size = new Size(75, 23);
            btnNumCheck.TabIndex = 1;
            btnNumCheck.Text = "Check";
            btnNumCheck.UseVisualStyleBackColor = true;
            btnNumCheck.Click += btnNumCheck_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 31);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 0;
            label7.Text = "number =";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(txtMoneyPaid);
            tabPage4.Controls.Add(txtBookPrice);
            tabPage4.Controls.Add(listBookstoreResult);
            tabPage4.Controls.Add(btnProcessPayment);
            tabPage4.Controls.Add(label10);
            tabPage4.Controls.Add(label9);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(780, 410);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "task4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // txtMoneyPaid
            // 
            txtMoneyPaid.Location = new Point(109, 69);
            txtMoneyPaid.Name = "txtMoneyPaid";
            txtMoneyPaid.Size = new Size(100, 23);
            txtMoneyPaid.TabIndex = 5;
            // 
            // txtBookPrice
            // 
            txtBookPrice.Location = new Point(109, 23);
            txtBookPrice.Name = "txtBookPrice";
            txtBookPrice.Size = new Size(100, 23);
            txtBookPrice.TabIndex = 4;
            // 
            // listBookstoreResult
            // 
            listBookstoreResult.FormattingEnabled = true;
            listBookstoreResult.ItemHeight = 15;
            listBookstoreResult.Location = new Point(270, 23);
            listBookstoreResult.Name = "listBookstoreResult";
            listBookstoreResult.Size = new Size(155, 124);
            listBookstoreResult.TabIndex = 3;
            // 
            // btnProcessPayment
            // 
            btnProcessPayment.Location = new Point(26, 116);
            btnProcessPayment.Name = "btnProcessPayment";
            btnProcessPayment.Size = new Size(74, 31);
            btnProcessPayment.TabIndex = 2;
            btnProcessPayment.Text = "Calc";
            btnProcessPayment.UseVisualStyleBackColor = true;
            btnProcessPayment.Click += btnProcessPayment_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(26, 72);
            label10.Name = "label10";
            label10.Size = new Size(44, 15);
            label10.TabIndex = 1;
            label10.Text = "Money";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(26, 26);
            label9.Name = "label9";
            label9.Size = new Size(33, 15);
            label9.TabIndex = 0;
            label9.Text = "Price";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(listPerfectResult);
            tabPage5.Controls.Add(txtNPerfect);
            tabPage5.Controls.Add(label11);
            tabPage5.Controls.Add(btnFindPerfect);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(780, 410);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "task5";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // listPerfectResult
            // 
            listPerfectResult.FormattingEnabled = true;
            listPerfectResult.ItemHeight = 15;
            listPerfectResult.Location = new Point(250, 19);
            listPerfectResult.Name = "listPerfectResult";
            listPerfectResult.Size = new Size(180, 154);
            listPerfectResult.TabIndex = 5;
            // 
            // txtNPerfect
            // 
            txtNPerfect.Location = new Point(115, 19);
            txtNPerfect.Name = "txtNPerfect";
            txtNPerfect.Size = new Size(100, 23);
            txtNPerfect.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(29, 27);
            label11.Name = "label11";
            label11.Size = new Size(51, 15);
            label11.TabIndex = 1;
            label11.Text = "Number";
            // 
            // btnFindPerfect
            // 
            btnFindPerfect.Location = new Point(29, 72);
            btnFindPerfect.Name = "btnFindPerfect";
            btnFindPerfect.Size = new Size(75, 23);
            btnFindPerfect.TabIndex = 0;
            btnFindPerfect.Text = "Find";
            btnFindPerfect.UseVisualStyleBackColor = true;
            btnFindPerfect.Click += btnFindPerfect_Click;
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(listArrayResult);
            tabPage6.Controls.Add(btnFilterArray);
            tabPage6.Controls.Add(txtDigitK);
            tabPage6.Controls.Add(txtArrayInput);
            tabPage6.Controls.Add(label13);
            tabPage6.Controls.Add(label12);
            tabPage6.Location = new Point(4, 24);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(780, 410);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "task6";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // listArrayResult
            // 
            listArrayResult.FormattingEnabled = true;
            listArrayResult.ItemHeight = 15;
            listArrayResult.Location = new Point(250, 9);
            listArrayResult.Name = "listArrayResult";
            listArrayResult.Size = new Size(176, 154);
            listArrayResult.TabIndex = 5;
            // 
            // btnFilterArray
            // 
            btnFilterArray.Location = new Point(21, 140);
            btnFilterArray.Name = "btnFilterArray";
            btnFilterArray.Size = new Size(75, 23);
            btnFilterArray.TabIndex = 4;
            btnFilterArray.Text = "Filter";
            btnFilterArray.UseVisualStyleBackColor = true;
            btnFilterArray.Click += btnFilterArray_Click;
            // 
            // txtDigitK
            // 
            txtDigitK.Location = new Point(106, 72);
            txtDigitK.Name = "txtDigitK";
            txtDigitK.Size = new Size(100, 23);
            txtDigitK.TabIndex = 3;
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(106, 24);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(100, 23);
            txtArrayInput.TabIndex = 2;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(21, 72);
            label13.Name = "label13";
            label13.Size = new Size(43, 15);
            label13.TabIndex = 1;
            label13.Text = "Num k";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(21, 27);
            label12.Name = "label12";
            label12.Size = new Size(68, 15);
            label12.TabIndex = 0;
            label12.Text = "Array nums";
            // 
            // tabPage7
            // 
            tabPage7.Controls.Add(listTextResult);
            tabPage7.Controls.Add(btnAnalyzeText);
            tabPage7.Controls.Add(txtTextInput);
            tabPage7.Controls.Add(label14);
            tabPage7.Location = new Point(4, 24);
            tabPage7.Name = "tabPage7";
            tabPage7.Padding = new Padding(3);
            tabPage7.Size = new Size(780, 410);
            tabPage7.TabIndex = 6;
            tabPage7.Text = "task7";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(31, 40);
            label14.Name = "label14";
            label14.Size = new Size(28, 15);
            label14.TabIndex = 0;
            label14.Text = "Text";
            // 
            // txtTextInput
            // 
            txtTextInput.Location = new Point(86, 32);
            txtTextInput.Name = "txtTextInput";
            txtTextInput.Size = new Size(418, 23);
            txtTextInput.TabIndex = 1;
            // 
            // btnAnalyzeText
            // 
            btnAnalyzeText.Location = new Point(31, 112);
            btnAnalyzeText.Name = "btnAnalyzeText";
            btnAnalyzeText.Size = new Size(75, 23);
            btnAnalyzeText.TabIndex = 2;
            btnAnalyzeText.Text = "Analyze";
            btnAnalyzeText.UseVisualStyleBackColor = true;
            btnAnalyzeText.Click += btnAnalyzeText_Click;
            // 
            // listTextResult
            // 
            listTextResult.FormattingEnabled = true;
            listTextResult.ItemHeight = 15;
            listTextResult.Location = new Point(149, 86);
            listTextResult.Name = "listTextResult";
            listTextResult.Size = new Size(234, 49);
            listTextResult.TabIndex = 3;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TabControl1);
            Name = "FrmMain";
            Text = "lab1";
            TabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            tabPage7.ResumeLayout(false);
            tabPage7.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl TabControl1;
        private TabPage tabPage1;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private TabPage tabPage7;
        private PictureBox pictureBox1;
        private Label lblResult;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtY;
        private TextBox txtX;
        private Button btnRun;
        private Button btnClear;
        private ListBox listResult;
        private Button btnFilterArray;
        private TabPage tabPage2;
        private Button btnTriRun;
        private ListBox listTriResult;
        private TextBox txtC;
        private TextBox txtB;
        private TextBox txtA;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtN;
        private Label label8;
        private Button btnNumCheck;
        private Label label7;
        private Label lblNumResult;
        private TextBox txtMoneyPaid;
        private TextBox txtBookPrice;
        private ListBox listBookstoreResult;
        private Button btnProcessPayment;
        private Label label10;
        private Label label9;
        private TextBox txtNPerfect;
        private Label label11;
        private Button btnFindPerfect;
        private ListBox listPerfectResult;
        private TextBox txtDigitK;
        private TextBox txtArrayInput;
        private Label label13;
        private Label label12;
        private ListBox listArrayResult;
        private ListBox listTextResult;
        private Button btnAnalyzeText;
        private TextBox txtTextInput;
        private Label label14;
    }
}
