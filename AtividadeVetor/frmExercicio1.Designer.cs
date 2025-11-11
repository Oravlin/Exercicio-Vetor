namespace AtividadeVetor
{
    partial class frmExercicio1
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
            this.components = new System.ComponentModel.Container();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.txtElemento = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtSaidaA = new System.Windows.Forms.TextBox();
            this.txtSaidaB = new System.Windows.Forms.TextBox();
            this.lblElemento = new System.Windows.Forms.Label();
            this.lblVetorA = new System.Windows.Forms.Label();
            this.lblVetorB = new System.Windows.Forms.Label();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(167, 365);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(110, 42);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // txtElemento
            // 
            this.txtElemento.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtElemento.Location = new System.Drawing.Point(258, 54);
            this.txtElemento.Name = "txtElemento";
            this.txtElemento.Size = new System.Drawing.Size(100, 31);
            this.txtElemento.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtSaidaA
            // 
            this.txtSaidaA.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSaidaA.Location = new System.Drawing.Point(180, 124);
            this.txtSaidaA.Multiline = true;
            this.txtSaidaA.Name = "txtSaidaA";
            this.txtSaidaA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSaidaA.Size = new System.Drawing.Size(178, 190);
            this.txtSaidaA.TabIndex = 3;
            // 
            // txtSaidaB
            // 
            this.txtSaidaB.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSaidaB.Location = new System.Drawing.Point(514, 124);
            this.txtSaidaB.Multiline = true;
            this.txtSaidaB.Name = "txtSaidaB";
            this.txtSaidaB.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSaidaB.Size = new System.Drawing.Size(175, 190);
            this.txtSaidaB.TabIndex = 4;
            // 
            // lblElemento
            // 
            this.lblElemento.AutoSize = true;
            this.lblElemento.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblElemento.Location = new System.Drawing.Point(12, 54);
            this.lblElemento.Name = "lblElemento";
            this.lblElemento.Size = new System.Drawing.Size(231, 31);
            this.lblElemento.TabIndex = 5;
            this.lblElemento.Text = "Insira um número:";
            // 
            // lblVetorA
            // 
            this.lblVetorA.AutoSize = true;
            this.lblVetorA.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVetorA.Location = new System.Drawing.Point(48, 159);
            this.lblVetorA.Name = "lblVetorA";
            this.lblVetorA.Size = new System.Drawing.Size(112, 31);
            this.lblVetorA.TabIndex = 6;
            this.lblVetorA.Text = "Vetor A:";
            // 
            // lblVetorB
            // 
            this.lblVetorB.AutoSize = true;
            this.lblVetorB.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVetorB.Location = new System.Drawing.Point(386, 137);
            this.lblVetorB.Name = "lblVetorB";
            this.lblVetorB.Size = new System.Drawing.Size(112, 31);
            this.lblVetorB.TabIndex = 7;
            this.lblVetorB.Text = "Vetor B:";
            // 
            // btnVoltar
            // 
            this.btnVoltar.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoltar.Location = new System.Drawing.Point(546, 365);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(110, 42);
            this.btnVoltar.TabIndex = 8;
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.UseVisualStyleBackColor = true;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // frmExercicio1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.lblVetorB);
            this.Controls.Add(this.lblVetorA);
            this.Controls.Add(this.lblElemento);
            this.Controls.Add(this.txtSaidaB);
            this.Controls.Add(this.txtSaidaA);
            this.Controls.Add(this.txtElemento);
            this.Controls.Add(this.btnCalcular);
            this.Name = "frmExercicio1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercicio 1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.TextBox txtElemento;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtSaidaA;
        private System.Windows.Forms.TextBox txtSaidaB;
        private System.Windows.Forms.Label lblElemento;
        private System.Windows.Forms.Label lblVetorA;
        private System.Windows.Forms.Label lblVetorB;
        private System.Windows.Forms.Button btnVoltar;
    }
}