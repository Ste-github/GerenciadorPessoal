namespace GerenciadorPessoal
{
	partial class MenuTarefas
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
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.Bisque;
			this.button1.Font = new System.Drawing.Font("Source Code Pro Black", 12F, System.Drawing.FontStyle.Bold);
			this.button1.Location = new System.Drawing.Point(249, 111);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(236, 60);
			this.button1.TabIndex = 0;
			this.button1.Text = "Cadastrar";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// button2
			// 
			this.button2.BackColor = System.Drawing.Color.Bisque;
			this.button2.Font = new System.Drawing.Font("Source Code Pro Black", 12F, System.Drawing.FontStyle.Bold);
			this.button2.Location = new System.Drawing.Point(249, 272);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(236, 60);
			this.button2.TabIndex = 1;
			this.button2.Text = "Atualizar";
			this.button2.UseVisualStyleBackColor = false;
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.Bisque;
			this.button3.Font = new System.Drawing.Font("Source Code Pro Black", 12F, System.Drawing.FontStyle.Bold);
			this.button3.Location = new System.Drawing.Point(249, 192);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(236, 60);
			this.button3.TabIndex = 2;
			this.button3.Text = "Consultar";
			this.button3.UseVisualStyleBackColor = false;
			// 
			// button4
			// 
			this.button4.BackColor = System.Drawing.Color.Bisque;
			this.button4.Font = new System.Drawing.Font("Source Code Pro Black", 12F, System.Drawing.FontStyle.Bold);
			this.button4.Location = new System.Drawing.Point(249, 350);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(236, 60);
			this.button4.TabIndex = 3;
			this.button4.Text = "Deletar";
			this.button4.UseVisualStyleBackColor = false;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.DarkSlateGray;
			this.label1.Font = new System.Drawing.Font("Monospac821 BT", 20.25F, System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = System.Drawing.SystemColors.Info;
			this.label1.Location = new System.Drawing.Point(263, 24);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(206, 32);
			this.label1.TabIndex = 4;
			this.label1.Text = "Menu Tarefas";
			// 
			// MenuTarefas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(756, 510);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.button4);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.button1);
			this.Name = "MenuTarefas";
			this.Text = "MenuTarefas";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Label label1;
	}
}