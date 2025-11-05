Imports MySql.Data.MySqlClient
Imports System.IO

Module ModulGlobal
    Public GlobalConnection As MySqlConnection

    Private Function ReadIniValue(section As String, key As String) As String
        Try
            Dim filePath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ModulStart.CONFIG_FILE)

            If Not File.Exists(filePath) Then
                Return ""
            End If

            Dim currentSection As String = ""

            For Each line As String In File.ReadAllLines(filePath)
                Dim trimmedLine As String = line.Trim()

                If String.IsNullOrWhiteSpace(trimmedLine) OrElse trimmedLine.StartsWith(";") OrElse trimmedLine.StartsWith("#") Then
                    Continue For
                End If

                If trimmedLine.StartsWith("[") AndAlso trimmedLine.EndsWith("]") Then
                    currentSection = trimmedLine.Substring(1, trimmedLine.Length - 2)
                    Continue For
                End If

                If String.Equals(currentSection, section, StringComparison.OrdinalIgnoreCase) Then
                    If trimmedLine.StartsWith(key & "=", StringComparison.OrdinalIgnoreCase) Then
                        Dim value As String = trimmedLine.Substring(key.Length + 1).Trim()
                        Return value
                    End If
                End If
            Next

        Catch ex As Exception
        End Try

        Return "" '
    End Function

    Sub MulaiKoneksi()
        Try
            Dim server As String = ReadIniValue("Database", "Server")
            Dim user As String = ReadIniValue("Database", "User")
            Dim pass As String = ReadIniValue("Database", "Password")
            Dim db As String = ReadIniValue("Database", "Database")

            If String.IsNullOrEmpty(server) OrElse String.IsNullOrEmpty(user) OrElse String.IsNullOrEmpty(db) Then
                MessageBox.Show("Data Server, User, atau Database di setting.ini tidak lengkap. Silakan cek ulang.", "Error Validasi Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Application.Exit()
                Return
            End If

            Dim connString As String = $"server={server};user id={user};password={pass};database={db}"

            GlobalConnection = New MySqlConnection(connString)
            GlobalConnection.Open()

            Call BukaFormLogin()

        Catch ex As Exception
            MessageBox.Show("Gagal membuka koneksi database: " & ex.Message & vbCrLf & "Mohon cek setting.ini dan konfigurasi database.", "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        End Try
    End Sub

    Sub BukaFormLogin()
        Application.Run(New fmLogin())
    End Sub

End Module