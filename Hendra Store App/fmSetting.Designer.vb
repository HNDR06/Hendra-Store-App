<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fmSetting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fmSetting))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtServer = New TextBox()
        txtUser = New TextBox()
        txtPassword = New TextBox()
        txtDatabase = New TextBox()
        btnSave = New Button()
        btnCancel = New Button()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(105, 112)
        Label1.Name = "Label1"
        Label1.Size = New Size(57, 20)
        Label1.TabIndex = 0
        Label1.Text = "Server :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(117, 164)
        Label2.Name = "Label2"
        Label2.Size = New Size(45, 20)
        Label2.TabIndex = 1
        Label2.Text = "User :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(83, 282)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 20)
        Label3.TabIndex = 2
        Label3.Text = "Database :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(85, 222)
        Label4.Name = "Label4"
        Label4.Size = New Size(77, 20)
        Label4.TabIndex = 3
        Label4.Text = "Password :"
        ' 
        ' txtServer
        ' 
        txtServer.Location = New Point(168, 112)
        txtServer.Name = "txtServer"
        txtServer.Size = New Size(229, 27)
        txtServer.TabIndex = 4
        ' 
        ' txtUser
        ' 
        txtUser.Location = New Point(168, 164)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(229, 27)
        txtUser.TabIndex = 5
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(168, 222)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(229, 27)
        txtPassword.TabIndex = 6
        ' 
        ' txtDatabase
        ' 
        txtDatabase.Location = New Point(168, 282)
        txtDatabase.Name = "txtDatabase"
        txtDatabase.Size = New Size(229, 27)
        txtDatabase.TabIndex = 7
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(168, 356)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(94, 29)
        btnSave.TabIndex = 8
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(303, 356)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(94, 29)
        btnCancel.TabIndex = 9
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(231, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(86, 79)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' fmSetting
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        ClientSize = New Size(541, 437)
        Controls.Add(PictureBox1)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(txtDatabase)
        Controls.Add(txtPassword)
        Controls.Add(txtUser)
        Controls.Add(txtServer)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "fmSetting"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Setting Database"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtServer As TextBox
    Friend WithEvents txtUser As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtDatabase As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
