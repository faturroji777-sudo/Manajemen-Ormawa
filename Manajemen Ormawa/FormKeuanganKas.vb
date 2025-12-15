Imports MySqlConnector
Imports System.Data
Public Class FormKeuanganKas
    Sub TampilData()
        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter("SELECT * FROM tb_keuangan", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvKeuangan.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub
    Sub ResetForm()
        txtIdKas.Clear()
        cmbJenis.SelectedIndex = -1
        txtTanggal.Clear()
        txtJumlah.Clear()
        txtSumber.Clear()
        txtKegiatan.Clear()
        rtbKeterangan.Clear()
        txtIdKas.Focus()
    End Sub
    Private Sub FormKeuanganKas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            OpenKoneksi()
            Dim query As String = "INSERT INTO tb_keuangan 
        (id_kas, jenis, tanggal, jumlah, sumber, kegiatan, keterangan)
        VALUES (@id, @jenis, @tgl, @jumlah, @sumber, @kegiatan, @ket)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdKas.Text)
                cmd.Parameters.AddWithValue("@jenis", cmbJenis.Text)
                cmd.Parameters.AddWithValue("@tgl", txtTanggal.Text)
                cmd.Parameters.AddWithValue("@jumlah", txtJumlah.Text)
                cmd.Parameters.AddWithValue("@sumber", txtSumber.Text)
                cmd.Parameters.AddWithValue("@kegiatan", txtKegiatan.Text)
                cmd.Parameters.AddWithValue("@ket", rtbKeterangan.Text)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data berhasil ditambahkan")
            TampilData()
            ResetForm()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            OpenKoneksi()
            Dim query As String = "UPDATE tb_keuangan SET 
        jenis=@jenis, tanggal=@tgl, jumlah=@jumlah, sumber=@sumber,
        kegiatan=@kegiatan, keterangan=@ket
        WHERE id_kas=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdKas.Text)
                cmd.Parameters.AddWithValue("@jenis", cmbJenis.Text)
                cmd.Parameters.AddWithValue("@tgl", txtTanggal.Text)
                cmd.Parameters.AddWithValue("@jumlah", txtJumlah.Text)
                cmd.Parameters.AddWithValue("@sumber", txtSumber.Text)
                cmd.Parameters.AddWithValue("@kegiatan", txtKegiatan.Text)
                cmd.Parameters.AddWithValue("@ket", rtbKeterangan.Text)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data berhasil diubah")
            TampilData()
            ResetForm()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If MessageBox.Show("Yakin hapus data?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                OpenKoneksi()
                Dim cmd As New MySqlCommand("DELETE FROM tb_keuangan WHERE id_kas=@id", conn)
                cmd.Parameters.AddWithValue("@id", txtIdKas.Text)
                cmd.ExecuteNonQuery()

                MessageBox.Show("Data berhasil dihapus")
                TampilData()
                ResetForm()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                CloseKoneksi()
            End Try
        End If
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter(
            "SELECT * FROM tb_keuangan WHERE id_kas LIKE @cari OR kegiatan LIKE @cari", conn)
            da.SelectCommand.Parameters.AddWithValue("@cari", "%" & txtIdKas.Text & "%")

            Dim dt As New DataTable
            da.Fill(dt)
            dgvKeuangan.DataSource = dt

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data tidak ditemukan")
                TampilData()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
        TampilData()
    End Sub
    Private Sub dgvKeuangan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKeuangan.CellClick
        If e.RowIndex >= 0 Then
            Dim row = dgvKeuangan.Rows(e.RowIndex)
            txtIdKas.Text = row.Cells("id_kas").Value.ToString()
            cmbJenis.Text = row.Cells("jenis").Value.ToString()
            txtTanggal.Text = row.Cells("tanggal").Value.ToString()
            txtJumlah.Text = row.Cells("jumlah").Value.ToString()
            txtSumber.Text = row.Cells("sumber").Value.ToString()
            txtKegiatan.Text = row.Cells("kegiatan").Value.ToString()
            rtbKeterangan.Text = row.Cells("keterangan").Value.ToString()
        End If
    End Sub
End Class