Imports MySqlConnector
Imports System.Data

Public Class FormAnggotaOrmawa
    Sub TampilData()
        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter("SELECT * FROM tb_anggota", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvAnggotaOrmawa.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub FormAnggotaOrmawa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            OpenKoneksi()
            Dim query As String = "
            INSERT INTO tb_anggota
            (id_anggota, id_ormawa, nim, nama_anggota, jabatan, periode)
            VALUES (@idAnggota,@idOrmawa,@nim,@nama,@jabatan,@periode)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@idAnggota", txtIdAnggota.Text)
                cmd.Parameters.AddWithValue("@idOrmawa", txtIdOrmawa.Text)
                cmd.Parameters.AddWithValue("@nim", txtNim.Text)
                cmd.Parameters.AddWithValue("@nama", txtNamaAnggota.Text)
                cmd.Parameters.AddWithValue("@jabatan", txtJabatan.Text)
                cmd.Parameters.AddWithValue("@periode", txtPeriode.Text)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data berhasil ditambahkan")
            TampilData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            OpenKoneksi()
            Dim query As String = "
            UPDATE tb_anggota SET
                id_ormawa=@idOrmawa,
                nim=@nim,
                nama_anggota=@nama,
                jabatan=@jabatan,
                periode=@periode
            WHERE id_anggota=@idAnggota"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@idAnggota", txtIdAnggota.Text)
                cmd.Parameters.AddWithValue("@idOrmawa", txtIdOrmawa.Text)
                cmd.Parameters.AddWithValue("@nim", txtNim.Text)
                cmd.Parameters.AddWithValue("@nama", txtNamaAnggota.Text)
                cmd.Parameters.AddWithValue("@jabatan", txtJabatan.Text)
                cmd.Parameters.AddWithValue("@periode", txtPeriode.Text)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data berhasil diupdate")
            TampilData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If MessageBox.Show("Yakin hapus data?", "Konfirmasi",
                           MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub
        Try
            OpenKoneksi()
            Dim cmd As New MySqlCommand(
                "DELETE FROM tb_anggota WHERE id_anggota=@id", conn)
            cmd.Parameters.AddWithValue("@id", txtIdAnggota.Text)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Data berhasil dihapus")
            TampilData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        Dim keyword As String = InputBox("Masukkan Nama / NIM Anggota")

        If keyword.Trim() = "" Then
            TampilData()
            Exit Sub
        End If

        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter(
                "SELECT * FROM tb_anggota
                 WHERE nama_anggota LIKE '%" & keyword & "%'
                 OR nim LIKE '%" & keyword & "%'", conn)

            Dim dt As New DataTable
            da.Fill(dt)
            dgvAnggotaOrmawa.DataSource = dt

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data tidak ditemukan")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub dgvAnggotaOrmawa_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAnggotaOrmawa.CellClick
        If e.RowIndex < 0 Then Exit Sub

        txtIdAnggota.Text = dgvAnggotaOrmawa.Rows(e.RowIndex).Cells(0).Value.ToString()
        txtIdOrmawa.Text = dgvAnggotaOrmawa.Rows(e.RowIndex).Cells(1).Value.ToString()
        txtNim.Text = dgvAnggotaOrmawa.Rows(e.RowIndex).Cells(2).Value.ToString()
        txtNamaAnggota.Text = dgvAnggotaOrmawa.Rows(e.RowIndex).Cells(3).Value.ToString()
        txtJabatan.Text = dgvAnggotaOrmawa.Rows(e.RowIndex).Cells(4).Value.ToString()
        txtPeriode.Text = dgvAnggotaOrmawa.Rows(e.RowIndex).Cells(5).Value.ToString()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtIdAnggota.Clear()
        txtIdOrmawa.Clear()
        txtNim.Clear()
        txtNamaAnggota.Clear()
        txtJabatan.Clear()
        txtPeriode.Clear()
    End Sub

End Class
