Module ModulStart
    Sub CheckKonfigurasi()
        If Not System.IO.File.Exists(CONFIG_FILE) Then
            Using sw As New System.IO.StreamWriter(CONFIG_FILE)
                sw.WriteLine("[Database]")
                sw.WriteLine("Server=")
                sw.WriteLine("User=")
                sw.WriteLine("Password=")
                sw.WriteLine("Database=")
            End Using

            Dim frmSetting As New fmSetting()
            frmSetting.ShowDialog()

            If Not System.IO.File.Exists(CONFIG_FILE) Then
                Application.Exit()
            Else
                Call MulaiKoneksi()
            End If

        Else
            Call MulaiKoneksi()
        End If
    End Sub
    Public Sub Main()
        Call CheckKonfigurasi()
    End Sub

    Public Const CONFIG_FILE As String = "setting.ini"

End Module