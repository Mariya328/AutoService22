using System;
using System.Drawing;
using System.Windows.Forms;
using AutoService22.Models;
using AutoService22.Repositories;

namespace AutoService22.WinForms
{
    public partial class WorkTypeEditForm : Form
    {
        private readonly IWorkTypeRepository _repository;
        private readonly WorkType _editing;
        private TextBox _txtName;
        private NumericUpDown _numHours;
        private NumericUpDown _numCost;

        public WorkTypeEditForm(IWorkTypeRepository repository, WorkType editing)
        {
            _repository = repository;
            _editing = editing;
            InitializeComponent();
            BuildControls();
            if (_editing != null) FillFields();
        }

        private void BuildControls()
        {
            Text = _editing == null ? "Новый вид работы" : "Редактирование вида работы";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(430, 180);

            var lblName = new Label { Text = "Наименование:", Location = new Point(20, 20), Width = 120 };
            _txtName = new TextBox { Location = new Point(150, 17), Width = 250 };

            var lblHours = new Label { Text = "Нормо-часы:", Location = new Point(20, 55), Width = 120 };
            _numHours = new NumericUpDown { Location = new Point(150, 52), Width = 100, DecimalPlaces = 1, Minimum = 0.1m, Maximum = 1000 };

            var lblCost = new Label { Text = "Стоимость:", Location = new Point(20, 90), Width = 120 };
            _numCost = new NumericUpDown { Location = new Point(150, 87), Width = 100, DecimalPlaces = 2, Minimum = 0, Maximum = 1000000 };

            var btnOk = new Button { Text = "Сохранить", Location = new Point(150, 130), Width = 100 };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(260, 130), Width = 100 };

            btnOk.Click += (s, e) => Save();
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { lblName, _txtName, lblHours, _numHours, lblCost, _numCost, btnOk, btnCancel });
        }

        private void FillFields()
        {
            _txtName.Text = _editing.Name;
            _numHours.Value = _editing.StandardHours;
            _numCost.Value = _editing.Cost;
        }

        private void Save()
        {
            try
            {
                var id = _editing?.Id ?? _repository.GetAll().Count + 1;
                var workType = WorkType.Create(id, _txtName.Text, _numHours.Value, _numCost.Value);

                if (_editing == null) _repository.Add(workType);
                else _repository.Update(workType);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}