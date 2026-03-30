using System.Xml.Linq;

namespace InventoryManagerDb
{
    public partial class MainForm : Form
    {
        private long selectedId = 0;
        public MainForm()
        {
            InitializeComponent();
            InitializeAndRefresh();
        }

        private void InitializeAndRefresh()
        {
            try
            {
                Db.EnsureCreated();
                RefreshGrid();
                StatusLabel.Text = "Database ready.";
            }
            catch (Exception ex)
            {
                StatusLabel.Text = "Startup failed: " + ex.Message;
            }
        }

        private void RefreshGrid()
        {
            DataGrid.DataSource = Db.GetAll();
        }

        private void SearchItems()
        {
            try
            {
                string? name = string.IsNullOrWhiteSpace(NameBox.Text) ? null : NameBox.Text.Trim();
                string? category = string.IsNullOrWhiteSpace(CategoryBox.Text) ? null : CategoryBox.Text.Trim();

                DataGrid.DataSource = Db.Search(name, category);
                StatusLabel.Text = "Search completed successfully.";
            }
            catch (Exception ex)
            {
                StatusLabel.Text = "Search failed: " + ex.Message;
            }
        }

        private void AddItem()
        {
            try
            {
                Product p = ReadInputsForWrite();
                Db.Insert(p);
                RefreshGrid();
                ClearInputs();
                StatusLabel.Text = "Product added successfully.";
            }
            catch (Exception ex)
            {
                StatusLabel.Text = "Add failed: " + ex.Message;
            }
        }

        private void UpdateItem()
        {
            try
            {
                if (selectedId <= 0)
                    throw new Exception("Select a product first.");

                Product input = ReadInputsForWrite();

                Product p = new Product(
                    input.Name,
                    input.Category,
                    input.Quantity,
                    input.Price,
                    selectedId
                );

                Db.Update(p);

                RefreshGrid();
                ClearInputs();
                StatusLabel.Text = "Product updated successfully.";
            }
            catch (Exception ex)
            {
                StatusLabel.Text = "Update failed: " + ex.Message;
            }
        }

        private void DeleteItem()
        {
            try
            {
                if (selectedId <= 0)
                    throw new Exception("Select a product first.");

                Db.Delete(selectedId);

                RefreshGrid();
                ClearInputs();
                selectedId = 0;

                StatusLabel.Text = "Product deleted successfully.";
            }
            catch (Exception ex)
            {
                StatusLabel.Text = "Delete failed: " + ex.Message;
            }
        }

        private Product ReadInputsForWrite()
        {
            string name = NameBox.Text.Trim();
            string category = CategoryBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Name is required.");

            if (string.IsNullOrWhiteSpace(category))
                throw new Exception("Category is required.");

            if (!double.TryParse(PriceBox.Text, out double price) || price < 0)
                throw new Exception("Enter a valid non-negative price.");

            if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity < 0)
                throw new Exception("Enter a valid non-negative quantity.");

            return new Product(name, category, quantity, price);
        }

        private void ClearInputs()
        {
            NameBox.Clear();
            CategoryBox.Clear();
            PriceBox.Clear();
            QuantityBox.Clear();
            selectedId = 0;
        }

        private void LoadSelectedRowToInputs()
        {
            if (DataGrid.CurrentRow == null) return;

            if (DataGrid.CurrentRow.Cells["Id"].Value != null)
            {
                selectedId = Convert.ToInt64(DataGrid.CurrentRow.Cells["Id"].Value);
            }

            NameBox.Text = DataGrid.CurrentRow.Cells["Name"].Value?.ToString();
            CategoryBox.Text = DataGrid.CurrentRow.Cells["Category"].Value?.ToString();
            PriceBox.Text = DataGrid.CurrentRow.Cells["Price"].Value?.ToString();
            QuantityBox.Text = DataGrid.CurrentRow.Cells["Quantity"].Value?.ToString();
        }


        private void AddButton_Click(object sender, EventArgs e)
        {
            AddItem();
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            UpdateItem();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            DeleteItem();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void DataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedRowToInputs();
        }
    }
}
