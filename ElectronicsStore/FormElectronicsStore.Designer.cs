namespace ElectronicsStore
{
    partial class FormElectronicsStore
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            directoriesToolStripMenuItem = new ToolStripMenuItem();
            productsToolStripMenuItem = new ToolStripMenuItem();
            customersToolStripMenuItem = new ToolStripMenuItem();
            suppliersToolStripMenuItem = new ToolStripMenuItem();
            operationsToolStripMenuItem = new ToolStripMenuItem();
            ordersToolStripMenuItem = new ToolStripMenuItem();
            suppliesToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            directoriesReportToolStripMenuItem = new ToolStripMenuItem();
            productMovementReportToolStripMenuItem = new ToolStripMenuItem();
            orderCategoryReportToolStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            SuspendLayout();

            menuStrip.Items.AddRange(new ToolStripItem[] { directoriesToolStripMenuItem, operationsToolStripMenuItem, reportsToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(784, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip";

            directoriesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { productsToolStripMenuItem, customersToolStripMenuItem, suppliersToolStripMenuItem });
            directoriesToolStripMenuItem.Name = "directoriesToolStripMenuItem";
            directoriesToolStripMenuItem.Size = new Size(94, 20);
            directoriesToolStripMenuItem.Text = "Справочники";

            productsToolStripMenuItem.Name = "productsToolStripMenuItem";
            productsToolStripMenuItem.Size = new Size(180, 22);
            productsToolStripMenuItem.Text = "Товары";
            productsToolStripMenuItem.Click += ProductsToolStripMenuItem_Click;

            customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            customersToolStripMenuItem.Size = new Size(180, 22);
            customersToolStripMenuItem.Text = "Клиенты";
            customersToolStripMenuItem.Click += CustomersToolStripMenuItem_Click;

            suppliersToolStripMenuItem.Name = "suppliersToolStripMenuItem";
            suppliersToolStripMenuItem.Size = new Size(180, 22);
            suppliersToolStripMenuItem.Text = "Поставщики";
            suppliersToolStripMenuItem.Click += SuppliersToolStripMenuItem_Click;

            operationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ordersToolStripMenuItem, suppliesToolStripMenuItem });
            operationsToolStripMenuItem.Name = "operationsToolStripMenuItem";
            operationsToolStripMenuItem.Size = new Size(75, 20);
            operationsToolStripMenuItem.Text = "Операции";

            ordersToolStripMenuItem.Name = "ordersToolStripMenuItem";
            ordersToolStripMenuItem.Size = new Size(180, 22);
            ordersToolStripMenuItem.Text = "Заказы";
            ordersToolStripMenuItem.Click += OrdersToolStripMenuItem_Click;

            suppliesToolStripMenuItem.Name = "suppliesToolStripMenuItem";
            suppliesToolStripMenuItem.Size = new Size(180, 22);
            suppliesToolStripMenuItem.Text = "Поставки товаров";
            suppliesToolStripMenuItem.Click += SuppliesToolStripMenuItem_Click;

            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                directoriesReportToolStripMenuItem, productMovementReportToolStripMenuItem, orderCategoryReportToolStripMenuItem
            });
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(60, 20);
            reportsToolStripMenuItem.Text = "Отчеты";

            directoriesReportToolStripMenuItem.Name = "directoriesReportToolStripMenuItem";
            directoriesReportToolStripMenuItem.Text = "Справочники (Word)";
            directoriesReportToolStripMenuItem.Click += DirectoriesReportToolStripMenuItem_Click;

            productMovementReportToolStripMenuItem.Name = "productMovementReportToolStripMenuItem";
            productMovementReportToolStripMenuItem.Text = "Движение товаров (Excel)";
            productMovementReportToolStripMenuItem.Click += ProductMovementReportToolStripMenuItem_Click;

            orderCategoryReportToolStripMenuItem.Name = "orderCategoryReportToolStripMenuItem";
            orderCategoryReportToolStripMenuItem.Text = "Заказы по категориям (PDF)";
            orderCategoryReportToolStripMenuItem.Click += OrderCategoryReportToolStripMenuItem_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "FormElectronicsStore";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Интернет-магазин электроники";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem directoriesToolStripMenuItem;
        private ToolStripMenuItem productsToolStripMenuItem;
        private ToolStripMenuItem customersToolStripMenuItem;
        private ToolStripMenuItem suppliersToolStripMenuItem;
        private ToolStripMenuItem operationsToolStripMenuItem;
        private ToolStripMenuItem ordersToolStripMenuItem;
        private ToolStripMenuItem suppliesToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem directoriesReportToolStripMenuItem;
        private ToolStripMenuItem productMovementReportToolStripMenuItem;
        private ToolStripMenuItem orderCategoryReportToolStripMenuItem;
    }
}
