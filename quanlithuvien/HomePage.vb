Imports System.Drawing.Drawing2D
Public Class HomePage
    Private isLoggedIn As Boolean = False
    Private Sub btnAction_Click(sender As Object, e As EventArgs) Handles btnAction.Click
        If Not isLoggedIn Then
            Dim f As New Login()
            If f.ShowDialog() = DialogResult.OK Then
                isLoggedIn = True
                btnAction.Text = "Vao he thong"
            End If
        Else
            Dim main As New MainForm()
            main.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub HomePage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim radius As Integer = 30
        Dim path As New GraphicsPath()

        path.StartFigure()
        path.AddArc(New Rectangle(0, 0, radius, radius), 180, 90)
        path.AddArc(New Rectangle(pnlContainer.Width - radius, 0, radius, radius), 270, 90)
        path.AddArc(New Rectangle(pnlContainer.Width - radius, pnlContainer.Height - radius, radius, radius), 0, 90)
        path.AddArc(New Rectangle(0, pnlContainer.Height - radius, radius, radius), 90, 90)
        path.CloseFigure()

        pnlContainer.Region = New Region(path)
        pnlContainer.BackColor = Color.FromArgb(200, Color.White)

        Dim radiusBtn As Integer = 20
        Dim btnPath As New GraphicsPath()
        btnPath.StartFigure()
        btnPath.AddArc(New Rectangle(0, 0, radiusBtn, radiusBtn), 180, 90)
        btnPath.AddArc(New Rectangle(btnAction.Width - radiusBtn, 0, radiusBtn, radiusBtn), 270, 90)
        btnPath.AddArc(New Rectangle(btnAction.Width - radiusBtn, btnAction.Height - radiusBtn, radiusBtn, radiusBtn), 0, 90)
        btnPath.AddArc(New Rectangle(0, btnAction.Height - radiusBtn, radiusBtn, radiusBtn), 90, 90)
        btnPath.CloseFigure()
        btnAction.Region = New Region(btnPath)

        btnAction.BackColor = Color.FromArgb(200, 255, 192, 203)
        btnAction.FlatStyle = FlatStyle.Flat
        btnAction.FlatAppearance.BorderSize = 0
        btnAction.ForeColor = Color.Black
        btnAction.Text = "Dang Nhap"
    End Sub

End Class