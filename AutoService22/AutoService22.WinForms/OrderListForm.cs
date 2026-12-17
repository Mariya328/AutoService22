using System;
using System.Linq;
using System.Windows.Forms;
using AutoService22.Models;
using AutoService22.Repositories;

namespace AutoService22.WinForms
{
    public partial class OrderListForm : Form
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMechanicRepository _mechanicRepository;
        private readonly IWorkTypeRepository _workTypeRepository;
        private DataGridView _grid;

        public OrderListForm(
            IOrderRepository orderRepository,
            IMechanicRepository mechanicRepository,
            IWorkTypeRepository workTypeRepository)
        {
            _orderRepository = orderRepository;
            _mechanicRepository = mechanicRepository;
            _workTypeRepository = workTypeRepository;
            InitializeComponent();
            SetupGrid();
            LoadData();
        }

        private void SetupGrid()
        {
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            Controls.Add(_grid);

            var panel = new Panel { Dock = DockStyle.Bottom, Height = 40 };
            var btnAdd = new Button { Text = "Добавить", Dock = DockStyle.Left, Width = 100 };
            btnAdd.Click += (s, e) => OpenCreateForm();
            panel.Controls.Add(btnAdd);
            Controls.Add(panel);
        }

        private void LoadData()
        {
            _grid.DataSource = _orderRepository.GetAll().ToList();
        }

        private void OpenCreateForm()
        {
            var form = new OrderCreateForm(_orderRepository, _mechanicRepository, _workTypeRepository);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }
    }
}