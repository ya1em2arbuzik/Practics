namespace Practica4
{
    public partial class ЙОУ : Form
    {
        public ЙОУ()
        {
            InitializeComponent();

            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);

            // Для ListBox1
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);

        }

        // Метод для вычисления результата
        private void CalculateResult()
        {
            double inputValue;

            
            if (!double.TryParse(textBox1.Text, out inputValue)) //  Преобразовываем текст из TextBox1 в число
            {
                textBox2.Text = "Ошибка ввода";
                return;
            }

            // Проверяем, выбран ли какой-то элемент в ListBox
            if (listBox1.SelectedItem == null)
            {
                textBox2.Text = "Выберите функцию";
                return;
            }

            string selectedFunction = listBox1.SelectedItem.ToString();
            double result = 0;

            // Вычисляем в зависимости от выбранной функции
            switch (selectedFunction)
            {
                case "Тангенс":
                    result = Math.Tan(inputValue);
                    break;
                case "Синус":
                    result = Math.Sin(inputValue);
                    break;
                case "Логарифм":
                    if (inputValue > 0)
                        result = Math.Log(inputValue);
                    else
                    {
                        textBox2.Text = "Логарифм <= 0";
                        return;
                    }
                    break;
                default:
                    textBox2.Text = "Неизвестная функция";
                    return;
            }

            // Выводим результат в TextBox2
            textBox2.Text = result.ToString("F4"); // 4 знака после запятой
        }

        // Обработчик изменения текста в TextBox1
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }

        // Обработчик изменения выбранного элемента в ListBox
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

    }
}
