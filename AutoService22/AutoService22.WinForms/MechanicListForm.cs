using System;
using System.Linq;
using System.Windows.Forms;
using AutoService22.Models;
using AutoService22.Repositories;

namespace AutoService22.WinForms
{
    public partial class MechanicListForm : Form
    {
        private readonly IMechanicRepository _repository;
        private DataGridView _grid;

        public MechanicListForm(IMechanicRepository repository)
        {
            _repository = repository;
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
            var btnEdit = new Button { Text = "Редактировать", Dock = DockStyle.Left, Width = 110 };
            var btnDelete = new Button { Text = "Удалить", Dock = DockStyle.Left, Width = 100 };

            btnAdd.Click += (s, e) => OpenCreateForm();
            btnEdit.Click += (s, e) => OpenEditForm();
            btnDelete.Click += (s, e) => DeleteSelected();

            panel.Controls.Add(btnDelete);
            panel.Controls.Add(btnEdit);
            panel.Controls.Add(btnAdd);
            Controls.Add(panel);
        }

        private void LoadData()
        {
            _grid.DataSource = _repository.GetAll().ToList();
        }

        private void OpenCreateForm()
        {
            var form = new MechanicEditForm(_repository, null);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void OpenEditForm()
        {
            var selected = _grid.CurrentRow?.DataBoundItem as Mechanic;
            if (selected == null) return;
            var form = new MechanicEditForm(_repository, selected);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void DeleteSelected()
        {
            var selected = _grid.CurrentRow?.DataBoundItem as Mechanic;
            if (selected == null) return;
            if (MessageBox.Show($"Удалить механика «{selected.FullName}»?", "Подтверждение",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _repository.Delete(selected.Id);
                LoadData();
            }
        }
    }
}