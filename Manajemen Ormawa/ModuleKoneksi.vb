Imports MySqlConnector
Imports System.Data

Module modulKoneksi

    ' ** Objek Koneksi Global **
    Public conn As MySqlConnection

    ' ** Detail Koneksi Anda (DISESUAIKAN) **
    ' Ganti nilai di bawah ini sesuai dengan konfigurasi Anda
    Private Const SERVER As String = "localhost"
    Private Const USER_ID As String = "root"
    Private Const PASSWORD As String = ""
    Private Const DATABASE_NAME As String = "database_uas"  ' <-- DIPERBARUI SESUAI GAMBAR

    ' ** String Koneksi **
    Private ReadOnly CONNECTION_STRING As String =
        $"server=localhost;user id=root;password=;database=database_uas;Allow User Variables=True"

    ' --- Fungsi Utama untuk KONEKSI ---

    Public Sub OpenKoneksi()
        Try
            conn = New MySqlConnection(CONNECTION_STRING)

            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

        Catch ex As MySqlException
            MsgBox("Gagal terhubung ke database! Pastikan MySQL (XAMPP/WAMP) sudah berjalan. Error: " & ex.Message, MsgBoxStyle.Critical)
            conn = Nothing
        End Try
    End Sub

    Public Sub CloseKoneksi()
        If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub

End Module