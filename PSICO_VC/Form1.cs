using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PSICO_VC
{
    public partial class frmCadPaciente : Form
    {
        private const string TITULO =
            "PSICO 1.0 - VisualCon";

        public frmCadPaciente()
        {
            InitializeComponent();

            cmbStatus.Items.Add("ATIVO");
            cmbStatus.Items.Add("INATIVO");
            cmbStatus.Items.Add("ALTA");

            cmbStatus.Text = "ATIVO";

            CalcularIdade();
        }

        private bool ValidarPaciente()
        {
            if (txtNome.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Nome é obrigatório.",
                    TITULO,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtNome.BackColor =
                    Color.LightCoral;

                txtNome.Focus();

                return false;
            }

            txtNome.BackColor =
                Color.White;

            if (!txtCPF.MaskCompleted)
            {
                MessageBox.Show(
                    "CPF é obrigatório.",
                    TITULO,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCPF.BackColor =
                    Color.LightCoral;

                txtCPF.Focus();

                return false;
            }

            txtCPF.BackColor =
                Color.White;

            if (dtDtNasc.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Data de nascimento inválida.",
                    TITULO,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                dtDtNasc.Focus();

                return false;
            }

            return true;
        }

        private void CalcularIdade()
        {
            DateTime nascimento =
                dtDtNasc.Value.Date;

            DateTime hoje =
                DateTime.Today;

            int anos =
                hoje.Year - nascimento.Year;

            int meses =
                hoje.Month - nascimento.Month;

            int dias =
                hoje.Day - nascimento.Day;

            if (dias < 0)
            {
                meses--;

                dias += DateTime
                    .DaysInMonth(
                        hoje.AddMonths(-1).Year,
                        hoje.AddMonths(-1).Month
                    );
            }

            if (meses < 0)
            {
                anos--;

                meses += 12;
            }

            txtIdade.Text =
                $"{anos} anos, {meses} meses e {dias} dias";
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarPaciente())
            {
                return;
            }

            Paciente paciente = new Paciente();

            paciente.Nome =
                txtNome.Text.ToUpper();

            paciente.CPF =
                txtCPF.Text;

            paciente.DataNascimento =
                dtDtNasc.Value;

            paciente.Status =
                cmbStatus.Text;

            MessageBox.Show(
                $"Nome: {paciente.Nome}\n" +
                $"CPF: {paciente.CPF}\n" +
                $"Status: {paciente.Status}"
            );
        }

        private void dtDtNasc_ValueChanged(object sender, EventArgs e)
        {
            CalcularIdade();
        }
    }
}