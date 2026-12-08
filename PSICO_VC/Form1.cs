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
            "PSICO 1.0.4 - VisualCon";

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

            if (!CPFValido(txtCPF.Text))
            {
                MessageBox.Show(
                    "CPF inválido.",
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

        private bool CPFValido(string cpf)
        {

            cpf = cpf.Replace(".", "")
                     .Replace(",", "")
                     .Replace("-", "")
                     .Trim();

            if (cpf.Length != 11)
                return false;

            if (cpf == "00000000000" ||
                cpf == "11111111111" ||
                cpf == "22222222222" ||
                cpf == "33333333333" ||
                cpf == "44444444444" ||
                cpf == "55555555555" ||
                cpf == "66666666666" ||
                cpf == "77777777777" ||
                cpf == "88888888888" ||
                cpf == "99999999999")
                return false;

            int soma = 0;

            for (int i = 0; i < 9; i++)
            {
                soma += (cpf[i] - '0') * (10 - i);
            }

            int resto = soma % 11;

            int dv1 = resto < 2 ? 0 : 11 - resto;

            soma = 0;

            for (int i = 0; i < 10; i++)
            {
                soma += (cpf[i] - '0') * (11 - i);
            }

            resto = soma % 11;

            int dv2 = resto < 2 ? 0 : 11 - resto;

            return cpf[9] - '0' == dv1
                && cpf[10] - '0' == dv2;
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