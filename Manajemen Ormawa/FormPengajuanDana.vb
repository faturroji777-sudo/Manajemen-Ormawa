Imports MySqlConnector
Imports System.Data
Public Class FormPengajuanDana
    Sub TampilData()
        Try
            OpenKoneksi()
            Dim da As New MySqlDataAdapter("SELECT * FROM tb_pengajuandana", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvPengajuanDana.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub

    Sub ResetForm()
        txtIdPengajuan.Clear()
        txtIdOrmawa.Clear()
        txtNamaKegiatan.Clear()
        txtNominal.Clear()
        cmbStatus.SelectedIndex = -1
        txtIdPengajuan.Focus()
    End Sub
    Private Sub FormPengajuanDana_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()

    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            OpenKoneksi()

            Dim query As String = "UPDATE tb_pengajuandana SET " &
                                  "id_ormawa=@ormawa, " &
                                  "nama_kegiatan=@kegiatan, " &
                                  "nominal=@nominal, " &
                                  "status_pengajuan=@status " &
                                  "WHERE id_pengajuan=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdPengajuan.Text)
                cmd.Parameters.AddWithValue("@ormawa", txtIdOrmawa.Text)
                cmd.Parameters.AddWithValue("@kegiatan", txtNamaKegiatan.Text)
                cmd.Parameters.AddWithValue("@nominal", txtNominal.Text)
                cmd.Parameters.AddWithValue("@status", cmbStatus.Text)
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

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            OpenKoneksi()

            Dim query As String = "UPDATE tb_pengajuandana SET " &
                                  "id_ormawa=@ormawa, " &
                                  "nama_kegiatan=@kegiatan, " &
                                  "nominal=@nominal, " &
                                  "status_pengajuan=@status " &
                                  "WHERE id_pengajuan=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdPengajuan.Text)
                cmd.Parameters.AddWithValue("@ormawa", txtIdOrmawa.Text)
                cmd.Parameters.AddWithValue("@kegiatan", txtNamaKegiatan.Text)
                cmd.Parameters.AddWithValue("@nominal", txtNominal.Text)
                cmd.Parameters.AddWithValue("@status", cmbStatus.Text)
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
        If MessageBox.Show("Yakin hapus data?", "Konfirmasi",
                          MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                OpenKoneksi()
                Using cmd As New MySqlCommand(
                    "DELETE FROM tb_pengajuandana WHERE id_pengajuan=@id", conn)
                    cmd.Parameters.AddWithValue("@id", txtIdPengajuan.Text)
                    cmd.ExecuteNonQuery()
                End Using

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
                "SELECT * FROM tb_pengajuandana " &
                "WHERE id_pengajuan LIKE @cari OR nama_kegiatan LIKE @cari", conn)

            da.SelectCommand.Parameters.AddWithValue("@cari",
                                                     "%" & txtIdPengajuan.Text & "%")

            Dim dt As New DataTable
            da.Fill(dt)
            dgvPengajuanDana.DataSource = dt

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

    Private Sub dgvPengajuanDana_CellClick(sender As Object,
                                           e As DataGridViewCellEventArgs) _
                                           Handles dgvPengajuanDana.CellClick
        If e.RowIndex >= 0 Then
            Dim row = dgvPengajuanDana.Rows(e.RowIndex)
            txtIdPengajuan.Text = row.Cells("id_pengajuan").Value.ToString()
            txtIdOrmawa.Text = row.Cells("id_ormawa").Value.ToString()
            txtNamaKegiatan.Text = row.Cells("nama_kegiatan").Value.ToString()
            txtNominal.Text = row.Cells("nominal").Value.ToString()
            cmbStatus.Text = row.Cells("status_pengajuan").Value.ToString()
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
        TampilData()
    End Sub

End Class
