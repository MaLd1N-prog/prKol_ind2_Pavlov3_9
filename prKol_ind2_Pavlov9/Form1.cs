using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace prKol_ind2_Pavlov9
{
    public partial class Form1 : Form
    {
        private Queue<Student> successfulStudents = new Queue<Student>();
        private Queue<Student> unsuccessfulStudents = new Queue<Student>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = openFileDialog1.FileName;
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                successfulStudents.Clear();
                unsuccessfulStudents.Clear();
                rtbResult.Clear();


                if (!File.Exists(txtFilePath.Text))
                {
                    MessageBox.Show("Файл не найден!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                ProcessFile(txtFilePath.Text);


                DisplayResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            private void ProcessFile(string filePath)
            {
               
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    Student student = Student.Parse(line);

                  
                    if (student.IsSuccessful)
                    {
                        successfulStudents.Enqueue(student);
                    }
                    else
                    {
                        unsuccessfulStudents.Enqueue(student);
                    }
                }
            }

            private void DisplayResults()
            {
                rtbResult.AppendText("========== СТУДЕНТЫ, УСПЕШНО СДАВШИЕ СЕССИЮ ==========\r\n\r\n");

             
                foreach (Student student in successfulStudents)
                {
                    rtbResult.AppendText(student.ToString() + "\r\n");
                    rtbResult.AppendText(new string('-', 80) + "\r\n");
                }

                rtbResult.AppendText("\r\n========== ОСТАЛЬНЫЕ СТУДЕНТЫ ==========\r\n\r\n");

               
                foreach (Student student in unsuccessfulStudents)
                {
                    rtbResult.AppendText(student.ToString() + "\r\n");
                    rtbResult.AppendText(new string('-', 80) + "\r\n");
                }

                rtbResult.AppendText($"\r\nВсего студентов: {successfulStudents.Count + unsuccessfulStudents.Count}\r\n");
                rtbResult.AppendText($"Успешно сдали: {successfulStudents.Count}\r\n");
                rtbResult.AppendText($"Не сдали:{unsuccessfulStudents.Count}");
            }
        }
    }

