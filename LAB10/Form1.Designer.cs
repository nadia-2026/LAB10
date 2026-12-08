namespace LAB10
{
    partial class Form1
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
            textBoxName = new TextBox();
            textBoxAge = new TextBox();
            comboBoxEvent = new ComboBox();
            radioButtonOffline = new RadioButton();
            radioButtonOnline = new RadioButton();
            checkBoxNotify = new CheckBox();
            buttonSubmit = new Button();
            labelResult = new Label();
            buttonClear = new Button();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(45, 64);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(125, 27);
            textBoxName.TabIndex = 0;
            textBoxName.TextChanged += textBox1_TextChanged;
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(45, 112);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(125, 27);
            textBoxAge.TabIndex = 1;
            // 
            // comboBoxEvent
            // 
            comboBoxEvent.FormattingEnabled = true;
            comboBoxEvent.Location = new Point(216, 63);
            comboBoxEvent.Name = "comboBoxEvent";
            comboBoxEvent.Size = new Size(151, 28);
            comboBoxEvent.TabIndex = 2;
            // 
            // radioButtonOffline
            // 
            radioButtonOffline.AutoSize = true;
            radioButtonOffline.Location = new Point(405, 68);
            radioButtonOffline.Name = "radioButtonOffline";
            radioButtonOffline.Size = new Size(65, 24);
            radioButtonOffline.TabIndex = 3;
            radioButtonOffline.TabStop = true;
            radioButtonOffline.Text = "очно";
            radioButtonOffline.UseVisualStyleBackColor = true;
            // 
            // radioButtonOnline
            // 
            radioButtonOnline.AutoSize = true;
            radioButtonOnline.Location = new Point(403, 109);
            radioButtonOnline.Name = "radioButtonOnline";
            radioButtonOnline.Size = new Size(82, 24);
            radioButtonOnline.TabIndex = 4;
            radioButtonOnline.TabStop = true;
            radioButtonOnline.Text = "онлайн";
            radioButtonOnline.UseVisualStyleBackColor = true;
            // 
            // checkBoxNotify
            // 
            checkBoxNotify.AutoSize = true;
            checkBoxNotify.Location = new Point(585, 71);
            checkBoxNotify.Name = "checkBoxNotify";
            checkBoxNotify.Size = new Size(211, 24);
            checkBoxNotify.TabIndex = 5;
            checkBoxNotify.Text = "согласие на уведомление";
            checkBoxNotify.UseVisualStyleBackColor = true;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(67, 246);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(94, 29);
            buttonSubmit.TabIndex = 6;
            buttonSubmit.Text = "отправить анкету";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(307, 252);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(50, 20);
            labelResult.TabIndex = 7;
            labelResult.Text = "label1";
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(548, 253);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(94, 29);
            buttonClear.TabIndex = 8;
            buttonClear.Text = "очистить";
            buttonClear.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonClear);
            Controls.Add(labelResult);
            Controls.Add(buttonSubmit);
            Controls.Add(checkBoxNotify);
            Controls.Add(radioButtonOnline);
            Controls.Add(radioButtonOffline);
            Controls.Add(comboBoxEvent);
            Controls.Add(textBoxAge);
            Controls.Add(textBoxName);
            Name = "Form1";
            Text = "Знакомство с windows forms";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private TextBox textBoxAge;
        private ComboBox comboBoxEvent;
        private RadioButton radioButtonOffline;
        private RadioButton radioButtonOnline;
        private CheckBox checkBoxNotify;
        private Button buttonSubmit;
        private Label labelResult;
        private Button buttonClear;
    }
}
