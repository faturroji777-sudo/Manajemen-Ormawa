Imports MySqlConnector
Imports System.Data
Public Class FormAbsensi
    Sub TampilData()
        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter("SELECT * FROM tb_absensi", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvAbsensi.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub
    Private Sub FormAbsensi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()

        ' Isi ComboBox Status
        cmbStatus.Items.Clear()
        cmbStatus.Items.Add("Hadir")
        cmbStatus.Items.Add("Izin")
        cmbStatus.Items.Add("Sakit")
        cmbStatus.Items.Add("Alfa")
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            OpenKoneksi()
            Dim query As String = "
            INSERT INTO tb_absensi
            (id_absensi,id_kegiatan,id_anggota,status_absensi)
            VALUES
            (@id,@kegiatan,@anggota,@status)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdAbsensi.Text)
                cmd.Parameters.AddWithValue("@kegiatan", txtIdKegiatan.Text)
                cmd.Parameters.AddWithValue("@anggota", txtIdAnggota.Text)
                cmd.Parameters.AddWithValue("@status", cmbStatus.Text)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data absensi berhasil ditambahkan")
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
            UPDATE tb_absensi SET
                id_kegiatan=@kegiatan,
                id_anggota=@anggota,
                status_absensi=@status
            WHERE id_absensi=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdAbsensi.Text)
                cmd.Parameters.AddWithValue("@kegiatan", txtIdKegiatan.Text)
                cmd.Parameters.AddWithValue("@anggota", txtIdAnggota.Text)
                cmd.Parameters.AddWithValue("@status", cmbStatus.Text)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data absensi berhasil diupdate")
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
                "DELETE FROM tb_absensi WHERE id_absensi=@id", conn)
            cmd.Parameters.AddWithValue("@id", txtIdAbsensi.Text)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Data absensi berhasil dihapus")
            TampilData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        Dim keyword As String = InputBox("Cari ID Anggota / Status")

        If keyword.Trim() = "" Then
            TampilData()
            Exit Sub
        End If

        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter(
                "SELECT * FROM tb_absensi
                 WHERE id_anggota LIKE '%" & keyword & "%'
                 OR status_absensi LIKE '%" & keyword & "%'", conn)

            Dim dt As New DataTable
            da.Fill(dt)
            dgvAbsensi.DataSource = dt

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data tidak ditemukan")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub dgvAbsensi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAbsensi.CellClick
        If e.RowIndex < 0 Then Exit Sub

        txtIdAbsensi.Text = dgvAbsensi.Rows(e.RowIndex).Cells(0).Value.ToString()
        txtIdKegiatan.Text = dgvAbsensi.Rows(e.RowIndex).Cells(1).Value.ToString()
        txtIdAnggota.Text = dgvAbsensi.Rows(e.RowIndex).Cells(2).Value.ToString()
        cmbStatus.Text = dgvAbsensi.Rows(e.RowIndex).Cells(3).Value.ToString()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtIdAbsensi.Clear()
        txtIdKegiatan.Clear()
        txtIdAnggota.Clear()
        cmbStatus.SelectedIndex = -1
    End Sub

End Class