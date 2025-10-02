Imports System.Drawing.Drawing2D
Imports Microsoft.Data.SqlClient
Imports Windows.Win32.System

Public Class MainForm
    Dim connectionstring As String = "Data source=DESKTOP-1C50HLQ\SQLEXPRESS;Initial Catalog=quanlithuvien;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"
    Private conn As New SqlConnection(connectionstring)
    Public Sub LoadData(sql As String, dgv As DataGridView)
        Dim adapter As New SqlDataAdapter(sql, conn)
        Dim table As New DataTable()

        Try
            conn.Open()
            adapter.Fill(table)
            dgv.DataSource = table
        Catch ex As Exception
            MessageBox.Show("loi: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private currenttable As String = ""
    Private Sub btnSach_Click(sender As Object, e As EventArgs) Handles btnSach.Click
        LoadData("SELECT * FROM Sach", dgvBang)
        currenttable = "Sach"
        txt5.Visible = True
        txt6.Visible = True
        lbl1.Text = "Mã Sách"
        lbl2.Text = "Tên Sách"
        lbl3.Text = "Tác Giả"
        lbl4.Text = "Thể Loại"
        lbl5.Text = "Năm Xuất Bản"
        lbl6.Text = "Số Lượng"
        lbl5.Visible = True
        lbl6.Visible = True
        For Each txt In {txt1, txt2, txt3, txt4, txt5, txt6}
            txt.Clear()
        Next
        txt1.Focus()
    End Sub
    Private Sub btnDocGia_Click(sender As Object, e As EventArgs) Handles btnDocGia.Click
        LoadData("SELECT * FROM DocGia", dgvBang)
        currenttable = "DocGia"
        txt5.Visible = True
        txt6.Visible = False
        lbl1.Text = "Mã Độc Giả"
        lbl2.Text = "Họ Tên"
        lbl3.Text = "Ngày Sinh"
        lbl4.Text = "Địa Chỉ"
        lbl5.Text = "SĐT"
        lbl5.Visible = True
        lbl6.Visible = False
        For Each txt In {txt1, txt2, txt3, txt4, txt5}
            txt.Clear()
        Next
        txt1.Focus()
    End Sub
    Private Sub btnPhieuMuon_Click(sender As Object, e As EventArgs) Handles btnPhieuMuon.Click
        LoadData("SELECT * FROM Phieumuon", dgvBang)
        currenttable = "Phieumuon"
        txt5.Visible = False
        txt6.Visible = False
        lbl1.Text = "Mã Phiếu Mượn"
        lbl2.Text = "Mã Độc Giả"
        lbl3.Text = "Ngày Mượn"
        lbl4.Text = "Ngày Phải Trả"
        lbl5.Visible = False
        lbl6.Visible = False
        For Each txt In {txt1, txt2, txt3, txt4}
            txt.Clear()
        Next
        txt1.Focus()
    End Sub
    Private Sub btnChitietmuon_Click(sender As Object, e As EventArgs) Handles btnChitietmuon.Click
        LoadData("SELECT * FROM Chitietmuon", dgvBang)
        currenttable = "Chitietmuon"
        txt5.Visible = True
        txt6.Visible = False
        lbl1.Text = "Mã Phiếu Mượn"
        lbl2.Text = "Mã Sách"
        lbl3.Text = "Tên Sách"
        lbl4.Text = "Số Lượng"
        lbl5.Text = "Ngày Trả"
        lbl5.Visible = True
        lbl6.Visible = False
        For Each txt In {txt1, txt2, txt3, txt4, txt5}
            txt.Clear()
        Next
        txt1.Focus()
    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim cmd As New SqlCommand()
        cmd.Connection = conn
        If currenttable = "Sach" Then
            cmd.CommandText = "Insert Into Sach(MaSach, TenSach, TacGia, TheLoai, Namxuatban, SoLuong) Values (@MaSach, @TenSach, @TacGia, @TheLoai, @Namxuatban, @SoLuong)"
            cmd.Parameters.AddWithValue("@MaSach", txt1.Text)
            cmd.Parameters.AddWithValue("@TenSach", txt2.Text)
            cmd.Parameters.AddWithValue("@TacGia", txt3.Text)
            cmd.Parameters.AddWithValue("@TheLoai", txt4.Text)
            cmd.Parameters.AddWithValue("@Namxuatban", txt5.Text)
            cmd.Parameters.AddWithValue("@SoLuong", txt6.Text)
        ElseIf currenttable = "DocGia" Then
            cmd.CommandText = "Insert Into DocGia(MaDocGia, HoTen, NgaySinh, Diachi, SDT) Values (@MaDocGia, @HoTen, @NgaySinh, @Diachi, @SDT)"
            cmd.Parameters.AddWithValue("@MaDocGia", txt1.Text)
            cmd.Parameters.AddWithValue("@HoTen", txt2.Text)
            cmd.Parameters.AddWithValue("@NgaySinh", txt3.Text)
            cmd.Parameters.AddWithValue("@Diachi", txt4.Text)
            cmd.Parameters.AddWithValue("@SDT", txt5.Text)
        ElseIf currenttable = "Phieumuon" Then
            cmd.CommandText = "Insert Into Phieumuon(MaPhieuMuon, MaDocGia, Ngaymuon, Ngayphaitra) Values (@MaPhieuMuon, @MaDocGia, @Ngaymuon, @Ngayphaitra)"
            cmd.Parameters.AddWithValue("@MaPhieuMuon", txt1.Text)
            cmd.Parameters.AddWithValue("@MaDocGia", txt2.Text)
            cmd.Parameters.AddWithValue("@Ngaymuon", txt3.Text)
            cmd.Parameters.AddWithValue("@Ngayphaitra", txt4.Text)
        ElseIf currenttable = "Chitietmuon" Then
            cmd.CommandText = "Insert Into Chitietmuon(MaPhieuMuon, MaSach, TenSach, SoLuong, Ngaytra) Values (@MaPhieuMuon, @MaSach, @TenSach, @SoLuong, @Ngaytra)"
            cmd.Parameters.AddWithValue("@MaPhieuMuon", txt1.Text)
            cmd.Parameters.AddWithValue("@MaSach", txt2.Text)
            cmd.Parameters.AddWithValue("@TenSach", txt3.Text)
            cmd.Parameters.AddWithValue("@SoLuong", txt4.Text)
            cmd.Parameters.AddWithValue("@Ngaytra", txt5.Text)
        End If
        Try
            conn.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Thêm thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
        LoadData("Select * From " & currenttable, dgvBang)
    End Sub

    Private Sub btnFix_Click(sender As Object, e As EventArgs) Handles btnFix.Click
        Dim cmd As New SqlCommand()
        cmd.Connection = conn
        If currenttable = "Sach" Then
            cmd.CommandText = "Update Sach Set TenSach=@TenSach, TacGia=@TacGia, TheLoai=@TheLoai, Namxuatban=@Namxuatban, SoLuong=@SoLuong Where MaSach=@MaSach"
            cmd.Parameters.AddWithValue("@MaSach", txt1.Text)
            cmd.Parameters.AddWithValue("@TenSach", txt2.Text)
            cmd.Parameters.AddWithValue("@TacGia", txt3.Text)
            cmd.Parameters.AddWithValue("@TheLoai", txt4.Text)
            cmd.Parameters.AddWithValue("@Namxuatban", txt5.Text)
            cmd.Parameters.AddWithValue("@SoLuong", txt6.Text)
        ElseIf currenttable = "DocGia" Then
            cmd.CommandText = "Update DocGia Set HoTen=@HoTen, NgaySinh=@NgaySinh, Diachi=@Diachi, SDT=@SDT Where @MaDocGia=MaDocGia"
            cmd.Parameters.AddWithValue("@MaDocGia", txt1.Text)
            cmd.Parameters.AddWithValue("@HoTen", txt2.Text)
            cmd.Parameters.AddWithValue("@NgaySinh", txt3.Text)
            cmd.Parameters.AddWithValue("@Diachi", txt4.Text)
            cmd.Parameters.AddWithValue("@SDT", txt5.Text)
        ElseIf currenttable = "Phieumuon" Then
            cmd.CommandText = "Update Phieumuon Set MaDocGia=@MaDocGia, Ngaymuon=@Ngaymuon, Ngayphaitra=@Ngayphaitra Where MaPhieuMuon=@MaPhieuMuon"
            cmd.Parameters.AddWithValue("@MaPhieuMuon", txt1.Text)
            cmd.Parameters.AddWithValue("@MaDocGia", txt2.Text)
            cmd.Parameters.AddWithValue("@Ngaymuon", txt3.Text)
            cmd.Parameters.AddWithValue("@Ngayphaitra", txt4.Text)
        ElseIf currenttable = "Chitietmuon" Then
            cmd.CommandText = "Update Chitietmuon Set MaPhieuMuon=@MaPhieuMuon, MaSach=@MaSach, TenSach=@TenSach, SoLuong=@SoLuong, Ngaytra=@Ngaytra"
            cmd.Parameters.AddWithValue("@MaPhieuMuon", txt1.Text)
            cmd.Parameters.AddWithValue("@MaSach", txt2.Text)
            cmd.Parameters.AddWithValue("@TenSach", txt3.Text)
            cmd.Parameters.AddWithValue("@SoLuong", txt4.Text)
            cmd.Parameters.AddWithValue("@Ngaytra", txt5.Text)
        End If
        Try
            conn.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Sửa thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
        LoadData("Select * From " & currenttable, dgvBang)
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim cmd As New SqlCommand
        cmd.Connection = conn
        If currenttable = "Sach" Then
            cmd.CommandText = "Delete From Sach Where MaSach=@MaSach"
            cmd.Parameters.AddWithValue("@MaSach", txt1.Text)
        ElseIf currenttable = "DocGia" Then
            cmd.CommandText = "Delete From DocGia Where MaDocGia=@MaDocGia"
            cmd.Parameters.AddWithValue("@MaDocGia", txt1.Text)
        ElseIf currenttable = "Phieumuon" Then
            cmd.CommandText = "Delete From Phieumuon Where MaPhieuMuon=@MaPhieuMuon"
            cmd.Parameters.AddWithValue("@MaPhieuMuon", txt1.Text)
        ElseIf currenttable = "Chitietmuon" Then
            cmd.CommandText = "Delete From Chitietmuon Where MaPhieuMuon=@MaPhieuMuon"
            cmd.Parameters.AddWithValue("@MaPhieuMuon", txt1.Text)
        End If
        Try
            conn.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Xóa thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
        LoadData("Select * From " & currenttable, dgvBang)
    End Sub
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim radius1 As Integer = 30
        Dim path1 As New GraphicsPath()
        path1.StartFigure()
        path1.AddArc(0, 0, radius1, radius1, 180, 90)
        path1.AddArc(pnlSidebar.Width - radius1, 0, radius1, radius1, 270, 90)
        path1.AddArc(pnlSidebar.Width - radius1, pnlSidebar.Height - radius1, radius1, radius1, 0, 90)
        path1.AddArc(0, pnlSidebar.Height - radius1, radius1, radius1, 90, 90)
        path1.CloseFigure()
        pnlSidebar.Region = New Region(path1)
        pnlSidebar.BackColor = Color.FromArgb(200, Color.White)

        Dim radius2 As Integer = 30
        Dim path2 As New GraphicsPath()
        path2.StartFigure()
        path2.AddArc(0, 0, radius2, radius2, 180, 90)
        path2.AddArc(pnlAdd.Width - radius2, 0, radius2, radius2, 270, 90)
        path2.AddArc(pnlAdd.Width - radius2, pnlAdd.Height - radius2, radius2, radius2, 0, 90)
        path2.AddArc(0, pnlAdd.Height - radius2, radius2, radius2, 90, 90)
        path2.CloseFigure()
        pnlAdd.Region = New Region(path2)
        pnlAdd.BackColor = Color.FromArgb(200, Color.White)

        Dim radius3 As Integer = 30
        Dim path3 As New GraphicsPath()
        path3.StartFigure()
        path3.AddArc(0, 0, radius3, radius3, 180, 90)
        path3.AddArc(pnlHeader.Width - radius3, 0, radius3, radius3, 270, 90)
        path3.AddArc(pnlHeader.Width - radius3, pnlHeader.Height - radius3, radius3, radius3, 0, 90)
        path3.AddArc(0, pnlHeader.Height - radius3, radius3, radius3, 90, 90)
        path3.CloseFigure()
        pnlHeader.Region = New Region(path3)
        pnlHeader.BackColor = Color.FromArgb(200, Color.White)

        Dim r1 As Integer = 20
        Dim p1 As New GraphicsPath()
        p1.StartFigure()
        p1.AddArc(0, 0, r1, r1, 180, 90)
        p1.AddArc(btnSach.Width - r1, 0, r1, r1, 270, 90)
        p1.AddArc(btnSach.Width - r1, btnSach.Height - r1, r1, r1, 0, 90)
        p1.AddArc(0, btnSach.Height - r1, r1, r1, 90, 90)
        p1.CloseFigure()
        btnSach.Region = New Region(p1)
        btnSach.BackColor = Color.FromArgb(200, 255, 192, 203)

        Dim r2 As Integer = 20
        Dim p2 As New GraphicsPath()
        p2.StartFigure()
        p2.AddArc(0, 0, r2, r2, 180, 90)
        p2.AddArc(btnDocGia.Width - r2, 0, r2, r2, 270, 90)
        p2.AddArc(btnDocGia.Width - r2, btnDocGia.Height - r2, r2, r2, 0, 90)
        p2.AddArc(0, btnDocGia.Height - r2, r2, r2, 90, 90)
        p2.CloseFigure()
        btnDocGia.Region = New Region(p2)
        btnDocGia.BackColor = Color.FromArgb(200, 255, 192, 203)

        Dim r3 As Integer = 20
        Dim p3 As New GraphicsPath()
        p3.StartFigure()
        p3.AddArc(0, 0, r3, r3, 180, 90)
        p3.AddArc(btnPhieuMuon.Width - r3, 0, r3, r3, 270, 90)
        p3.AddArc(btnPhieuMuon.Width - r3, btnPhieuMuon.Height - r3, r3, r3, 0, 90)
        p3.AddArc(0, btnPhieuMuon.Height - r3, r3, r3, 90, 90)
        p3.CloseFigure()
        btnPhieuMuon.Region = New Region(p3)
        btnPhieuMuon.BackColor = Color.FromArgb(200, 255, 192, 203)

        Dim r4 As Integer = 20
        Dim p4 As New GraphicsPath()
        p4.StartFigure()
        p4.AddArc(0, 0, r4, r4, 180, 90)
        p4.AddArc(btnAdd.Width - r4, 0, r4, r4, 270, 90)
        p4.AddArc(btnAdd.Width - r4, btnAdd.Height - r4, r4, r4, 0, 90)
        p4.AddArc(0, btnAdd.Height - r4, r4, r4, 90, 90)
        p4.CloseFigure()
        btnAdd.Region = New Region(p4)
        btnAdd.BackColor = Color.FromArgb(200, 255, 192, 203)

        Dim r5 As Integer = 20
        Dim p5 As New GraphicsPath()
        p5.StartFigure()
        p5.AddArc(0, 0, r5, r5, 180, 90)
        p5.AddArc(btnFix.Width - r5, 0, r5, r5, 270, 90)
        p5.AddArc(btnFix.Width - r5, btnFix.Height - r5, r5, r5, 0, 90)
        p5.AddArc(0, btnFix.Height - r5, r5, r5, 90, 90)
        p5.CloseFigure()
        btnFix.Region = New Region(p5)
        btnFix.BackColor = Color.FromArgb(200, 255, 192, 203)

        Dim r6 As Integer = 20
        Dim p6 As New GraphicsPath()
        p6.StartFigure()
        p6.AddArc(0, 0, r6, r6, 180, 90)
        p6.AddArc(btnDelete.Width - r6, 0, r6, r6, 270, 90)
        p6.AddArc(btnDelete.Width - r6, btnDelete.Height - r6, r6, r6, 0, 90)
        p6.AddArc(0, btnDelete.Height - r6, r6, r6, 90, 90)
        p6.CloseFigure()
        btnDelete.Region = New Region(p6)
        btnDelete.BackColor = Color.FromArgb(200, 255, 192, 203)

        Dim r7 As Integer = 20
        Dim p7 As New GraphicsPath()
        p7.StartFigure()
        p7.AddArc(0, 0, r7, r7, 180, 90)
        p7.AddArc(btnChitietmuon.Width - r7, 0, r7, r7, 270, 90)
        p7.AddArc(btnChitietmuon.Width - r7, btnChitietmuon.Height - r7, r7, r7, 0, 90)
        p7.AddArc(0, btnChitietmuon.Height - r7, r7, r7, 90, 90)
        p7.CloseFigure()
        btnChitietmuon.Region = New Region(p7)
        btnChitietmuon.BackColor = Color.FromArgb(200, 255, 192, 203)
    End Sub
End Class