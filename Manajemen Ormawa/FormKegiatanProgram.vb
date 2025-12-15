Imports MySqlConnector
Imports System.Data

Public Class FormKegiatanProgram
    Sub TampilData()
        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter("SELECT * FROM tb_kegiatan", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvKegiatanProgram.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub KegiatanProgram_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            OpenKoneksi()
            Dim query As String = "
            INSERT INTO tb_kegiatan
            (id_kegiatan,id_ormawa,nama_kegiatan,tanggal_mulai,tanggal_selesai,
             penanggung_jawab,anggaran,lokasi,status)
            VALUES
            (@id,@ormawa,@nama,@mulai,@selesai,@pj,@anggaran,@lokasi,@status)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdKegiatan.Text)
                cmd.Parameters.AddWithValue("@ormawa", txtIdOrmawa.Text)
                cmd.Parameters.AddWithValue("@nama", txtNamaKegiatan.Text)
                cmd.Parameters.AddWithValue("@mulai", dtMulai.Value)
                cmd.Parameters.AddWithValue("@selesai", dtSelesai.Value)
                cmd.Parameters.AddWithValue("@pj", txtPenanggungJawab.Text)
                cmd.Parameters.AddWithValue("@anggaran", txtAnggaran.Text)
                cmd.Parameters.AddWithValue("@lokasi", txtLokasi.Text)
                cmd.Parameters.AddWithValue("@status", txtStatus.Text)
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
            UPDATE tb_kegiatan SET
                id_ormawa=@ormawa,
                nama_kegiatan=@nama,
                tgl_mulai=@mulai,
                tgl_selesai=@selesai,
                penanggung_jawab=@pj,
                anggaran=@anggaran,
                lokasi=@lokasi,
                status=@status
            WHERE id_kegiatan=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdKegiatan.Text)
                cmd.Parameters.AddWithValue("@ormawa", txtIdOrmawa.Text)
                cmd.Parameters.AddWithValue("@nama", txtNamaKegiatan.Text)
                cmd.Parameters.AddWithValue("@mulai", dtMulai.Value)
                cmd.Parameters.AddWithValue("@selesai", dtSelesai.Value)
                cmd.Parameters.AddWithValue("@pj", txtPenanggungJawab.Text)
                cmd.Parameters.AddWithValue("@anggaran", txtAnggaran.Text)
                cmd.Parameters.AddWithValue("@lokasi", txtLokasi.Text)
                cmd.Parameters.AddWithValue("@status", txtStatus.Text)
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
                "DELETE FROM tb_kegiatan WHERE id_kegiatan=@id", conn)
            cmd.Parameters.AddWithValue("@id", txtIdKegiatan.Text)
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
        Dim keyword As String = InputBox("Cari Nama Kegiatan / Status")

        If keyword.Trim() = "" Then
            TampilData()
            Exit Sub
        End If

        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter(
                "SELECT * FROM tb_kegiatan
                 WHERE nama_kegiatan LIKE '%" & keyword & "%'
                 OR status LIKE '%" & keyword & "%'", conn)

            Dim dt As New DataTable
            da.Fill(dt)
            dgvKegiatanProgram.DataSource = dt

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data tidak ditemukan")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Private Sub dgvKegiatanProgram_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKegiatanProgram.CellClick
        If e.RowIndex < 0 Then Exit Sub

        txtIdKegiatan.Text = dgvKegiatanProgram.Rows(e.RowIndex).Cells(0).Value.ToString()
        txtIdOrmawa.Text = dgvKegiatanProgram.Rows(e.RowIndex).Cells(1).Value.ToString()
        txtNamaKegiatan.Text = dgvKegiatanProgram.Rows(e.RowIndex).Cells(2).Value.ToString()
        dtMulai.Value = Convert.ToDateTime(dgvKegiatanProgram.Rows(e.RowIndex).Cells(3).Value)
        dtSelesai.Value = Convert.ToDateTime(dgvKegiatanProgram.Rows(e.RowIndex).Cells(4).Value)
        txtPenanggungJawab.Text = dgvKegiatanProgram.Rows(e.RowIndex).Cells(5).Value.ToString()
        txtAnggaran.Text = dgvKegiatanProgram.Rows(e.RowIndex).Cells(6).Value.ToString()
        txtLokasi.Text = dgvKegiatanProgram.Rows(e.RowIndex).Cells(7).Value.ToString()
        txtStatus.Text = dgvKegiatanProgram.Rows(e.RowIndex).Cells(8).Value.ToString()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtIdKegiatan.Clear()
        txtIdOrmawa.Clear()
        txtNamaKegiatan.Clear()
        txtPenanggungJawab.Clear()
        txtAnggaran.Clear()
        txtLokasi.Clear()
        txtStatus.Clear()
        dtMulai.Value = Date.Now
        dtSelesai.Value = Date.Now
    End Sub

End Class