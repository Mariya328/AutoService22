using System;
using System.Windows.Forms;
using Unity;

namespace AutoService22.WinForms
{
    public partial class MainForm : Form
    {
        private readonly IUnityContainer _container;

        public MainForm(IUnityContainer container)
        {
            _container = container;
            InitializeComponent();
            BuildMenu();
        }

        private void BuildMenu()
        {
            var menu = new MenuStrip();

            var directoriesMenu = new ToolStripMenuItem("Справочники");
            directoriesMenu.DropDownItems.Add("Механики", null, (s, e) => OpenMechanicList());
            directoriesMenu.DropDownItems.Add("Виды работ", null, (s, e) => OpenWorkTypeList());

            var operationsMenu = new ToolStripMenuItem("Операции");
            operationsMenu.DropDownItems.Add("Заказы", null, (s, e) => OpenOrderList());

            var reportsMenu = new ToolStripMenuItem("Отчёты");

            menu.Items.Add(directoriesMenu);
            menu.Items.Add(operationsMenu);
            menu.Items.Add(reportsMenu);

            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void OpenMechanicList()
        {
            var form = _container.Resolve<MechanicListForm>();
            form.Show();
        }

        private void OpenWorkTypeList()
        {
            var form = _container.Resolve<WorkTypeListForm>();
            form.Show();
        }

        private void OpenOrderList()
        {
            var form = _container.Resolve<OrderListForm>();
            form.Show();
        }
    }
}