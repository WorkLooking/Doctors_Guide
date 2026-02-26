namespace Справочник_лекаря
{
    partial class Меню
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
            this.БолезниКнопка = new System.Windows.Forms.Button();
            this.СкладКнопка = new System.Windows.Forms.Button();
            this.МедикаментыКнопка = new System.Windows.Forms.Button();
            this.ОсмотрКнопка = new System.Windows.Forms.Button();
            this.ВыходКнопка = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // БолезниКнопка
            // 
            this.БолезниКнопка.Dock = System.Windows.Forms.DockStyle.Top;
            this.БолезниКнопка.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.БолезниКнопка.Location = new System.Drawing.Point(0, 0);
            this.БолезниКнопка.Name = "БолезниКнопка";
            this.БолезниКнопка.Size = new System.Drawing.Size(656, 54);
            this.БолезниКнопка.TabIndex = 1;
            this.БолезниКнопка.Text = "Болезни";
            this.БолезниКнопка.UseVisualStyleBackColor = true;
            this.БолезниКнопка.Click += new System.EventHandler(this.ButtonIllness);
            // 
            // СкладКнопка
            // 
            this.СкладКнопка.Dock = System.Windows.Forms.DockStyle.Top;
            this.СкладКнопка.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.СкладКнопка.Location = new System.Drawing.Point(0, 54);
            this.СкладКнопка.Name = "СкладКнопка";
            this.СкладКнопка.Size = new System.Drawing.Size(656, 54);
            this.СкладКнопка.TabIndex = 2;
            this.СкладКнопка.Text = "Склад";
            this.СкладКнопка.UseVisualStyleBackColor = true;
            this.СкладКнопка.Click += new System.EventHandler(this.ButtonWarehouse);
            // 
            // МедикаментыКнопка
            // 
            this.МедикаментыКнопка.Dock = System.Windows.Forms.DockStyle.Top;
            this.МедикаментыКнопка.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.МедикаментыКнопка.Location = new System.Drawing.Point(0, 108);
            this.МедикаментыКнопка.Name = "МедикаментыКнопка";
            this.МедикаментыКнопка.Size = new System.Drawing.Size(656, 54);
            this.МедикаментыКнопка.TabIndex = 3;
            this.МедикаментыКнопка.Text = "Медикаменты";
            this.МедикаментыКнопка.UseVisualStyleBackColor = true;
            this.МедикаментыКнопка.Click += new System.EventHandler(this.ButtonMedicines);
            // 
            // ОсмотрКнопка
            // 
            this.ОсмотрКнопка.Dock = System.Windows.Forms.DockStyle.Top;
            this.ОсмотрКнопка.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ОсмотрКнопка.Location = new System.Drawing.Point(0, 162);
            this.ОсмотрКнопка.Name = "ОсмотрКнопка";
            this.ОсмотрКнопка.Size = new System.Drawing.Size(656, 54);
            this.ОсмотрКнопка.TabIndex = 4;
            this.ОсмотрКнопка.Text = "Осмотр";
            this.ОсмотрКнопка.UseVisualStyleBackColor = true;
            this.ОсмотрКнопка.Click += new System.EventHandler(this.ButtonCheckup);
            // 
            // ВыходКнопка
            // 
            this.ВыходКнопка.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ВыходКнопка.Dock = System.Windows.Forms.DockStyle.Top;
            this.ВыходКнопка.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ВыходКнопка.Location = new System.Drawing.Point(0, 216);
            this.ВыходКнопка.Name = "ВыходКнопка";
            this.ВыходКнопка.Size = new System.Drawing.Size(656, 48);
            this.ВыходКнопка.TabIndex = 5;
            this.ВыходКнопка.Text = "Выход";
            this.ВыходКнопка.UseVisualStyleBackColor = false;
            this.ВыходКнопка.Click += new System.EventHandler(this.button5_Click);
            // 
            // Меню
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(656, 279);
            this.Controls.Add(this.ВыходКнопка);
            this.Controls.Add(this.ОсмотрКнопка);
            this.Controls.Add(this.МедикаментыКнопка);
            this.Controls.Add(this.СкладКнопка);
            this.Controls.Add(this.БолезниКнопка);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Меню";
            this.Text = "Меню";
            this.Load += new System.EventHandler(this.База_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button БолезниКнопка;
        private System.Windows.Forms.Button СкладКнопка;
        private System.Windows.Forms.Button МедикаментыКнопка;
        private System.Windows.Forms.Button ОсмотрКнопка;
        private System.Windows.Forms.Button ВыходКнопка;
    }
}

