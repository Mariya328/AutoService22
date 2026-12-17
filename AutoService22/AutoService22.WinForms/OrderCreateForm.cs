using AutoService22.Models;
using AutoService22.Repositories;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AutoService22.WinForms
{
    public partial class OrderCreateForm : Form
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMechanicRepository _mechanicRepository;
        private readonly IWorkTypeRepository _workTypeRepository;
        private ComboBox _cmbMechanic;
        private ComboBox _cmbWorkType;
        private DateTimePicker _dtpDate;
        private NumericUpDown _numCost;

        public OrderCreateForm(
            IOrderRepository orderRepository,
            IMechanicRepository mechanicRepository,
            IWorkTypeRepository workTypeRepository)
        {
            _orderRepository = orderRepository;
            _mechanicRepository = mechanicRepository;
            _workTypeRepository = workTypeRepository;
            InitializeComponent();
            BuildControls();
            LoadMechanics();
            LoadWorkTypes();
        }

        private void BuildControls()
        {
            Text = "Новый заказ";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(430, 220);

            var lblMech = new Label { Text = "Механик:", Location = new Point(20, 20), Width = 120 };
            _cmbMechanic = new ComboBox { Location = new Point(150, 17), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblWork = new Label { Text = "Вид работы:", Location = new Point(20, 55), Width = 120 };
            _cmbWorkType = new ComboBox { Location = new Point(150, 52), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblDate = new Label { Text = "Дата:", Location = new Point(20, 90), Width = 120 };
            _dtpDate = new DateTimePicker { Location = new Point(150, 87), Width = 250 };

            var lblCost = new Label { Text = "Стоимость:", Location = new Point(20, 125), Width = 120 };
            _numCost = new NumericUpDown { Location = new Point(150, 122), Width = 100, DecimalPlaces = 2, Minimum = 0, Maximum = 1000000 };

            var btnOk = new Button { Text = "Сохранить", Location = new Point(150, 170), Width = 100 };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(260, 170), Width = 100 };

            btnOk.Click += (s, e) => Save();
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { lblMech, _cmbMechanic, lblWork, _cmbWorkType, lblDate, _dtpDate, lblCost, _numCost, btnOk, btnCancel });
        }

        private void LoadMechanics()
        {
            _cmbMechanic.DataSource = _mechanicRepository.GetAll().ToList();
            _cmbMechanic.DisplayMember = "FullName";
            _cmbMechanic.ValueMember = "Id";
        }

        private void LoadWorkTypes()
        {
            _cmbWorkType.DataSource = _workTypeRepository.GetAll().ToList();
            _cmbWorkType.DisplayMember = "Name";
            _cmbWorkType.ValueMember = "Id";
        }

        private void Save()
        {
            try
            {
                if (_cmbMechanic.SelectedValue == null || _cmbWorkType.SelectedValue == null)
                {
                    MessageBox.Show("Выберите механика и вид работы", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var order = Order.Create(
                    _orderRepository.GetAll().Count + 1,
                    (int)_cmbMechanic.SelectedValue,
                    (int)_cmbWorkType.SelectedValue,
                    _dtpDate.Value,
                    _numCost.Value);

                _orderRepository.Add(order);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}