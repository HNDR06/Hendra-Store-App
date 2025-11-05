Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient
Public Class fmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text
        Dim password As String = txtPassword.Text ' Sebaiknya gunakan hashing!

        'Verifikasi login
        Dim sql As String = "SELECT COUNT(*) FROM user WHERE username = @user AND password = @pass"

        Using cmd As New MySqlCommand(sql, ModulGlobal.GlobalConnection)
            ' Gunakan Parameter untuk mencegah SQL Injection
            cmd.Parameters.AddWithValue("@user", username)
            cmd.Parameters.AddWithValue("@pass", password)

            Dim count As Integer = CInt(cmd.ExecuteScalar())

            If count > 0 Then
                'Buka Form Utama
                Dim frmUtama As New fmDashboard()
                Me.Hide() ' Sembunyikan Form Login
                frmUtama.Show()
            Else
                MessageBox.Show("Username atau Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Using
    End Sub

    Private Sub formLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        End
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles chkPassword.CheckedChanged
        If chkPassword.Checked Then
            txtPassword.UseSystemPasswordChar = False
        Else
            txtPassword.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

    End Sub
End Class
