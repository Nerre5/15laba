namespace laba15
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.buttonLinearSearch = new System.Windows.Forms.Button();
            this.buttonBubbleSort = new System.Windows.Forms.Button();
            this.buttonSelectionSort = new System.Windows.Forms.Button();
            this.buttonQuickSort = new System.Windows.Forms.Button();
            this.buttonBinarySearch = new System.Windows.Forms.Button();
            this.textBoxSearchValue = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.richTextBoxLog = new System.Windows.Forms.RichTextBox();
            this.listBoxArray = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonGenerate.Location = new System.Drawing.Point(4, 2);
            this.buttonGenerate.Margin = new System.Windows.Forms.Padding(2);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(115, 38);
            this.buttonGenerate.TabIndex = 0;
            this.buttonGenerate.Text = "Сформировать массив";
            this.buttonGenerate.UseVisualStyleBackColor = false;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            // 
            // buttonLinearSearch
            // 
            this.buttonLinearSearch.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonLinearSearch.Location = new System.Drawing.Point(4, 44);
            this.buttonLinearSearch.Margin = new System.Windows.Forms.Padding(2);
            this.buttonLinearSearch.Name = "buttonLinearSearch";
            this.buttonLinearSearch.Size = new System.Drawing.Size(115, 38);
            this.buttonLinearSearch.TabIndex = 1;
            this.buttonLinearSearch.Text = "Линейный поиск";
            this.buttonLinearSearch.UseVisualStyleBackColor = false;
            this.buttonLinearSearch.Click += new System.EventHandler(this.buttonLinearSearch_Click);
            // 
            // buttonBubbleSort
            // 
            this.buttonBubbleSort.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonBubbleSort.Location = new System.Drawing.Point(4, 170);
            this.buttonBubbleSort.Margin = new System.Windows.Forms.Padding(2);
            this.buttonBubbleSort.Name = "buttonBubbleSort";
            this.buttonBubbleSort.Size = new System.Drawing.Size(115, 38);
            this.buttonBubbleSort.TabIndex = 2;
            this.buttonBubbleSort.Text = "Сортировка пузырьком";
            this.buttonBubbleSort.UseVisualStyleBackColor = false;
            this.buttonBubbleSort.Click += new System.EventHandler(this.buttonBubbleSort_Click);
            // 
            // buttonSelectionSort
            // 
            this.buttonSelectionSort.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonSelectionSort.Location = new System.Drawing.Point(4, 212);
            this.buttonSelectionSort.Margin = new System.Windows.Forms.Padding(2);
            this.buttonSelectionSort.Name = "buttonSelectionSort";
            this.buttonSelectionSort.Size = new System.Drawing.Size(115, 38);
            this.buttonSelectionSort.TabIndex = 3;
            this.buttonSelectionSort.Text = "Сортировка выбором";
            this.buttonSelectionSort.UseVisualStyleBackColor = false;
            this.buttonSelectionSort.Click += new System.EventHandler(this.buttonSelectionSort_Click);
            // 
            // buttonQuickSort
            // 
            this.buttonQuickSort.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonQuickSort.Location = new System.Drawing.Point(4, 128);
            this.buttonQuickSort.Margin = new System.Windows.Forms.Padding(2);
            this.buttonQuickSort.Name = "buttonQuickSort";
            this.buttonQuickSort.Size = new System.Drawing.Size(115, 38);
            this.buttonQuickSort.TabIndex = 4;
            this.buttonQuickSort.Text = "Быстрая сортировка";
            this.buttonQuickSort.UseVisualStyleBackColor = false;
            this.buttonQuickSort.Click += new System.EventHandler(this.buttonQuickSort_Click);
            // 
            // buttonBinarySearch
            // 
            this.buttonBinarySearch.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonBinarySearch.Location = new System.Drawing.Point(4, 86);
            this.buttonBinarySearch.Margin = new System.Windows.Forms.Padding(2);
            this.buttonBinarySearch.Name = "buttonBinarySearch";
            this.buttonBinarySearch.Size = new System.Drawing.Size(115, 38);
            this.buttonBinarySearch.TabIndex = 5;
            this.buttonBinarySearch.Text = "Бинарный поиск";
            this.buttonBinarySearch.UseVisualStyleBackColor = false;
            this.buttonBinarySearch.Click += new System.EventHandler(this.buttonBinarySearch_Click);
            // 
            // textBoxSearchValue
            // 
            this.textBoxSearchValue.Location = new System.Drawing.Point(4, 267);
            this.textBoxSearchValue.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxSearchValue.Multiline = true;
            this.textBoxSearchValue.Name = "textBoxSearchValue";
            this.textBoxSearchValue.Size = new System.Drawing.Size(115, 21);
            this.textBoxSearchValue.TabIndex = 6;
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(1, 252);
            this.labelSearch.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(58, 13);
            this.labelSearch.TabIndex = 7;
            this.labelSearch.Text = "Значение:";
            // 
            // labelStatus
            // 
            this.labelStatus.BackColor = System.Drawing.Color.Gray;
            this.labelStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelStatus.ForeColor = System.Drawing.Color.White;
            this.labelStatus.Location = new System.Drawing.Point(123, 411);
            this.labelStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(359, 65);
            this.labelStatus.TabIndex = 8;
            this.labelStatus.Click += new System.EventHandler(this.labelStatus_Click);
            // 
            // richTextBoxLog
            // 
            this.richTextBoxLog.BackColor = System.Drawing.Color.Black;
            this.richTextBoxLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.richTextBoxLog.Location = new System.Drawing.Point(287, 2);
            this.richTextBoxLog.Margin = new System.Windows.Forms.Padding(2);
            this.richTextBoxLog.Name = "richTextBoxLog";
            this.richTextBoxLog.ReadOnly = true;
            this.richTextBoxLog.Size = new System.Drawing.Size(195, 407);
            this.richTextBoxLog.TabIndex = 10;
            this.richTextBoxLog.Text = "";
            // 
            // listBoxArray
            // 
            this.listBoxArray.FormattingEnabled = true;
            this.listBoxArray.Items.AddRange(new object[] {
            " "});
            this.listBoxArray.Location = new System.Drawing.Point(123, 2);
            this.listBoxArray.Margin = new System.Windows.Forms.Padding(2);
            this.listBoxArray.Name = "listBoxArray";
            this.listBoxArray.Size = new System.Drawing.Size(160, 407);
            this.listBoxArray.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(485, 481);
            this.Controls.Add(this.listBoxArray);
            this.Controls.Add(this.richTextBoxLog);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.labelSearch);
            this.Controls.Add(this.textBoxSearchValue);
            this.Controls.Add(this.buttonBinarySearch);
            this.Controls.Add(this.buttonQuickSort);
            this.Controls.Add(this.buttonSelectionSort);
            this.Controls.Add(this.buttonBubbleSort);
            this.Controls.Add(this.buttonLinearSearch);
            this.Controls.Add(this.buttonGenerate);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Сортировка и поиск ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonGenerate;
        private System.Windows.Forms.Button buttonLinearSearch;
        private System.Windows.Forms.Button buttonBubbleSort;
        private System.Windows.Forms.Button buttonSelectionSort;
        private System.Windows.Forms.Button buttonQuickSort;
        private System.Windows.Forms.Button buttonBinarySearch;
        private System.Windows.Forms.TextBox textBoxSearchValue;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.RichTextBox richTextBoxLog;
        private System.Windows.Forms.ListBox listBoxArray;
    }
}

