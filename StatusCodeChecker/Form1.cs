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
            string input = txtInput.Text.Trim();
            string uuid = uuidTextBox.Text.Trim();
            string data = dataTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(input)&& !string.IsNullOrEmpty(uuid) && !string.IsNullOrEmpty(data))
            {
                // Проверяем тип кода и выдаём соответствующий статус
                bool isValidSSCC = IsValidSSCC(input);

                if (isValidSSCC) {

                    string token = await _service.SimpleSignIn(uuid, data);

                    string status = await _service.GetCisesStatusInfo(input, token);

                    lblResult.Text = $"Код {input} имеет статус {status}.";
                }
                else
                    lblResult.Text = $"Ошибка: Код {input} недействителен!";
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
