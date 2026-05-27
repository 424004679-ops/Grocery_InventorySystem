Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class Form1
    Inherits Form

    Private txtId As TextBox
    Private txtProduct As TextBox
    Private txtPrice As TextBox
    Private txtQty As TextBox
    Private txtSearch As TextBox
    Private cbCategory As ComboBox
    Private cbSupplier As ComboBox
    Private dgv As DataGridView

    Private lblTotalProducts As Label
    Private lblTotalStock As Label
    Private lblLowStock As Label

    Private connString As String =
        "server=localhost;database=inventory_system;uid=root;pwd=;"

    Public Sub New()

        Me.Text          = "Grocery Inventory Management System"
        Me.Width         = 1200
        Me.Height        = 750
        Me.MinimumSize   = New Size(1200, 750)
        Me.MaximumSize   = New Size(1200, 750)
        Me.BackColor     = Color.WhiteSmoke
        Me.StartPosition = FormStartPosition.CenterScreen

        ' ====== TITLE ======
        Dim title As New Label()
        title.Text = "GROCERY INVENTORY MANAGEMENT SYSTEM"
        title.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        title.AutoSize = True
        Me.Controls.Add(title)
        title.Top  = 10
        title.Left = (Me.ClientSize.Width - title.PreferredWidth) / 2

        ' ====== DASHBOARD — smaller boxes ======
        lblTotalProducts = CreateDashboardLabel("Total Products: 0")
        lblTotalStock    = CreateDashboardLabel("Total Stock: 0")
        lblLowStock      = CreateDashboardLabel("Low Stock: 0")
        Me.Controls.Add(lblTotalProducts)
        Me.Controls.Add(lblTotalStock)
        Me.Controls.Add(lblLowStock)

        Dim dashY  As Integer = 58
        Dim dashW  As Integer = 160
        Dim dashH  As Integer = 32
        Dim dashG  As Integer = 14
        Dim dashTW As Integer = dashW * 3 + dashG * 2
        Dim dashX  As Integer = (Me.ClientSize.Width - dashTW) / 2

        lblTotalProducts.Width  = dashW : lblTotalProducts.Height = dashH
        lblTotalProducts.Top    = dashY : lblTotalProducts.Left   = dashX
        lblTotalStock.Width     = dashW : lblTotalStock.Height    = dashH
        lblTotalStock.Top       = dashY : lblTotalStock.Left      = dashX + dashW + dashG
        lblLowStock.Width       = dashW : lblLowStock.Height      = dashH
        lblLowStock.Top         = dashY : lblLowStock.Left        = dashX + (dashW + dashG) * 2

        ' ====== SEARCH ======
        Dim lblSearch As New Label()
        lblSearch.Text     = "Search:"
        lblSearch.Font     = New Font("Segoe UI", 10)
        lblSearch.AutoSize = True
        Me.Controls.Add(lblSearch)

        txtSearch       = New TextBox()
        txtSearch.Width = 250
        Me.Controls.Add(txtSearch)

        Dim btnSearch As Button = CreateButton("SEARCH", 0, 0, Color.MediumSlateBlue)
        btnSearch.ForeColor = Color.White
        Me.Controls.Add(btnSearch)

        Dim searchY   As Integer = dashY + 42
        Dim rightEdge As Integer = Me.ClientSize.Width - 80

        lblSearch.Top  = searchY + 3
        lblSearch.Left = rightEdge - 120 - 250 - 8 - 60
        txtSearch.Top  = searchY
        txtSearch.Left = rightEdge - 120 - 250 - 8
        btnSearch.Top  = searchY - 3
        btnSearch.Left = rightEdge - 120

        ' ====== HIDDEN ID ======
        txtId         = New TextBox()
        txtId.Visible = False
        Me.Controls.Add(txtId)

        ' ====== INPUTS ======
        Dim labelX As Integer = 80
        Dim inputX As Integer = 230
        Dim top    As Integer = 155
        Dim gap    As Integer = 46

        Me.Controls.Add(CreateLabel("Product Name:", labelX, top))
        txtProduct = CreateTextBox(inputX, top)
        Me.Controls.Add(txtProduct)
        top += gap

        Me.Controls.Add(CreateLabel("Category:", labelX, top))
        cbCategory       = New ComboBox()
        cbCategory.Top   = top
        cbCategory.Left  = inputX
        cbCategory.Width = 220
        Me.Controls.Add(cbCategory)
        top += gap

        Me.Controls.Add(CreateLabel("Supplier:", labelX, top))
        cbSupplier       = New ComboBox()
        cbSupplier.Top   = top
        cbSupplier.Left  = inputX
        cbSupplier.Width = 220
        Me.Controls.Add(cbSupplier)
        top += gap

        Me.Controls.Add(CreateLabel("Unit Price:", labelX, top))
        txtPrice = CreateTextBox(inputX, top)
        Me.Controls.Add(txtPrice)
        top += gap

        Me.Controls.Add(CreateLabel("Stock Qty:", labelX, top))
        txtQty = CreateTextBox(inputX, top)
        Me.Controls.Add(txtQty)

        ' ====== BUTTONS ======
        Dim btnTop As Integer = top + 50

        Dim btnAdd    As Button = CreateButton("ADD",    80,  btnTop, Color.SeaGreen)
        Dim btnUpdate As Button = CreateButton("UPDATE", 220, btnTop, Color.Orange)
        Dim btnDelete As Button = CreateButton("DELETE", 360, btnTop, Color.Crimson)
        Dim btnClear  As Button = CreateButton("CLEAR",  500, btnTop, Color.DimGray)

        btnAdd.ForeColor    = Color.White
        btnUpdate.ForeColor = Color.White
        btnDelete.ForeColor = Color.White
        btnClear.ForeColor  = Color.White

        Me.Controls.Add(btnAdd)
        Me.Controls.Add(btnUpdate)
        Me.Controls.Add(btnDelete)
        Me.Controls.Add(btnClear)

        ' ====== STOCK BUTTONS ======
        Dim stkTop As Integer = btnTop + 50

        Dim btnStockIn  As Button = CreateButton("STOCK IN",  80,  stkTop, Color.DodgerBlue)
        Dim btnStockOut As Button = CreateButton("STOCK OUT", 220, stkTop, Color.Firebrick)
        Dim btnReport   As Button = CreateButton("REPORT",    360, stkTop, Color.DarkViolet)

        btnStockIn.ForeColor  = Color.White
        btnStockOut.ForeColor = Color.White
        btnReport.ForeColor   = Color.White

        Me.Controls.Add(btnStockIn)
        Me.Controls.Add(btnStockOut)
        Me.Controls.Add(btnReport)

        ' ====== GRID ======
        Dim gridTop As Integer = stkTop + 55

        dgv = New DataGridView()
        dgv.Top    = gridTop
        dgv.Left   = 40
        dgv.Width  = Me.ClientSize.Width - 80
        dgv.Height = Me.ClientSize.Height - gridTop - 20
        dgv.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.ReadOnly            = True
        dgv.AllowUserToAddRows  = False
        dgv.SelectionMode       = DataGridViewSelectionMode.FullRowSelect
        dgv.BackgroundColor     = Color.White
        dgv.RowHeadersVisible   = False
        Me.Controls.Add(dgv)

        LoadCategories()
        LoadSuppliers()
        LoadData()

        ' ====== SELECT ======
        AddHandler dgv.CellClick, Sub(s, e)
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow = dgv.Rows(e.RowIndex)
                txtId.Text      = If(row.Cells("ProductID").Value IsNot Nothing,    row.Cells("ProductID").Value.ToString(),    "")
                txtProduct.Text = If(row.Cells("ProductName").Value IsNot Nothing,  row.Cells("ProductName").Value.ToString(),  "")
                txtPrice.Text   = If(row.Cells("UnitPrice").Value IsNot Nothing,    row.Cells("UnitPrice").Value.ToString(),    "")
                txtQty.Text     = If(row.Cells("StockQty").Value IsNot Nothing,     row.Cells("StockQty").Value.ToString(),     "")
                cbCategory.Text = If(row.Cells("CategoryName").Value IsNot Nothing, row.Cells("CategoryName").Value.ToString(), "")
                cbSupplier.Text = If(row.Cells("SupplierName").Value IsNot Nothing, row.Cells("SupplierName").Value.ToString(), "")
            End If
        End Sub

        ' ====== ADD ======
        AddHandler btnAdd.Click, Sub(s, e)
            Try
                Using conn As New MySqlConnection(connString)
                    conn.Open()
                    Dim cmd As New MySqlCommand(
                        "INSERT INTO products(CategoryID,SupplierID,ProductName,UnitPrice,StockQty) VALUES(@cat,@sup,@name,@price,@qty)", conn)
                    cmd.Parameters.AddWithValue("@cat",   cbCategory.SelectedValue)
                    cmd.Parameters.AddWithValue("@sup",   cbSupplier.SelectedValue)
                    cmd.Parameters.AddWithValue("@name",  txtProduct.Text)
                    cmd.Parameters.AddWithValue("@price", txtPrice.Text)
                    cmd.Parameters.AddWithValue("@qty",   txtQty.Text)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Product Added!")
                LoadData()
                ClearFields()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Sub

        ' ====== UPDATE ======
        AddHandler btnUpdate.Click, Sub(s, e)
            Try
                Using conn As New MySqlConnection(connString)
                    conn.Open()
                    Dim cmd As New MySqlCommand(
                        "UPDATE products SET CategoryID=@cat,SupplierID=@sup,ProductName=@name,UnitPrice=@price,StockQty=@qty WHERE ProductID=@id", conn)
                    cmd.Parameters.AddWithValue("@id",    txtId.Text)
                    cmd.Parameters.AddWithValue("@cat",   cbCategory.SelectedValue)
                    cmd.Parameters.AddWithValue("@sup",   cbSupplier.SelectedValue)
                    cmd.Parameters.AddWithValue("@name",  txtProduct.Text)
                    cmd.Parameters.AddWithValue("@price", txtPrice.Text)
                    cmd.Parameters.AddWithValue("@qty",   txtQty.Text)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Updated!")
                LoadData()
                ClearFields()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Sub

        ' ====== DELETE ======
        AddHandler btnDelete.Click, Sub(s, e)
            If txtId.Text = "" Then
                MessageBox.Show("Please select a product first.")
                Return
            End If
            Dim confirm As DialogResult = MessageBox.Show(
                "Delete this product and all its transaction records?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If confirm <> DialogResult.Yes Then Return
            Try
                Using conn As New MySqlConnection(connString)
                    conn.Open()
                    ' Delete transactions first to remove foreign key link
                    Dim delTrans As New MySqlCommand(
                        "DELETE FROM transactions WHERE ProductID=@id", conn)
                    delTrans.Parameters.AddWithValue("@id", txtId.Text)
                    delTrans.ExecuteNonQuery()
                    ' Now safe to delete the product
                    Dim delProd As New MySqlCommand(
                        "DELETE FROM products WHERE ProductID=@id", conn)
                    delProd.Parameters.AddWithValue("@id", txtId.Text)
                    delProd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Deleted!")
                LoadData()
                ClearFields()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Sub

        ' ====== CLEAR ======
        AddHandler btnClear.Click, Sub(s, e)
            ClearFields()
        End Sub

        ' ====== SEARCH ======
        AddHandler btnSearch.Click, Sub(s, e)
            Try
                Using conn As New MySqlConnection(connString)
                    conn.Open()
                    Dim da As New MySqlDataAdapter(
                        "SELECT products.ProductID, ProductName, CategoryName, SupplierName, UnitPrice, StockQty " &
                        "FROM products " &
                        "JOIN categories ON products.CategoryID = categories.CategoryID " &
                        "JOIN suppliers ON products.SupplierID = suppliers.SupplierID " &
                        "WHERE ProductName LIKE @search", conn)
                    da.SelectCommand.Parameters.AddWithValue("@search", "%" & txtSearch.Text & "%")
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgv.DataSource = dt
                    HighlightLowStock()
                End Using
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Sub

        ' ====== STOCK IN ======
        AddHandler btnStockIn.Click, Sub(s, e)
            Try
                Dim qty As Integer = Convert.ToInt32(txtQty.Text)
                Using conn As New MySqlConnection(connString)
                    conn.Open()
                    Dim cmd As New MySqlCommand(
                        "UPDATE products SET StockQty = StockQty + @qty WHERE ProductID=@id", conn)
                    cmd.Parameters.AddWithValue("@qty", qty)
                    cmd.Parameters.AddWithValue("@id",  txtId.Text)
                    cmd.ExecuteNonQuery()
                    Dim trans As New MySqlCommand(
                        "INSERT INTO transactions(ProductID,Qty,TxnDate,TxnType) VALUES(@id,@qty,NOW(),'STOCK IN')", conn)
                    trans.Parameters.AddWithValue("@id",  txtId.Text)
                    trans.Parameters.AddWithValue("@qty", qty)
                    trans.ExecuteNonQuery()
                End Using
                MessageBox.Show(
                    "========== RECEIPT ==========" & vbCrLf &
                    "Product: " & txtProduct.Text   & vbCrLf &
                    "Transaction: STOCK IN"          & vbCrLf &
                    "Qty: " & qty                   & vbCrLf &
                    "=============================")
                LoadData()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Sub

        ' ====== STOCK OUT ======
        AddHandler btnStockOut.Click, Sub(s, e)
            Try
                Dim qty As Integer = Convert.ToInt32(txtQty.Text)
                Using conn As New MySqlConnection(connString)
                    conn.Open()
                    Dim cmd As New MySqlCommand(
                        "UPDATE products SET StockQty = StockQty - @qty WHERE ProductID=@id", conn)
                    cmd.Parameters.AddWithValue("@qty", qty)
                    cmd.Parameters.AddWithValue("@id",  txtId.Text)
                    cmd.ExecuteNonQuery()
                    Dim trans As New MySqlCommand(
                        "INSERT INTO transactions(ProductID,Qty,TxnDate,TxnType) VALUES(@id,@qty,NOW(),'STOCK OUT')", conn)
                    trans.Parameters.AddWithValue("@id",  txtId.Text)
                    trans.Parameters.AddWithValue("@qty", qty)
                    trans.ExecuteNonQuery()
                End Using
                MessageBox.Show(
                    "========== RECEIPT ==========" & vbCrLf &
                    "Product: " & txtProduct.Text   & vbCrLf &
                    "Transaction: STOCK OUT"         & vbCrLf &
                    "Qty: " & qty                   & vbCrLf &
                    "=============================")
                LoadData()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Sub

        ' ====== REPORT ======
        AddHandler btnReport.Click, Sub(s, e)
            MessageBox.Show(
                "INVENTORY REPORT" & vbCrLf & vbCrLf &
                "Products are grouped by category." & vbCrLf &
                "Low stock products are highlighted red.")
        End Sub

    End Sub

    ' ====== LOAD DATA ======
    Private Sub LoadData()
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim da As New MySqlDataAdapter(
                    "SELECT products.ProductID, ProductName, CategoryName, SupplierName, UnitPrice, StockQty " &
                    "FROM products " &
                    "JOIN categories ON products.CategoryID = categories.CategoryID " &
                    "JOIN suppliers ON products.SupplierID = suppliers.SupplierID", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgv.DataSource = dt
                ' Must call AFTER DataSource is set so rows exist
                HighlightLowStock()
                UpdateDashboard(dt)
            End Using
        Catch ex As Exception
            MessageBox.Show("DB Error: " & ex.Message)
        End Try
    End Sub

    ' ====== RED HIGHLIGHT — the key fix ======
    Private Sub HighlightLowStock()
        ' Disable built-in selection color interference
        dgv.DefaultCellStyle.SelectionBackColor = Color.SteelBlue
        dgv.DefaultCellStyle.SelectionForeColor = Color.White

        For Each row As DataGridViewRow In dgv.Rows
            If row.IsNewRow Then Continue For
            If row.Cells("StockQty").Value Is Nothing OrElse
               row.Cells("StockQty").Value Is DBNull.Value Then Continue For

            Dim qty As Integer = Convert.ToInt32(row.Cells("StockQty").Value)

            If qty <= 5 Then
                row.DefaultCellStyle.BackColor          = Color.LightCoral
                row.DefaultCellStyle.ForeColor          = Color.DarkRed
                row.DefaultCellStyle.SelectionBackColor = Color.Firebrick
                row.DefaultCellStyle.SelectionForeColor = Color.White
            Else
                row.DefaultCellStyle.BackColor          = Color.White
                row.DefaultCellStyle.ForeColor          = Color.Black
                row.DefaultCellStyle.SelectionBackColor = Color.SteelBlue
                row.DefaultCellStyle.SelectionForeColor = Color.White
            End If
        Next
    End Sub

    Private Sub UpdateDashboard(dt As DataTable)
        Dim totalProducts As Integer = dt.Rows.Count
        Dim totalStock    As Integer = 0
        Dim lowStock      As Integer = 0
        For Each row As DataRow In dt.Rows
            Dim qty As Integer = Convert.ToInt32(row("StockQty"))
            totalStock += qty
            If qty <= 5 Then lowStock += 1
        Next
        lblTotalProducts.Text = "Total Products: " & totalProducts
        lblTotalStock.Text    = "Total Stock: "    & totalStock
        lblLowStock.Text      = "Low Stock: "      & lowStock
    End Sub

    Private Sub LoadCategories()
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim da As New MySqlDataAdapter("SELECT * FROM categories", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                cbCategory.DataSource    = dt
                cbCategory.DisplayMember = "CategoryName"
                cbCategory.ValueMember   = "CategoryID"
            End Using
        Catch ex As Exception
            MessageBox.Show("DB Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadSuppliers()
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim da As New MySqlDataAdapter("SELECT * FROM suppliers", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                cbSupplier.DataSource    = dt
                cbSupplier.DisplayMember = "SupplierName"
                cbSupplier.ValueMember   = "SupplierID"
            End Using
        Catch ex As Exception
            MessageBox.Show("DB Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ClearFields()
        txtId.Text      = ""
        txtProduct.Text = ""
        txtPrice.Text   = ""
        txtQty.Text     = ""
    End Sub

    Private Function CreateLabel(text As String, x As Integer, y As Integer) As Label
        Return New Label() With {
            .Text     = text,
            .Top      = y,
            .Left     = x,
            .AutoSize = True,
            .Font     = New Font("Segoe UI", 10)
        }
    End Function

    Private Function CreateDashboardLabel(text As String) As Label
        Return New Label() With {
            .Text        = text,
            .Width       = 160,
            .Height      = 32,
            .BackColor   = Color.White,
            .BorderStyle = BorderStyle.FixedSingle,
            .TextAlign   = ContentAlignment.MiddleCenter,
            .Font        = New Font("Segoe UI", 9, FontStyle.Bold)
        }
    End Function

    Private Function CreateTextBox(x As Integer, y As Integer) As TextBox
        Return New TextBox() With {
            .Top   = y,
            .Left  = x,
            .Width = 220
        }
    End Function

    Private Function CreateButton(text As String, x As Integer, y As Integer, color As Color) As Button
        Return New Button() With {
            .Text      = text,
            .Top       = y,
            .Left      = x,
            .Width     = 130,
            .Height    = 45,
            .BackColor = color,
            .FlatStyle = FlatStyle.Flat
        }
    End Function

End Class