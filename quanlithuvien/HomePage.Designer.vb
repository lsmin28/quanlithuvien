<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HomePage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HomePage))
        Label1 = New Label()
        lblSlogan = New Label()
        btnAction = New Button()
        pnlContainer = New Panel()
        pnlContainer.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Blackadder ITC", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.LightCoral
        Label1.Location = New Point(22, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(551, 63)
        Label1.TabIndex = 0
        Label1.Text = "He Thong Quan Li Thu Vien" & vbCrLf
        ' 
        ' lblSlogan
        ' 
        lblSlogan.AutoSize = True
        lblSlogan.BackColor = Color.Transparent
        lblSlogan.Font = New Font("Blackadder ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSlogan.ForeColor = Color.LightCoral
        lblSlogan.Location = New Point(78, 86)
        lblSlogan.Name = "lblSlogan"
        lblSlogan.Size = New Size(433, 31)
        lblSlogan.TabIndex = 1
        lblSlogan.Text = "-Noi tam hon tim thay anh sang qua trang sach-" & vbCrLf
        ' 
        ' btnAction
        ' 
        btnAction.FlatStyle = FlatStyle.Flat
        btnAction.Font = New Font("Blackadder ITC", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAction.ForeColor = Color.Transparent
        btnAction.Location = New Point(195, 307)
        btnAction.Name = "btnAction"
        btnAction.Size = New Size(239, 131)
        btnAction.TabIndex = 2
        btnAction.Text = "Dang Nhap"
        btnAction.UseVisualStyleBackColor = True
        ' 
        ' pnlContainer
        ' 
        pnlContainer.BackColor = Color.Transparent
        pnlContainer.Controls.Add(Label1)
        pnlContainer.Controls.Add(btnAction)
        pnlContainer.Controls.Add(lblSlogan)
        pnlContainer.Location = New Point(671, 122)
        pnlContainer.Name = "pnlContainer"
        pnlContainer.Size = New Size(613, 773)
        pnlContainer.TabIndex = 3
        ' 
        ' HomePage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1904, 1041)
        Controls.Add(pnlContainer)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Name = "HomePage"
        Text = "HomePage"
        WindowState = FormWindowState.Maximized
        pnlContainer.ResumeLayout(False)
        pnlContainer.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblSlogan As Label
    Friend WithEvents btnAction As Button
    Friend WithEvents pnlContainer As Panel
End Class
