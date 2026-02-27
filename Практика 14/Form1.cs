using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Практика_14
{
    public partial class Form1 : Form
    {
        Stack<int> stack = new Stack<int>();
        int n;
        string str;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            n = (int)numericUpDown1.Value;
            for (int i = 1; i <= n; i++)
            {
                stack.Push(i);
                Console.WriteLine(stack.Peek());
            }
            foreach (int a in stack.ToArray())
            {
                str += a + " ";
            }

            textBox1.Text = $"Размерность стека: {stack.Count()}\r\n" +
                $"Верхний элемент стека: {stack.Peek()}\r\n" +
                $"Размерность стека: {stack.Count()}\r\n" +
                $"Содержимое стека: {str}\r\n";
            stack.Clear();
            textBox1.Text += $"Новая размерность стека: {stack.Count()}";
        }




        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string math = textBox2.Text;
            bool dig = true;
            foreach(char c in math)
            {
                if (!char.IsDigit(c) && c != '+' && !char.IsControl(c) &&
                    c != '-' && c != '*' && c != '/' && c != '(' && c != ')' )
                {
                    dig = false;
                }
            }
            if (dig)
            {
                File.WriteAllText("t.txt", math);
                StringBuilder corr = new StringBuilder();

                Stack<int> stack2 = new Stack<int>();
                for (int i = 0; i < math.Length; i++)
                {
                    char c = math[i];

                    if (c == '(')
                    {
                        stack2.Push(corr.Length);
                        corr.Append(c);
                    }
                    else if (c == ')')
                    {
                        if (stack2.Count > 0)
                        {
                            stack2.Pop();
                            corr.Append(c);
                        }
                    }
                    else corr.Append(c);
                }
                while (stack2.Count > 0)
                {
                    stack2.Pop();
                    corr.Append(')');
                }

                string res = corr.ToString();
                File.WriteAllText("t1.txt", res);

                if (res == math) textBox3.Text = "Скобки сбалансированы";
                else textBox3.Text = "Выражение исправлено и сохранено в t1.txt";
                textBox2.Text = res;
            }
            else textBox3.Text = "В выражении не должно быть букв и пробелов";
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
