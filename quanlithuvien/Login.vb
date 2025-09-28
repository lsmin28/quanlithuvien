Imports System.Drawing.Drawing2D

Public Class Login

    Private Sub Login_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        txtUsername.Select()
        txtPassword.Text = "Password"
        txtPassword.ForeColor = Color.DarkGray
    End Sub
    Private Sub txtUsername_GotFocus(sender As Object, e As EventArgs) Handles txtUsername.GotFocus
        If txtUsername.Text = "Username" Then
            txtUsername.Text = ""
            txtUsername.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtUsername_LostFocus(sender As Object, e As EventArgs) Handles txtUsername.LostFocus
        If txtUsername.Text = "" Then
            txtUsername.Text = "Username"
            txtUsername.ForeColor = Color.DarkGray
        End If
    End Sub

    Private Sub txtPassword_GotFocus(sender As Object, e As EventArgs) Handles txtPassword.GotFocus
        If txtPassword.Text = "Password" Then
            txtPassword.Text = ""
            txtPassword.PasswordChar = "●"
            txtPassword.ForeColor = Color.Black

        End If
    End Sub

    Private Sub txtPassword_LostFocus(sender As Object, e As EventArgs) Handles txtPassword.LostFocus
        If txtPassword.Text = "" Then
            txtPassword.Text = "Password"
            txtPassword.ForeColor = Color.DarkGray
        End If
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        txtPassword.PasswordChar = ControlChars.NullChar
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "La Dịch" And txtPassword.Text = "tothanhnhi0105" Then
            Me.DialogResult = DialogResult.OK
            lblWrong.Visible = False
        Else
            txtUsername.Clear()
            txtPassword.Clear()
            txtUsername.Focus()
            lblWrong.Visible = True
        End If
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles pnlLogin.Paint
        Dim radius1 As Integer = 30
        Dim path1 As New GraphicsPath()
        path1.StartFigure()
        path1.AddArc(0, 0, radius1, radius1, 180, 90)
        path1.AddArc(pnlLogin.Width - radius1, 0, radius1, radius1, 270, 90)
        path1.AddArc(pnlLogin.Width - radius1, pnlLogin.Height - radius1, radius1, radius1, 0, 90)
        path1.AddArc(0, pnlLogin.Height - radius1, radius1, radius1, 90, 90)
        path1.CloseFigure()
        pnlLogin.Region = New Region(path1)
        pnlLogin.BackColor = Color.FromArgb(200, Color.White)

        Dim r1 As Integer = 20
        Dim p1 As New GraphicsPath()
        p1.StartFigure()
        p1.AddArc(0, 0, r1, r1, 180, 90)
        p1.AddArc(btnLogin.Width - r1, 0, r1, r1, 270, 90)
        p1.AddArc(btnLogin.Width - r1, btnLogin.Height - r1, r1, r1, 0, 90)
        p1.AddArc(0, btnLogin.Height - r1, r1, r1, 90, 90)
        p1.CloseFigure()
        btnLogin.Region = New Region(p1)
        btnLogin.BackColor = Color.FromArgb(200, 255, 192, 203)
        btnLogin.FlatAppearance.BorderSize = 0

        Dim r2 As Integer = 20
        Dim p2 As New GraphicsPath()
        p2.StartFigure()
        p2.AddArc(0, 0, r2, r2, 180, 90)
        p2.AddArc(btnCancel.Width - r2, 0, r2, r2, 270, 90)
        p2.AddArc(btnCancel.Width - r2, btnCancel.Height - r2, r2, r2, 0, 90)
        p2.AddArc(0, btnCancel.Height - r2, r2, r2, 90, 90)
        p2.CloseFigure()
        btnCancel.Region = New Region(p2)
        btnCancel.BackColor = Color.White
    End Sub
End Class
