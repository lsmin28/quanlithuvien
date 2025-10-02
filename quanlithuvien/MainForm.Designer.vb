<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        pnlHeader = New Panel()
        Label2 = New Label()
        lblSlogan = New Label()
        btnDelete = New Button()
        btnFix = New Button()
        btnAdd = New Button()
        Panel2 = New Panel()
        dgvBang = New DataGridView()
        pnlSidebar = New Panel()
        btnPhieuMuon = New Button()
        btnDocGia = New Button()
        btnSach = New Button()
        txt1 = New TextBox()
        txt2 = New TextBox()
        txt3 = New TextBox()
        txt4 = New TextBox()
        txt5 = New TextBox()
        txt6 = New TextBox()
        pnlAdd = New Panel()
        Label1 = New Label()
        lbl6 = New Label()
        lbl5 = New Label()
        lbl4 = New Label()
        lbl3 = New Label()
        lbl2 = New Label()
        lbl1 = New Label()
        btnChitietmuon = New Button()
        pnlHeader.SuspendLayout()
        Panel2.SuspendLayout()
        CType(dgvBang, ComponentModel.ISupportInitialize).BeginInit()
        pnlSidebar.SuspendLayout()
        pnlAdd.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.Transparent
        pnlHeader.Controls.Add(Label2)
        pnlHeader.Controls.Add(lblSlogan)
        pnlHeader.Location = New Point(261, 128)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1373, 130)
        pnlHeader.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Blackadder ITC", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.LightCoral
        Label2.Location = New Point(411, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(551, 63)
        Label2.TabIndex = 2
        Label2.Text = "He Thong Quan Li Thu Vien" & vbCrLf
        ' 
        ' lblSlogan
        ' 
        lblSlogan.AutoSize = True
        lblSlogan.BackColor = Color.Transparent
        lblSlogan.Font = New Font("Blackadder ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSlogan.ForeColor = Color.LightCoral
        lblSlogan.Location = New Point(467, 83)
        lblSlogan.Name = "lblSlogan"
        lblSlogan.Size = New Size(433, 31)
        lblSlogan.TabIndex = 3
        lblSlogan.Text = "-Noi tam hon tim thay anh sang qua trang sach-" & vbCrLf
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.LightCoral
        btnDelete.FlatAppearance.BorderSize = 0
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDelete.Location = New Point(1499, 909)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(161, 57)
        btnDelete.TabIndex = 3
        btnDelete.Text = "Xóa"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnFix
        ' 
        btnFix.BackColor = Color.LightCoral
        btnFix.FlatAppearance.BorderSize = 0
        btnFix.FlatStyle = FlatStyle.Flat
        btnFix.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFix.Location = New Point(1313, 909)
        btnFix.Name = "btnFix"
        btnFix.Size = New Size(161, 57)
        btnFix.TabIndex = 2
        btnFix.Text = "Sửa"
        btnFix.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.LightCoral
        btnAdd.FlatAppearance.BorderSize = 0
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAdd.Location = New Point(1121, 909)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(161, 57)
        btnAdd.TabIndex = 1
        btnAdd.Text = "Thêm"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Transparent
        Panel2.Controls.Add(dgvBang)
        Panel2.Location = New Point(468, 297)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(909, 592)
        Panel2.TabIndex = 0
        ' 
        ' dgvBang
        ' 
        dgvBang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBang.Dock = DockStyle.Left
        dgvBang.Location = New Point(0, 0)
        dgvBang.Name = "dgvBang"
        dgvBang.Size = New Size(909, 592)
        dgvBang.TabIndex = 0
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.Transparent
        pnlSidebar.Controls.Add(btnChitietmuon)
        pnlSidebar.Controls.Add(btnPhieuMuon)
        pnlSidebar.Controls.Add(btnDocGia)
        pnlSidebar.Controls.Add(btnSach)
        pnlSidebar.Location = New Point(259, 297)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(200, 592)
        pnlSidebar.TabIndex = 0
        ' 
        ' btnPhieuMuon
        ' 
        btnPhieuMuon.BackColor = Color.LightCoral
        btnPhieuMuon.FlatAppearance.BorderSize = 0
        btnPhieuMuon.FlatStyle = FlatStyle.Flat
        btnPhieuMuon.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPhieuMuon.Location = New Point(22, 331)
        btnPhieuMuon.Name = "btnPhieuMuon"
        btnPhieuMuon.Size = New Size(159, 65)
        btnPhieuMuon.TabIndex = 7
        btnPhieuMuon.Text = "Phiếu Mượn"
        btnPhieuMuon.UseVisualStyleBackColor = False
        ' 
        ' btnDocGia
        ' 
        btnDocGia.BackColor = Color.LightCoral
        btnDocGia.FlatAppearance.BorderSize = 0
        btnDocGia.FlatStyle = FlatStyle.Flat
        btnDocGia.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDocGia.Location = New Point(22, 177)
        btnDocGia.Name = "btnDocGia"
        btnDocGia.Size = New Size(159, 65)
        btnDocGia.TabIndex = 6
        btnDocGia.Text = "Độc Giả"
        btnDocGia.UseVisualStyleBackColor = False
        ' 
        ' btnSach
        ' 
        btnSach.BackColor = Color.LightCoral
        btnSach.FlatAppearance.BorderSize = 0
        btnSach.FlatStyle = FlatStyle.Flat
        btnSach.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSach.Location = New Point(22, 38)
        btnSach.Name = "btnSach"
        btnSach.Size = New Size(159, 65)
        btnSach.TabIndex = 5
        btnSach.Text = "Sách"
        btnSach.UseVisualStyleBackColor = False
        ' 
        ' txt1
        ' 
        txt1.Location = New Point(164, 61)
        txt1.Multiline = True
        txt1.Name = "txt1"
        txt1.Size = New Size(114, 38)
        txt1.TabIndex = 1
        ' 
        ' txt2
        ' 
        txt2.Location = New Point(164, 155)
        txt2.Multiline = True
        txt2.Name = "txt2"
        txt2.Size = New Size(114, 38)
        txt2.TabIndex = 2
        ' 
        ' txt3
        ' 
        txt3.Location = New Point(167, 248)
        txt3.Multiline = True
        txt3.Name = "txt3"
        txt3.Size = New Size(114, 38)
        txt3.TabIndex = 3
        ' 
        ' txt4
        ' 
        txt4.Location = New Point(167, 345)
        txt4.Multiline = True
        txt4.Name = "txt4"
        txt4.Size = New Size(111, 38)
        txt4.TabIndex = 4
        ' 
        ' txt5
        ' 
        txt5.Location = New Point(167, 431)
        txt5.Multiline = True
        txt5.Name = "txt5"
        txt5.Size = New Size(111, 38)
        txt5.TabIndex = 5
        ' 
        ' txt6
        ' 
        txt6.Location = New Point(167, 525)
        txt6.Multiline = True
        txt6.Name = "txt6"
        txt6.Size = New Size(111, 38)
        txt6.TabIndex = 6
        ' 
        ' pnlAdd
        ' 
        pnlAdd.BackColor = Color.Transparent
        pnlAdd.Controls.Add(Label1)
        pnlAdd.Controls.Add(lbl6)
        pnlAdd.Controls.Add(lbl5)
        pnlAdd.Controls.Add(lbl4)
        pnlAdd.Controls.Add(lbl3)
        pnlAdd.Controls.Add(lbl2)
        pnlAdd.Controls.Add(lbl1)
        pnlAdd.Controls.Add(txt4)
        pnlAdd.Controls.Add(txt3)
        pnlAdd.Controls.Add(txt6)
        pnlAdd.Controls.Add(txt2)
        pnlAdd.Controls.Add(txt5)
        pnlAdd.Controls.Add(txt1)
        pnlAdd.Location = New Point(1382, 297)
        pnlAdd.Name = "pnlAdd"
        pnlAdd.Size = New Size(316, 592)
        pnlAdd.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(109, 2)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 21)
        Label1.TabIndex = 13
        Label1.Text = "Chức Năng"
        ' 
        ' lbl6
        ' 
        lbl6.AutoSize = True
        lbl6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl6.Location = New Point(21, 523)
        lbl6.Name = "lbl6"
        lbl6.Size = New Size(82, 21)
        lbl6.TabIndex = 12
        lbl6.Text = "Số Lượng"
        ' 
        ' lbl5
        ' 
        lbl5.AutoSize = True
        lbl5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl5.Location = New Point(21, 431)
        lbl5.Name = "lbl5"
        lbl5.Size = New Size(119, 21)
        lbl5.TabIndex = 11
        lbl5.Text = "Năm Xuất Bản"
        ' 
        ' lbl4
        ' 
        lbl4.AutoSize = True
        lbl4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl4.Location = New Point(21, 343)
        lbl4.Name = "lbl4"
        lbl4.Size = New Size(74, 21)
        lbl4.TabIndex = 10
        lbl4.Text = "Thể Loại"
        ' 
        ' lbl3
        ' 
        lbl3.AutoSize = True
        lbl3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl3.Location = New Point(21, 248)
        lbl3.Name = "lbl3"
        lbl3.Size = New Size(64, 21)
        lbl3.TabIndex = 9
        lbl3.Text = "Tác Giả"
        ' 
        ' lbl2
        ' 
        lbl2.AutoSize = True
        lbl2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl2.Location = New Point(21, 155)
        lbl2.Name = "lbl2"
        lbl2.Size = New Size(77, 21)
        lbl2.TabIndex = 8
        lbl2.Text = "Tên Sách"
        ' 
        ' lbl1
        ' 
        lbl1.AutoSize = True
        lbl1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl1.Location = New Point(21, 61)
        lbl1.Name = "lbl1"
        lbl1.Size = New Size(74, 21)
        lbl1.TabIndex = 7
        lbl1.Text = "Mã Sách"
        ' 
        ' btnChitietmuon
        ' 
        btnChitietmuon.BackColor = Color.LightCoral
        btnChitietmuon.FlatAppearance.BorderSize = 0
        btnChitietmuon.FlatStyle = FlatStyle.Flat
        btnChitietmuon.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnChitietmuon.Location = New Point(22, 479)
        btnChitietmuon.Name = "btnChitietmuon"
        btnChitietmuon.Size = New Size(159, 65)
        btnChitietmuon.TabIndex = 8
        btnChitietmuon.Text = "Chi Tiết Mượn"
        btnChitietmuon.UseVisualStyleBackColor = False
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1904, 1041)
        Controls.Add(btnDelete)
        Controls.Add(pnlAdd)
        Controls.Add(btnFix)
        Controls.Add(Panel2)
        Controls.Add(btnAdd)
        Controls.Add(pnlSidebar)
        Controls.Add(pnlHeader)
        Name = "MainForm"
        Text = "MainForm"
        WindowState = FormWindowState.Maximized
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        Panel2.ResumeLayout(False)
        CType(dgvBang, ComponentModel.ISupportInitialize).EndInit()
        pnlSidebar.ResumeLayout(False)
        pnlAdd.ResumeLayout(False)
        pnlAdd.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnFix As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnPhieuMuon As Button
    Friend WithEvents btnDocGia As Button
    Friend WithEvents btnSach As Button
    Friend WithEvents dgvBang As DataGridView
    Friend WithEvents txt3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents txt1 As TextBox
    Friend WithEvents txt2 As TextBox
    Friend WithEvents txt4 As TextBox
    Friend WithEvents txt5 As TextBox
    Friend WithEvents txt6 As TextBox
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents lbl6 As Label
    Friend WithEvents lbl5 As Label
    Friend WithEvents lbl4 As Label
    Friend WithEvents lbl3 As Label
    Friend WithEvents lbl2 As Label
    Friend WithEvents lbl1 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblSlogan As Label
    Friend WithEvents btnChitietmuon As Button
End Class
