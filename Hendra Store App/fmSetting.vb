Imports System.IO

Public Class fmSetting
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Using sw As New System.IO.StreamWriter(ModulStart.CONFIG_FILE)
                sw.WriteLine("[Database]")
                sw.WriteLine("Server=" & txtServer.Text)
                sw.WriteLine("User=" & txtUser.Text)
                sw.WriteLine("Password=" & txtPassword.Text)
                sw.WriteLine("Database=" & txtDatabase.Text)
            End Using
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan konfigurasi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim filePath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ModulStart.CONFIG_FILE)
        File.Delete(filePath)
        End
    End Sub

    Private Sub fmSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class