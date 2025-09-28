<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Label1 = New Label()
        btnLogin = New Button()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnShow = New Button()
        lblWrong = New Label()
        pnlLogin = New Panel()
        btnCancel = New Button()
        pnlLogin.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label1.Location = New Point(74, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(232, 50)
        Label1.TabIndex = 1
        Label1.Text = "ĐĂNG NHẬP HỆ THỐNG" & vbCrLf & "            THƯ VIỆN" & vbCrLf
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.LightCoral
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnLogin.Location = New Point(51, 245)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(119, 40)
        btnLogin.TabIndex = 5
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 12F)
        txtUsername.Location = New Point(51, 134)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(271, 29)
        txtUsername.TabIndex = 7
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 12F)
        txtPassword.Location = New Point(51, 185)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(271, 29)
        txtPassword.TabIndex = 8
        ' 
        ' btnShow
        ' 
        btnShow.BackColor = Color.White
        btnShow.FlatAppearance.BorderColor = Color.White
        btnShow.FlatStyle = FlatStyle.Flat
        btnShow.Location = New Point(275, 186)
        btnShow.Name = "btnShow"
        btnShow.Size = New Size(46, 27)
        btnShow.TabIndex = 9
        btnShow.Text = "Show"
        btnShow.UseVisualStyleBackColor = False
        ' 
        ' lblWrong
        ' 
        lblWrong.AutoSize = True
        lblWrong.BackColor = Color.Transparent
        lblWrong.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblWrong.ForeColor = Color.Red
        lblWrong.Location = New Point(90, 317)
        lblWrong.Name = "lblWrong"
        lblWrong.Size = New Size(199, 30)
        lblWrong.TabIndex = 10
        lblWrong.Text = "SAI TÀI KHOẢN HOẶC MẬT KHẨU!" & vbCrLf & "            VUI LÒNG NHẬP LẠI!"
        lblWrong.Visible = False
        ' 
        ' pnlLogin
        ' 
        pnlLogin.BackColor = Color.Transparent
        pnlLogin.BackgroundImageLayout = ImageLayout.None
        pnlLogin.Controls.Add(Label1)
        pnlLogin.Controls.Add(lblWrong)
        pnlLogin.Controls.Add(txtUsername)
        pnlLogin.Controls.Add(btnCancel)
        pnlLogin.Controls.Add(btnShow)
        pnlLogin.Controls.Add(btnLogin)
        pnlLogin.Controls.Add(txtPassword)
        pnlLogin.Location = New Point(70, 43)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(369, 396)
        pnlLogin.TabIndex = 11
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.White
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnCancel.Location = New Point(203, 245)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(119, 40)
        btnCancel.TabIndex = 6
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' Login
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(244), CByte(247))
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(491, 512)
        Controls.Add(pnlLogin)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "Login"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents btnLogin As Button
    Friend WithEvents txtPassword As TextBox
    Private WithEvents txtUsername As TextBox
    Friend WithEvents btnShow As Button
    Friend WithEvents lblWrong As Label
    Friend WithEvents pnlLogin As Panel
    Friend WithEvents btnCancel As Button

End Class
