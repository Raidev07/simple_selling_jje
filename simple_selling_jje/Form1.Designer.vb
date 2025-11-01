<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        receiptlbl = New Label()
        datelbl = New Label()
        cuslbl = New Label()
        cashlbl = New Label()
        prodlbl = New Label()
        qtylbl = New Label()
        pricelbl = New Label()
        priceslbl = New Label()
        tamountlbl = New Label()
        total = New Label()
        receiptnotxt = New TextBox()
        cbcust = New ComboBox()
        cbcash = New ComboBox()
        cbprod = New ComboBox()
        qtynum = New NumericUpDown()
        savebtn = New Button()
        clearbtn = New Button()
        printbtn = New Button()
        addbtn = New Button()
        dgvitems = New DataGridView()
        ItemNo = New DataGridViewTextBoxColumn()
        productid = New DataGridViewTextBoxColumn()
        productname = New DataGridViewTextBoxColumn()
        qty = New DataGridViewTextBoxColumn()
        unitprice = New DataGridViewTextBoxColumn()
        linetotal = New DataGridViewTextBoxColumn()
        dtp = New DateTimePicker()
        CType(qtynum, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvitems, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' receiptlbl
        ' 
        receiptlbl.AutoSize = True
        receiptlbl.Location = New Point(40, 33)
        receiptlbl.Name = "receiptlbl"
        receiptlbl.Size = New Size(86, 20)
        receiptlbl.TabIndex = 0
        receiptlbl.Text = "Receipt No:"
        ' 
        ' datelbl
        ' 
        datelbl.AutoSize = True
        datelbl.Location = New Point(40, 72)
        datelbl.Name = "datelbl"
        datelbl.Size = New Size(44, 20)
        datelbl.TabIndex = 1
        datelbl.Text = "Date:"
        ' 
        ' cuslbl
        ' 
        cuslbl.AutoSize = True
        cuslbl.Location = New Point(40, 111)
        cuslbl.Name = "cuslbl"
        cuslbl.Size = New Size(72, 20)
        cuslbl.TabIndex = 2
        cuslbl.Text = "Customer"
        ' 
        ' cashlbl
        ' 
        cashlbl.AutoSize = True
        cashlbl.Location = New Point(40, 153)
        cashlbl.Name = "cashlbl"
        cashlbl.Size = New Size(60, 20)
        cashlbl.TabIndex = 3
        cashlbl.Text = "Cashier:"
        ' 
        ' prodlbl
        ' 
        prodlbl.AutoSize = True
        prodlbl.Location = New Point(40, 193)
        prodlbl.Name = "prodlbl"
        prodlbl.Size = New Size(61, 20)
        prodlbl.TabIndex = 4
        prodlbl.Text = "product"
        ' 
        ' qtylbl
        ' 
        qtylbl.AutoSize = True
        qtylbl.Location = New Point(40, 235)
        qtylbl.Name = "qtylbl"
        qtylbl.Size = New Size(63, 20)
        qtylbl.TabIndex = 5
        qtylbl.Text = "quantity"
        ' 
        ' pricelbl
        ' 
        pricelbl.AutoSize = True
        pricelbl.Location = New Point(40, 272)
        pricelbl.Name = "pricelbl"
        pricelbl.Size = New Size(42, 20)
        pricelbl.TabIndex = 6
        pricelbl.Text = "price"
        ' 
        ' priceslbl
        ' 
        priceslbl.AutoSize = True
        priceslbl.Location = New Point(134, 272)
        priceslbl.Name = "priceslbl"
        priceslbl.Size = New Size(53, 20)
        priceslbl.TabIndex = 7
        priceslbl.Text = "Label8"
        ' 
        ' tamountlbl
        ' 
        tamountlbl.AutoSize = True
        tamountlbl.Location = New Point(37, 451)
        tamountlbl.Name = "tamountlbl"
        tamountlbl.Size = New Size(100, 20)
        tamountlbl.TabIndex = 8
        tamountlbl.Text = "Total amount:"
        ' 
        ' total
        ' 
        total.AutoSize = True
        total.Location = New Point(146, 452)
        total.Name = "total"
        total.Size = New Size(61, 20)
        total.TabIndex = 9
        total.Text = "Label10"
        ' 
        ' receiptnotxt
        ' 
        receiptnotxt.Location = New Point(134, 30)
        receiptnotxt.Name = "receiptnotxt"
        receiptnotxt.Size = New Size(227, 27)
        receiptnotxt.TabIndex = 10
        ' 
        ' cbcust
        ' 
        cbcust.FormattingEnabled = True
        cbcust.Location = New Point(137, 108)
        cbcust.Name = "cbcust"
        cbcust.Size = New Size(212, 28)
        cbcust.TabIndex = 12
        ' 
        ' cbcash
        ' 
        cbcash.FormattingEnabled = True
        cbcash.Location = New Point(137, 145)
        cbcash.Name = "cbcash"
        cbcash.Size = New Size(213, 28)
        cbcash.TabIndex = 13
        ' 
        ' cbprod
        ' 
        cbprod.FormattingEnabled = True
        cbprod.Location = New Point(136, 179)
        cbprod.Name = "cbprod"
        cbprod.Size = New Size(225, 28)
        cbprod.TabIndex = 14
        ' 
        ' qtynum
        ' 
        qtynum.Location = New Point(141, 227)
        qtynum.Name = "qtynum"
        qtynum.Size = New Size(235, 27)
        qtynum.TabIndex = 15
        ' 
        ' savebtn
        ' 
        savebtn.Location = New Point(267, 446)
        savebtn.Name = "savebtn"
        savebtn.Size = New Size(109, 26)
        savebtn.TabIndex = 16
        savebtn.Text = "save"
        savebtn.UseVisualStyleBackColor = True
        ' 
        ' clearbtn
        ' 
        clearbtn.Location = New Point(416, 443)
        clearbtn.Name = "clearbtn"
        clearbtn.Size = New Size(134, 29)
        clearbtn.TabIndex = 17
        clearbtn.Text = "clear"
        clearbtn.UseVisualStyleBackColor = True
        ' 
        ' printbtn
        ' 
        printbtn.Location = New Point(582, 448)
        printbtn.Name = "printbtn"
        printbtn.Size = New Size(131, 27)
        printbtn.TabIndex = 18
        printbtn.Text = "print"
        printbtn.UseVisualStyleBackColor = True
        ' 
        ' addbtn
        ' 
        addbtn.Location = New Point(605, 247)
        addbtn.Name = "addbtn"
        addbtn.Size = New Size(150, 29)
        addbtn.TabIndex = 19
        addbtn.Text = "add"
        addbtn.UseVisualStyleBackColor = True
        ' 
        ' dgvitems
        ' 
        dgvitems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvitems.Columns.AddRange(New DataGridViewColumn() {ItemNo, productid, productname, qty, unitprice, linetotal})
        dgvitems.Location = New Point(23, 309)
        dgvitems.Name = "dgvitems"
        dgvitems.RowHeadersWidth = 51
        dgvitems.Size = New Size(804, 128)
        dgvitems.TabIndex = 20
        ' 
        ' ItemNo
        ' 
        ItemNo.HeaderText = "itemno"
        ItemNo.MinimumWidth = 6
        ItemNo.Name = "ItemNo"
        ItemNo.Width = 125
        ' 
        ' productid
        ' 
        productid.HeaderText = "productid"
        productid.MinimumWidth = 6
        productid.Name = "productid"
        productid.Width = 125
        ' 
        ' productname
        ' 
        productname.HeaderText = "productname"
        productname.MinimumWidth = 6
        productname.Name = "productname"
        productname.Width = 125
        ' 
        ' qty
        ' 
        qty.HeaderText = "qtys"
        qty.MinimumWidth = 6
        qty.Name = "qty"
        qty.Width = 125
        ' 
        ' unitprice
        ' 
        unitprice.HeaderText = "unitprice"
        unitprice.MinimumWidth = 6
        unitprice.Name = "unitprice"
        unitprice.Width = 125
        ' 
        ' linetotal
        ' 
        linetotal.HeaderText = "linetotal"
        linetotal.MinimumWidth = 6
        linetotal.Name = "linetotal"
        linetotal.Width = 125
        ' 
        ' dtp
        ' 
        dtp.Location = New Point(146, 67)
        dtp.Name = "dtp"
        dtp.Size = New Size(249, 27)
        dtp.TabIndex = 21
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(859, 501)
        Controls.Add(dtp)
        Controls.Add(dgvitems)
        Controls.Add(addbtn)
        Controls.Add(printbtn)
        Controls.Add(clearbtn)
        Controls.Add(savebtn)
        Controls.Add(qtynum)
        Controls.Add(cbprod)
        Controls.Add(cbcash)
        Controls.Add(cbcust)
        Controls.Add(receiptnotxt)
        Controls.Add(total)
        Controls.Add(tamountlbl)
        Controls.Add(priceslbl)
        Controls.Add(pricelbl)
        Controls.Add(qtylbl)
        Controls.Add(prodlbl)
        Controls.Add(cashlbl)
        Controls.Add(cuslbl)
        Controls.Add(datelbl)
        Controls.Add(receiptlbl)
        Name = "Form1"
        Text = "Form1"
        CType(qtynum, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvitems, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents receiptlbl As Label
    Friend WithEvents datelbl As Label
    Friend WithEvents cuslbl As Label
    Friend WithEvents cashlbl As Label
    Friend WithEvents prodlbl As Label
    Friend WithEvents qtylbl As Label
    Friend WithEvents pricelbl As Label
    Friend WithEvents priceslbl As Label
    Friend WithEvents tamountlbl As Label
    Friend WithEvents total As Label
    Friend WithEvents receiptnotxt As TextBox
    Friend WithEvents cbcust As ComboBox
    Friend WithEvents cbcash As ComboBox
    Friend WithEvents cbprod As ComboBox
    Friend WithEvents qtynum As NumericUpDown
    Friend WithEvents savebtn As Button
    Friend WithEvents clearbtn As Button
    Friend WithEvents printbtn As Button
    Friend WithEvents addbtn As Button
    Friend WithEvents dgvitems As DataGridView
    Friend WithEvents dtp As DateTimePicker
    Friend WithEvents ItemNo As DataGridViewTextBoxColumn
    Friend WithEvents productid As DataGridViewTextBoxColumn
    Friend WithEvents productname As DataGridViewTextBoxColumn
    Friend WithEvents qty As DataGridViewTextBoxColumn
    Friend WithEvents unitprice As DataGridViewTextBoxColumn
    Friend WithEvents linetotal As DataGridViewTextBoxColumn

End Class
