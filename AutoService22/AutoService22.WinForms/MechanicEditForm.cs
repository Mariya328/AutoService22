using System;
using System.Drawing;
using System.Windows.Forms;
using AutoService22.Models;
using AutoService22.Repositories;

namespace AutoService22.WinForms
{
    public partial class MechanicEditForm : Form
    {
        private readonly IMechanicRepository _repository;
        private readonly Mechanic _editing;
        private TextBox _txtFullName;
        private TextBox _txtQualification;
        private NumericUpDown _numExperience;

        public MechanicEditForm(IMechanicRepository repository, Mechanic editing)
        {
            _repository = repository;
            _editing = editing;
            InitializeComponent();
            BuildControls();
            if (_editing != null) FillFields();
        }

        private void BuildControls()
        {
            Text = _editing == null ? "Новый механик" : "Редактирование механика";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(430, 180);

            var lblName = new Label { Text = "ФИО:", Location = new Point(20, 20), Width = 120 };
            _txtFullName = new TextBox { Location = new Point(150, 17), Width = 250 };

            var lblQual = new Label { Text = "Квалификация:", Location = new Point(20, 55), Width = 120 };
            _txtQualification = new TextBox { Location = new Point(150, 52), Width = 250 };

            var lblExp = new Label { Text = "Стаж (лет):", Location = new Point(20, 90), Width = 120 };
            _numExperience = new NumericUpDown { Location = new Point(150, 87), Width = 100, Minimum = 0, Maximum = 60 };

            var btnOk = new Button { Text = "Сохранить", Location = new Point(150, 130), Width = 100 };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(260, 130), Width = 100 };

            btnOk.Click += (s, e) => Save();
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { lblName, _txtFullName, lblQual, _txtQualification, lblExp, _numExperience, btnOk, btnCancel });
        }

        private void FillFields()
        {
            _txtFullName.Text = _editing.FullName;
            _txtQualification.Text = _editing.Qualification;
            _numExperience.Value = _editing.ExperienceYears;
        }

        private void Save()
        {
            try
            {
                var id = _editing?.Id ?? _repository.GetAll().Count + 1;
                var mechanic = Mechanic.Create(id, _txtFullName.Text, _txtQualification.Text, (int)_numExperience.Value);

                if (_editing == null) _repository.Add(mechanic);
                else _repository.Update(mechanic);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}