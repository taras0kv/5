using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Початково ховаємо Kmax, оскільки МДН зазвичай обраний за замовчуванням
           
        }

        // ==========================================================
        // БЛОК РІВНЯНЬ ТА ПОХІДНИХ (з дод. завданням 3)
        // ==========================================================

        double f(double x, ref int k1)
        {
            switch (k1)
            {
                case 0: return x * x - 4;
                case 1: return 3 * x - 4 * Math.Log(x) - 5;
                case 2: return Math.Sin(x) - x / 2.0; // <- ЗАВДАННЯ 3: Нове рівняння
            }
            return 0;
        }

        // Перша похідна
        double fp(double x, double d, ref int k1)
        {
            return (f(x + d, ref k1) - f(x, ref k1)) / d;
        }

        // Друга похідна
        double f2p(double x, double d, ref int k1)
        {
            return (f(x + d, ref k1) + f(x - d, ref k1) - 2 * f(x, ref k1)) / (d * d);
        }

        // ==========================================================
        // ЧИСЕЛЬНІ МЕТОДИ (з дод. завданням 1 - void)
        // ==========================================================

        // Метод Ділення Навпіл (МДН) - void версія
        void MDP(double a, double b, double Eps, ref int k1, ref int L, out double x_res)
        {
            double c = 0, Fc;
            L = 0; // Ініціалізуємо лічильник
            while (b - a > Eps)
            {
                c = 0.5 * (b - a) + a;
                L++; // лічильник кількості поділів інтервалу [a, b]
                Fc = f(c, ref k1);
                if (Math.Abs(Fc) < Eps) // перевірка, чи точка с не є поблизу кореня x*
                {
                    x_res = c; // ЗАВДАННЯ 1: Повертаємо результат через out
                    return;
                }
                if (f(a, ref k1) * Fc > 0) a = c;
                else b = c;
            }
            x_res = c; // ЗАВДАННЯ 1: Повертаємо результат через out
        }

        // Метод Ньютона (МН) - void версія
        void MN(double a, double b, double Eps, ref int k1, int Kmax, ref int L, out double x_res)
        {
            double x, Dx, D;
            int i;
            Dx = 0.0;
            D = Eps / 100.0;
            x = b;
            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                x = a;
            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                MessageBox.Show("Для цього рівняння збіжність ітерацій не гарантована");

            for (i = 1; i <= Kmax; i++)
            {
                Dx = f(x, ref k1) / fp(x, D, ref k1);
                x = x - Dx;
                if (Math.Abs(Dx) < Eps)
                {
                    L = i;
                    x_res = x; // ЗАВДАННЯ 1: Повертаємо результат через out
                    return; // завершення роботи функції MN
                }
            }
            MessageBox.Show("За задану кількість ітерацій кореня не знайдено");
            x_res = -1000.0; // ЗАВДАННЯ 1: Повертаємо ознаку помилки через out
        }


        // ==========================================================
        // ОБРОБНИКИ ПОДІЙ ЕЛЕМЕНТІВ (з дод. завданням 2 - RadioButton)
        // ==========================================================

        // ЗАВДАННЯ 2: Обробники для RadioButton замість ComboBox
        // Щоб створити ці події, двічі клацніть на кожному RadioButton у дизайнері
        private void rbMdn_CheckedChanged(object sender, EventArgs e)
        {
            // Якщо обрано МДН, ховаємо Kmax
            if (rbMdn.Checked)
            {
                label7.Visible = false;
                textBox4.Visible = false;
                textBox4.Clear();
            }
        }

        private void rbNewton_CheckedChanged(object sender, EventArgs e)
        {
            // Якщо обрано Метод Ньютона, показуємо Kmax
            if (rbNewton.Checked)
            {
                label7.Visible = true;
                textBox4.Visible = true;
            }
        }


        // Кнопка "Розв’язати" - модернізована
        private void button1_Click(object sender, EventArgs e)
        {
            int L = 0, k = -1, Kmax = 0, m = -1;
            double D, Eps = 0, a = 0, b = 0;
            double x_result; // ЗАВДАННЯ 1: Змінна для out результату

            // 1. Вибір чисельного методу (з RadioButton)
            if (rbMdn.Checked) m = 0;
            else if (rbNewton.Checked) m = 1;

            if (m == -1)
            {
                MessageBox.Show("Оберіть метод !");
                return;
            }

            // 2. Вибір нелінійного рівняння (з RadioButton)
            if (rbEq1.Checked) k = 0;
            else if (rbEq2.Checked) k = 1;
            else if (rbEq3.Checked) k = 2; // ЗАВДАННЯ 3: Нове рівняння

            if (k == -1)
            {
                MessageBox.Show("Оберіть рівняння !");
                return;
            }

            // 3. Перевірка правильності введення вхідних даних (ваш код без змін)
            if (textBox1.Text == "")
            {
                MessageBox.Show("Введіть число в textBox1 (a)");
                textBox1.Focus();
                return;
            }
            a = Convert.ToDouble(textBox1.Text);

            if (textBox2.Text == "")
            {
                MessageBox.Show("Введіть число в textBox2 (b)");
                textBox2.Focus();
                return;
            }
            b = Convert.ToDouble(textBox2.Text);

            // Автоматична заміна a і b, якщо a > b
            if (a > b)
            {
                D = a;
                a = b;
                b = D;
                textBox1.Text = Convert.ToString(a);
                textBox2.Text = Convert.ToString(b);
            }

            if (textBox3.Text == "")
            {
                MessageBox.Show("Введіть число в textBox3 (Eps)");
                textBox3.Focus();
                return;
            }
            Eps = Convert.ToDouble(textBox3.Text);

            // 4. Валідація Eps (ваш код без змін)
            if ((Eps > 1e-1) || (Eps <= 0))
            {
                Eps = 1e-4; // задаємо примусово Eps = 0.0001
                textBox3.Text = Convert.ToString(Eps);
            }

            // 5. Валідація Kmax (тільки для методу Ньютона)
            if (m == 1) // m == 1 це метод Ньютона
            {
                if (textBox4.Text == "")
                {
                    MessageBox.Show("Введіть число в textBox4 (Kmax)");
                    textBox4.Focus();
                    return;
                }
                Kmax = Convert.ToInt32(textBox4.Text);
            }

            // 6. Специфічна перевірка для МДН (ваш код без змін)
            if (m == 0) // m == 0 це МДН
            {
                if ((f(a, ref k)) * (f(b, ref k)) > 0)
                {
                    MessageBox.Show("На цьому інтервалі [a, b] немає кореня, або їх парна кількість. Введіть правильний інтервал!");
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox1.Focus();
                    return;
                }
            }

            // 7. Перевірка, чи не є межі інтервалу коренями (ваш код без змін)
            if (Math.Abs(f(a, ref k)) < Eps)
            {
                textBox5.Text = Convert.ToString(a);
                textBox6.Text = Convert.ToString(L);
                return;
            }
            if (Math.Abs(f(b, ref k)) < Eps)
            {
                textBox5.Text = Convert.ToString(b);
                textBox6.Text = Convert.ToString(L);
                return;
            }

            // 8. Виклик відповідного методу (оновлено для void)
            switch (m)
            {
                case 0: // виклик методу ділення навпіл MDP
                    {
                        MDP(a, b, Eps, ref k, ref L, out x_result); // ЗАВДАННЯ 1: Виклик void
                        textBox5.Text = Convert.ToString(x_result);
                        textBox6.Text = Convert.ToString(L);
                        label10.Text = "К-ть поділів =";
                    }
                    break;
                case 1: // виклик методу Ньютона MN
                    {
                        MN(a, b, Eps, ref k, Kmax, ref L, out x_result); // ЗАВДАННЯ 1: Виклик void
                        textBox5.Text = Convert.ToString(x_result);
                        textBox6.Text = Convert.ToString(L);
                        label10.Text = "К-ть ітерац.=";
                    }
                    break;
            }
        }

        // Кнопка "Очистити" - модернізована
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            // Повертаємо видимість Kmax до стану, що відповідає вибору RadioButton
            if (rbMdn.Checked)
            {
                label7.Visible = false;
                textBox4.Visible = false;
            }
            else if (rbNewton.Checked)
            {
                label7.Visible = true;
                textBox4.Visible = true;
            }
        }

        // Кнопка "Завершити" (без змін)
        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        // --- Старий обробник від ComboBox1 нам більше не потрібен ---
        // private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        // { ... }

        // Порожні обробники, які у вас були (необов'язкові)
        private void Form1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }

    }
}