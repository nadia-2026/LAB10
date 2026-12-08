using System;
using System.Windows.Forms;

namespace LAB10
{
    public partial class Form1 : Form
    {
        public Form1()
        {  
        InitializeComponent();
        // Заполняем выпадающий список мероприятиями при запуске
        comboBoxEvent.Items.Add("Конференция");
            comboBoxEvent.Items.Add("Семинар");
            comboBoxEvent.Items.Add("Вебинар");
        }

        // Кнопка "Отправить анкету"
        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            // 1. Проверка имени (не пустое ли)
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите имя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Проверка возраста (число ли это и в диапазоне ли)
            if (!int.TryParse(textBoxAge.Text, out int age) || age < 0 || age > 120)
            {
                MessageBox.Show("Введите корректный возраст (от 0 до 120)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Проверка мероприятия
            if (comboBoxEvent.SelectedItem == null)
            {
                MessageBox.Show("Выберите мероприятие!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Проверка формата участия
            string format = "";
            if (radioButtonOffline.Checked) format = "Очно";
            else if (radioButtonOnline.Checked) format = "Онлайн";
            else
            {
                MessageBox.Show("Выберите формат участия!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 5. Уведомления (если галочка стоит - Да, иначе Нет)
            string notify = checkBoxNotify.Checked ? "Да" : "Нет";

            // 6. Вывод результата в Label
            labelResult.Text = $"Имя: {textBoxName.Text}\n" +
                               $"Возраст: {age}\n" +
                               $"Мероприятие: {comboBoxEvent.SelectedItem}\n" +
                               $"Формат: {format}\n" +
                               $"Уведомления: {notify}";
        }

        // Кнопка "Очистить" (Дополнительное задание)
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Clear();
            textBoxAge.Clear();
            comboBoxEvent.SelectedIndex = -1; // Сбрасываем выбор в списке
            radioButtonOffline.Checked = false;
            radioButtonOnline.Checked = false;
            checkBoxNotify.Checked = false;
            labelResult.Text = ""; // Очищаем надпись с результатом
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        
    }
}