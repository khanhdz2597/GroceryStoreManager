using GroceryStoreManager.DAL.Data;
using GroceryStoreManager.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
namespace GroceryStoreManager.UI
{
    public partial class Form1 : Form
    {
        private readonly AppDbContext _db;
        private bool _isBusy = false;
        private async Task LoadSuppliers()
        {
            var suppliers = await _db.Suppliers
                .AsNoTracking()
                .Select(s => new { s.SupplierId, s.SupplierName })
                .ToListAsync();

            cboSupplier.DataSource = suppliers;
            cboSupplier.DisplayMember = "SupplierName";
            cboSupplier.ValueMember = "SupplierId";
        }
        public Form1(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadSuppliers();
            await LoadProducts();
        }
        private async Task LoadProducts()
        {
            dgvProducts.DataSource = await _db.Products
                .AsNoTracking()
                .Select(p => new
                {
                    p.ProductId,
                    p.Sku,
                    p.ProductName,
                    p.Unit,
                    p.PurchasePrice,
                    p.SalePrice,
                    p.StockQty,
                    p.ReorderLevel,
                    p.SupplierId
                })
                .ToListAsync();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtProductId.Clear();
            txtSku.Clear();
            txtProductName.Clear();
            txtUnit.Clear();
            txtPurchasePrice.Clear();
            txtSalePrice.Clear();
            txtStockQty.Clear();
            txtReorderLevel.Clear();

            // BỎ txtSupplierId, chỉ dùng ComboBox
            cboSupplier.SelectedIndex = -1;

            txtSku.Focus();


        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            _isBusy = true;
            btnAdd.Enabled = false;

            try
            {
                // 1. Lấy dữ liệu text
                var sku = txtSku.Text.Trim();
                var name = txtProductName.Text.Trim();
                var unit = txtUnit.Text.Trim();

                if (string.IsNullOrWhiteSpace(sku))
                {
                    MessageBox.Show("Vui lòng nhập SKU.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSku.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtProductName.Focus();
                    return;
                }

                var culture = System.Globalization.CultureInfo.CurrentCulture;

                if (!decimal.TryParse(txtPurchasePrice.Text.Trim(), System.Globalization.NumberStyles.Number, culture, out var purchasePrice))
                {
                    MessageBox.Show("Giá nhập không hợp lệ.", "Sai dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPurchasePrice.Focus();
                    return;
                }

                if (!decimal.TryParse(txtSalePrice.Text.Trim(), System.Globalization.NumberStyles.Number, culture, out var salePrice))
                {
                    MessageBox.Show("Giá bán không hợp lệ.", "Sai dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSalePrice.Focus();
                    return;
                }

                if (!int.TryParse(txtStockQty.Text.Trim(), out var stockQty))
                {
                    MessageBox.Show("Tồn kho không hợp lệ.", "Sai dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStockQty.Focus();
                    return;
                }

                if (!int.TryParse(txtReorderLevel.Text.Trim(), out var reorderLevel))
                {
                    MessageBox.Show("Mức đặt lại không hợp lệ.", "Sai dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtReorderLevel.Focus();
                    return;
                }

                // 2. LẤY SupplierId TỪ COMBOBOX (THAY txtSupplierId)
                if (cboSupplier.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboSupplier.Focus();
                    return;
                }

                int supplierId = (int)cboSupplier.SelectedValue;

                // 3. Tạo entity
                var product = new Product
                {
                    Sku = sku,
                    ProductName = name,
                    Unit = unit,
                    PurchasePrice = purchasePrice,
                    SalePrice = salePrice,
                    StockQty = stockQty,
                    ReorderLevel = reorderLevel,
                    SupplierId = supplierId   // 👈 CHỖ BẠN HỎI
                };

                // 4. Lưu DB
                _db.Products.Add(product);
                await _db.SaveChangesAsync();

                await LoadProducts();
                btnClear.PerformClick();

                MessageBox.Show("Đã thêm sản phẩm!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAdd.Enabled = true;
                _isBusy = false;
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProducts.Rows[e.RowIndex];

            txtProductId.Text = row.Cells["ProductId"].Value?.ToString() ?? "";
            txtSku.Text = row.Cells["Sku"].Value?.ToString() ?? "";
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            txtUnit.Text = row.Cells["Unit"].Value?.ToString() ?? "";
            txtPurchasePrice.Text = row.Cells["PurchasePrice"].Value?.ToString() ?? "";
            txtSalePrice.Text = row.Cells["SalePrice"].Value?.ToString() ?? "";
            txtStockQty.Text = row.Cells["StockQty"].Value?.ToString() ?? "";
            txtReorderLevel.Text = row.Cells["ReorderLevel"].Value?.ToString() ?? "";
            txtSupplierId.Text = row.Cells["SupplierId"].Value?.ToString() ?? "";
            if (row.Cells["SupplierId"].Value != null)
                cboSupplier.SelectedValue = Convert.ToInt32(row.Cells["SupplierId"].Value);
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            _isBusy = true;
            btnUpdate.Enabled = false;

            try
            {
                // 1. Kiểm tra đã chọn sản phẩm chưa
                if (string.IsNullOrWhiteSpace(txtProductId.Text))
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật.", "Thiếu dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtProductId.Text.Trim(), out var id))
                {
                    MessageBox.Show("ProductId không hợp lệ.", "Sai dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Lấy dữ liệu text
                var sku = txtSku.Text.Trim();
                var name = txtProductName.Text.Trim();
                var unit = txtUnit.Text.Trim();

                if (string.IsNullOrWhiteSpace(sku))
                {
                    MessageBox.Show("Vui lòng nhập SKU.", "Thiếu dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSku.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thiếu dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtProductName.Focus();
                    return;
                }

                // 3. Parse số
                var culture = CultureInfo.CurrentCulture;

                if (!decimal.TryParse(txtPurchasePrice.Text.Trim(), NumberStyles.Number, culture, out var purchasePrice))
                {
                    MessageBox.Show("Giá nhập không hợp lệ.", "Sai dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPurchasePrice.Focus();
                    return;
                }

                if (!decimal.TryParse(txtSalePrice.Text.Trim(), NumberStyles.Number, culture, out var salePrice))
                {
                    MessageBox.Show("Giá bán không hợp lệ.", "Sai dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSalePrice.Focus();
                    return;
                }

                if (!int.TryParse(txtStockQty.Text.Trim(), out var stockQty))
                {
                    MessageBox.Show("Tồn kho không hợp lệ.", "Sai dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStockQty.Focus();
                    return;
                }

                if (!int.TryParse(txtReorderLevel.Text.Trim(), out var reorderLevel))
                {
                    MessageBox.Show("Mức đặt lại không hợp lệ.", "Sai dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtReorderLevel.Focus();
                    return;
                }

                // 4. Lấy SupplierId từ COMBOBOX
                if (cboSupplier.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp.", "Thiếu dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboSupplier.Focus();
                    return;
                }

                int supplierId = (int)cboSupplier.SelectedValue;

                // 5. Lấy entity từ DB
                var product = await _db.Products.FindAsync(id);
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 6. Gán giá trị mới
                product.Sku = sku;
                product.ProductName = name;
                product.Unit = unit;
                product.PurchasePrice = purchasePrice;
                product.SalePrice = salePrice;
                product.StockQty = stockQty;
                product.ReorderLevel = reorderLevel;
                product.SupplierId = supplierId;

                // 7. Lưu DB
                await _db.SaveChangesAsync();
                await LoadProducts();

                MessageBox.Show("Cập nhật sản phẩm thành công!", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdate.Enabled = true;
                _isBusy = false;
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductId.Text))
            {
                MessageBox.Show("Vui lòng chọn 1 dòng sản phẩm để xóa.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Parse ProductId an toàn (tránh crash)
            if (!int.TryParse(txtProductId.Text.Trim(), out var id))
            {
                MessageBox.Show("ProductId không hợp lệ.", "Sai dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3) Tìm sản phẩm
            var product = await _db.Products.FindAsync(id);
            if (product == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm để xóa.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4) Xác nhận
            var confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa sản phẩm này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            // 5) Xóa
            if (confirm == DialogResult.Yes)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
                await LoadProducts();
                btnClear.PerformClick();

                MessageBox.Show("Đã xóa sản phẩm!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private bool TryGetInt(TextBox txt, string fieldName, out int value)
        {
            value = 0;
            var s = txt.Text.Trim();

            if (string.IsNullOrWhiteSpace(s))
            {
                MessageBox.Show($"Vui lòng nhập {fieldName}.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt.Focus();
                return false;
            }

            if (!int.TryParse(s, out value))
            {
                MessageBox.Show($"{fieldName} phải là số nguyên.", "Sai định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt.Focus();
                return false;
            }

            return true;
        }

        private bool TryGetDecimal(TextBox txt, string fieldName, out decimal value)
        {
            value = 0;
            var s = txt.Text.Trim();

            if (string.IsNullOrWhiteSpace(s))
            {
                MessageBox.Show($"Vui lòng nhập {fieldName}.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt.Focus();
                return false;
            }

            // Cho phép bạn nhập 10000 hoặc 10000.5 hoặc 10,5 tùy máy
            s = s.Replace(",", ".");

            if (!decimal.TryParse(s, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out value))
            {
                MessageBox.Show($"{fieldName} phải là số.", "Sai định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt.Focus();
                return false;
            }

            return true;
        }



        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void txtSku_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPurchasePrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtProductId_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void grpProducts_Enter(object sender, EventArgs e)
        {

        }
    }
}
