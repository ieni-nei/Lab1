using System.Numerics;

namespace Lab1
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            double x = Convert.ToDouble(txtX.Text);
            double y = Convert.ToDouble(txtY.Text);
            double result = (3 + Math.Exp(y - 1)) / (1 + Math.Pow(x, 2) * Math.Abs(y - Math.Tan(x)));

            lblResult.Text = result.ToString();
            listResult.Items.Add(result.ToString());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtX.Text = "";
            txtY.Clear();
            listResult.Items.Clear();
            lblResult.Text = string.Empty;
        }

        private void txtX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра
                return;
            }
            if (e.KeyChar == '.')
            {
                // крапку замінемо комою
                e.KeyChar = ',';
            }
            if (e.KeyChar == ',')
            {
                if (txtX.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування
                    e.Handled = true;
                }
                return;
            }
            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc>
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter>
                    // встановити курсор на кнопку OK
                    btnRun.Focus();
                return;
            }
            // інші символи заборонені
            e.Handled = true;
        }

        private void txtY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра
                return;
            }
            if (e.KeyChar == '.')
            {
                // крапку замінемо комою
                e.KeyChar = ',';
            }
            if (e.KeyChar == ',')
            {
                if (txtY.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування
                    e.Handled = true;
                }
                return;
            }
            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc>
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter>
                    // встановити курсор на кнопку OK
                    btnRun.Focus();
                return;
            }
            // інші символи заборонені
            e.Handled = true;
        }

        private void btnTriRun_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(txtA.Text);
                double b = Convert.ToDouble(txtB.Text);
                double c = Convert.ToDouble(txtC.Text);

                // очистка
                listTriResult.Items.Clear();

                // обрахування за теоремою косинусів
                double alphaRad = Math.Acos((b * b + c * c - a * a) / (2 * b * c));
                double betaRad = Math.Acos((a * a + c * c - b * b) / (2 * a * c));
                double gammaRad = Math.Acos((a * a + b * b - c * c) / (2 * a * b));

                // переведення до градусів
                double alphaDeg = alphaRad * 180 / Math.PI;
                double betaDeg = betaRad * 180 / Math.PI;
                double gammaDeg = gammaRad * 180 / Math.PI;

                // виведення
                listTriResult.Items.Add($"α = {alphaRad:F4} rad  ({alphaDeg:F2}°)");
                listTriResult.Items.Add($"β = {betaRad:F4} rad  ({betaDeg:F2}°)");
                listTriResult.Items.Add($"γ = {gammaRad:F4} rad  ({gammaDeg:F2}°)");
            }
            catch
            {
                // винятки вводу
                MessageBox.Show("Помилка вводу.");
            }
        }

            private void btnNumCheck_Click(object sender, EventArgs e)
            {
                try
                {
                    int n = Convert.ToInt32(txtN.Text);

                    bool result = NumberChecker.isEvenTwoDigit(n);

                    lblNumResult.Text = string.Empty;
                    lblNumResult.Text = result.ToString();
                }
                catch
                {
                    MessageBox.Show("Помилка вводу.");
                }
            }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            try
            {
                double bookPrice = Convert.ToDouble(txtBookPrice.Text);
                double moneyPaid = Convert.ToDouble(txtMoneyPaid.Text);

                var result = BookstoreService.processPayment(bookPrice, moneyPaid);

                listBookstoreResult.Items.Clear();
                listBookstoreResult.Items.Add($"Вартість книги: {bookPrice:F2}");
                listBookstoreResult.Items.Add($"Внесено: {moneyPaid:F2}");
                listBookstoreResult.Items.Add(result.message);

                if (result.difference > 0)
                {
                    if (moneyPaid > bookPrice)
                        listBookstoreResult.Items.Add($"Решта: {result.difference:F2}");
                    else
                        listBookstoreResult.Items.Add($"Не вистачає: {result.difference:F2}");
                }
            }
            catch
            {
                MessageBox.Show("Помилка вводу.");
            }
        }

        private void btnFindPerfect_Click(object sender, EventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(txtNPerfect.Text);

                if (n <= 1)
                {
                    MessageBox.Show("Введіть N > 1");
                    return;
                }

                var perfectNumbers = PerfectNumberService.getPerfectNumbers(n);

                listPerfectResult.Items.Clear();
                listPerfectResult.Items.Add($"Досконалі числа, що менші за {n}:");

                if (perfectNumbers.Count == 0)
                {
                    listPerfectResult.Items.Add("Не знайдено.");
                }
                else
                {
                    foreach (int number in perfectNumbers)
                    {
                        listPerfectResult.Items.Add(number);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Помилка вводу.");
            }
        }

        private void btnFilterArray_Click(object sender, EventArgs e)
        {
            try
            {
                // считати значення k
                int k = Convert.ToInt32(txtDigitK.Text);

                if (k < 0 || k > 9)
                {
                    MessageBox.Show("Число k повинно бути між 0 та 9.");
                    return;
                }

                // пройтися по масиву з текстового поля (пробіли розділяють числа)
                string[] parts = txtArrayInput.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                int[] sourceArray = new int[parts.Length];

                for (int i = 0; i < parts.Length; i++)
                {
                    sourceArray[i] = Convert.ToInt32(parts[i]);

                    if (sourceArray[i] <= 0)
                    {
                        MessageBox.Show("Числа мають бути натуральними.");
                        return;
                    }
                }

                int[] resultArray = ArrayFilterService.filterByLastDigit(sourceArray, k);

                listArrayResult.Items.Clear();
                listArrayResult.Items.Add("Опрацьоваий масив:");

                if (resultArray.Length == 0)
                {
                    listArrayResult.Items.Add("Не знайдені числа.");
                }
                else
                {
                    foreach (int number in resultArray)
                    {
                        listArrayResult.Items.Add(number);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Помилка вводу.");
            }
        }

        private void btnAnalyzeText_Click(object sender, EventArgs e)
        {
            try
            {
                string text = txtTextInput.Text;

                var result = TextAnalysisService.analyzeText(text);

                listTextResult.Items.Clear();
                listTextResult.Items.Add("Результат аналізу тексту:");
                listTextResult.Items.Add($"Довжина найкоротшого слова: {result.shortestLength}");
                listTextResult.Items.Add($"Довжина найдовшого слова: {result.longestLength}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}

