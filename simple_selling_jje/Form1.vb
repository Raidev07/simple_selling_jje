Imports MySql.Data.MySqlClient
Public Class Form1
    Private Sub loadlookups()
        Using con As New MySqlConnection(connstring)
            con.Open()
            'load

            Dim daP As New MySqlDataAdapter("SELECT ProductID, Name, UnitPrice FROM product", con)
            Dim dtP As New DataTable
            daP.Fill(dtP)
            cbprod.DataSource = dtP
            cbprod.DisplayMember = "Name"
            cbprod.ValueMember = "ProductID"

            Dim daC As New MySqlDataAdapter("SELECT CustomerID, Name FROM Customer", con)
            Dim dtC As New DataTable
            daC.Fill(dtC)
            cbcust.DataSource = dtC
            cbcust.DisplayMember = "Name"
            cbcust.ValueMember = "CustomerID"

            Dim daE As New MySqlDataAdapter("SELECT EmployeeID, Name FROM employee", con)
            Dim dtE As New DataTable
            daE.Fill(dtE)
            cbcash.DataSource = dtE
            cbcash.DisplayMember = "Name"
            cbcash.ValueMember = "EmployeeID"
        End Using
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadlookups()

        receiptnotxt.Text = gReceiptNo()
    End Sub
    Private Sub Updatetotal()
        Dim tot As Decimal = 0
        For Each r As DataGridViewRow In dgvitems.Rows
            If Not r.IsNewRow AndAlso r.Cells("linetotal").Value IsNot Nothing Then
                tot += Convert.ToDecimal(r.Cells("linetotal").Value)
            End If
        Next
        total.Text = tot.ToString("N2")
    End Sub

    Private Sub addbtn_Click(sender As Object, e As EventArgs) Handles addbtn.Click
        Dim pid As String = cbprod.SelectedValue.ToString()
        Dim pname As String = cbprod.Text
        Dim qty As Integer = CInt(qtynum.Value)
        Dim unit As Decimal = CDec(CType(cbprod.DataSource, DataTable).Select("ProductID='" & pid & "'")(0)("unitprice"))

        Dim linetotal As Decimal = qty * unit

        Dim idx As Integer = dgvitems.Rows.Add()
        dgvitems.Rows(idx).Cells("itemno").Value = idx + 1
        dgvitems.Rows(idx).Cells("productid").Value = pid
        dgvitems.Rows(idx).Cells("productname").Value = pname
        dgvitems.Rows(idx).Cells("qty").Value = qty
        dgvitems.Rows(idx).Cells("unitprice").Value = unit
        dgvitems.Rows(idx).Cells("linetotal").Value = linetotal

        Updatetotal()
    End Sub
    Private Function gReceiptNo() As String
        Dim newNo As String = "R001"
        Using con As New MySqlConnection(connstring)
            con.Open()
            Dim cmd As New MySqlCommand("SELECT ReceiptNo FROM receipt ORDER BY ReceiptNo DESC LIMIT 1", con)
            Dim lastNoObj As Object = cmd.ExecuteScalar()

            If lastNoObj IsNot Nothing Then
                Dim lastNo As String = lastNoObj.ToString()
                If lastNo.StartsWith("R") AndAlso lastNo.Length > 1 Then
                    Dim numPart As Integer
                    If Integer.TryParse(lastNo.Substring(1), numPart) Then
                        newNo = "R" & (numPart + 1).ToString("000")
                    End If
                End If
            End If
        End Using
        Return newNo
    End Function
    Private Sub savebtn_Click(sender As Object, e As EventArgs) Handles savebtn.Click
        If dgvitems.Rows.Cast(Of DataGridViewRow)().All(Function(r) r.IsNewRow) Then
            MessageBox.Show("No items to save.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim receiptNo As String = receiptnotxt.Text
        Dim Sale As Date = dtp.Value
        Dim cusId As String = If(cbcust.SelectedValue IsNot Nothing, cbcust.SelectedValue.ToString(), Nothing)
        Dim empId As String = cbcash.SelectedValue.ToString()
        Dim totalAmount As Decimal = CDec(total.Text)

        Using con As New MySqlConnection(connstring)
            con.Open()
            Using tr As MySqlTransaction = con.BeginTransaction()
                Try
                    ' Insert receipt header
                    Dim cmdR As New MySqlCommand("INSERT INTO receipt (ReceiptNo, Date, CustomerID, EmployeeID, TotalAmount) VALUES (@r,@d,@c,@e,@t)", con, tr)
                    cmdR.Parameters.AddWithValue("@r", receiptNo)
                    cmdR.Parameters.AddWithValue("@d", Sale)
                    cmdR.Parameters.AddWithValue("@c", cusId)
                    cmdR.Parameters.AddWithValue("@e", empId)
                    cmdR.Parameters.AddWithValue("@t", totalAmount)
                    cmdR.ExecuteNonQuery()

                    ' Insert items
                    Dim itemNo As Integer = 0
                    For Each row As DataGridViewRow In dgvitems.Rows
                        If row.IsNewRow Then Continue For

                        itemNo += 1
                        Dim cmdI As New MySqlCommand("INSERT INTO receipt_item (ReceiptNo, ItemNo, ProductID, Qty, UnitPrice, LineTotal) VALUES (@r,@in,@pid,@q,@up,@lt)", con, tr)
                        cmdI.Parameters.AddWithValue("@r", receiptNo)
                        cmdI.Parameters.AddWithValue("@in", itemNo)
                        cmdI.Parameters.AddWithValue("@pid", If(row.Cells("productid").Value IsNot Nothing, row.Cells("productid").Value.ToString(), String.Empty))
                        cmdI.Parameters.AddWithValue("@q", If(row.Cells("qty").Value IsNot Nothing, Convert.ToInt32(row.Cells("qty").Value), 0))
                        cmdI.Parameters.AddWithValue("@up", If(row.Cells("unitprice").Value IsNot Nothing, Convert.ToDecimal(row.Cells("unitprice").Value), 0D))
                        cmdI.Parameters.AddWithValue("@lt", If(row.Cells("linetotal").Value IsNot Nothing, Convert.ToDecimal(row.Cells("linetotal").Value), 0D))
                        cmdI.ExecuteNonQuery()

                        ' Optional: update product stock
                        Dim cmdUpd As New MySqlCommand("UPDATE product SET StockQty = StockQty - @q WHERE productid = @pid", con, tr)
                        cmdUpd.Parameters.AddWithValue("@q", If(row.Cells("qty").Value IsNot Nothing, Convert.ToInt32(row.Cells("qty").Value), 0))
                        cmdUpd.Parameters.AddWithValue("@pid", If(row.Cells("productid").Value IsNot Nothing, row.Cells("productid").Value.ToString(), String.Empty))
                        cmdUpd.ExecuteNonQuery()
                    Next

                    tr.Commit()
                    MessageBox.Show("Sale saved. Receipt No: " & receiptNo)
                Catch ex As Exception
                    tr.Rollback()
                    MessageBox.Show("Error saving sale: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    'Private Sub ClearsaleForm()
    'dgvitem.Rows.Clear()
    'linetotals.Text = "0.00"
    'End Sub

    'Private Sub LoadReceipts()
    'dt As New DataTable
    'Using con As New MySqlConnection(connString)
    'Using cmd As New MySqlCommand("SELECT ReceiptNo, Date, CustomerID, EmployeeID, TotalAmount FROM receipt", con)
    'con.Open()
    'Using da As New MySqlDataAdapter(cmd)
    ' da.Fill(dt)
    'End Using
    'End Using
    'End Sub
End Class
