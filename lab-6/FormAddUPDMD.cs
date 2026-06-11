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
using lab_6.ModelEF;
using System.Runtime;

namespace lab_6
{
    public partial class FormAddUPDMD : Form
    {
        public FormAddUPDMD()
        {
            InitializeComponent();
        }

        private string Pic_Name;
        private List<Table_Motorbike> vsTable_Motorbike = FormShowMot.DB.Table_Motorbike.ToList();

        private void FormAddUPDMD_Load(object sender, EventArgs e)
        {
            List<string> dictBrand = new List<string>();
            foreach (Table_Motorbike TB in vsTable_Motorbike)
                dictBrand.Add(TB.Brand);
            dictBrand = dictBrand.Distinct().ToList();
            comboBox1.DataSource = dictBrand;
        }

        private void Back_Click(object sender, EventArgs e)
        {
            FormShowMot form = new FormShowMot();   
            form.Visible = true;
            this.Close();
        }

        private void ADD_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(comboBox1.Text) || String.IsNullOrEmpty(textBoxModel.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка");
                return;
            }

            try
            {
                Convert.ToInt32(textBox5.Text);
                Convert.ToInt32(textBox4.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В полях Л/С и Пробег, могут быть только целочисленные данные");
            }

            try
            {
                Convert.ToSingle(textBoxPrice.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Цена, могут быть только числа с плавующей точкой");
                return;
            }

            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Невозможно найти файл!");
                return;
            }

            File.Copy(Pic_Name, $@"Picture\{FLplus1()}{Path.GetExtension(Pic_Name)}");

            Table_Motorbike Ntable_Motorbike = new Table_Motorbike();
            Ntable_Motorbike.ID = FLplus1();
            Ntable_Motorbike.Brand = comboBox1.Text;
            Ntable_Motorbike.Model = textBoxModel.Text;
            Ntable_Motorbike.Price = Convert.ToSingle(textBoxPrice.Text);
            Ntable_Motorbike.Horsepower = Convert.ToInt32(textBox4.Text);
            Ntable_Motorbike.Mileage = Convert.ToInt32(textBox5.Text);
            Ntable_Motorbike.Picture = $@"{FLplus1()}{Path.GetExtension(Pic_Name)}";

            try
            {
                FormShowMot.DB.Table_Motorbike.Add(Ntable_Motorbike);
                FormShowMot.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            MessageBox.Show("Данные успешно добавлены");
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();

            foreach (TextBox textBox in this.Controls.OfType<TextBox>())
                textBox.Text = null;
            comboBox1.SelectedIndex = 0;
            pictureBox1.Image = null;
            Pic_Name = null;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображений (*.bmp, *jpg, *png)| *.bmp;*.jpg;*.png";
            DialogResult result = openFileDialog.ShowDialog();
            if (DialogResult.OK == result)
            {
                Pic_Name = openFileDialog.FileName; 
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',')
                e.Handled = true;
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
          if (String.IsNullOrEmpty(comboBox1.Text) || String.IsNullOrEmpty(textBoxModel.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка");
                return;
            }
        }

        private int FLplus1()
        {
            int max = 0;
            foreach (Table_Motorbike TB in vsTable_Motorbike)
            {
                if (max < TB.ID) max = TB.ID;
            }
            return ++max; //karpunkova
        }
    }
}
