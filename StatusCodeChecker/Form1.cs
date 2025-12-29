using StatusCodeChecker.Services;
using StatusCodeChecker.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StatusCodeChecker
{
    public partial class Form1 : Form
    {
        private readonly ITrueApiService _service = new TrueApiService();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            string codeInput = this.codeInput.Text.Trim();


            string url = urlTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(codeInput)&& !string.IsNullOrEmpty(url))
            {
                // Проверяем тип кода и выдаём соответствующий статус
                bool isValidSSCC = IsValidSSCC(codeInput);

                if (isValidSSCC) {
                    var authResult = await _service.AuthKey(url);

                    string token = await _service.SimpleSignIn(url, authResult.Item1, authResult.Item2);

                    string status = await _service.GetCisesStatusInfo(url, codeInput, token);

                    lblResult.Text = $"Код {codeInput} имеет статус {status}.";
                }
                else
                    lblResult.Text = $"Ошибка: Код {codeInput} недействителен!";
            }
            else
            {
                lblResult.Text = "Не все обязательные поля заполнены.";
            }
        }

        // Функция проверки SSCC-код
        private bool IsValidSSCC(string code)
        {
            return code.Length >= 18 && code.Length <= 74;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
