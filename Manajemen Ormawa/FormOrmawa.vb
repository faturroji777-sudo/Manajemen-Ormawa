Imports MySqlConnector
Imports System.Data
Public Class FormOrmawa
    Sub TampilData()
        Try
            OpenKoneksi()

            Dim query As String = "SELECT * FROM tb_ormawa"
            Dim da As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable
            da.Fill(dt)

            dgvOrmawa.DataSource = dt
            dgvOrmawa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data: " & ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub
    Private Sub FormOrmawa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()

        cbJenis.Items.Clear()
        cbJenis.Items.AddRange({"UKM", "HMJ", "BEM"})

        cbStatus.Items.Clear()
        cbStatus.Items.AddRange({"Aktif", "NonAktif"})
    End Sub
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            OpenKoneksi()

            Dim query As String = "
        INSERT INTO tb_ormawa 
        (id_ormawa, jenis_ormawa, nama_ormawa, deskripsi, email_ormawa, no_telp, status_ormawa)
        VALUES (@id,@jenis,@nama,@desk,@email,@telp,@status)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdOrmawa.Text)
                cmd.Parameters.AddWithValue("@jenis", cbJenis.Text)
                cmd.Parameters.AddWithValue("@nama", txtNama.Text)
                cmd.Parameters.AddWithValue("@desk", txtDeskripsi.Text)
                cmd.Parameters.AddWithValue("@email", txtEmail.Text)
                cmd.Parameters.AddWithValue("@telp", txtTelp.Text)
                cmd.Parameters.AddWithValue("@status", cbStatus.Text)

                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data berhasil ditambahkan")
            TampilData()

        Catch ex As Exception
            MessageBox.Show("Gagal tambah data: " & ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            OpenKoneksi()

            Dim query As String = "
        UPDATE tb_ormawa SET
            jenis_ormawa=@jenis,
            nama_ormawa=@nama,
            deskripsi=@desk,
            email_ormawa=@email,
            no_telp=@telp,
            status_ormawa=@status
        WHERE id_ormawa=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdOrmawa.Text)
                cmd.Parameters.AddWithValue("@jenis", cbJenis.Text)
                cmd.Parameters.AddWithValue("@nama", txtNama.Text)
                cmd.Parameters.AddWithValue("@desk", txtDeskripsi.Text)
                cmd.Parameters.AddWithValue("@email", txtEmail.Text)
                cmd.Parameters.AddWithValue("@telp", txtTelp.Text)
                cmd.Parameters.AddWithValue("@status", cbStatus.Text)

                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data berhasil diupdate")
            TampilData()

        Catch ex As Exception
            MessageBox.Show("Gagal update data: " & ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi",
                           MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub

        Try
            OpenKoneksi()

            Dim query As String = "DELETE FROM tb_ormawa WHERE id_ormawa=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtIdOrmawa.Text)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data berhasil dihapus")
            TampilData()

        Catch ex As Exception
            MessageBox.Show("Gagal hapus data: " & ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub
    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        Dim keyword As String = InputBox("Masukkan ID atau Nama Ormawa", "Cari Data")

        If keyword.Trim() = "" Then
            TampilData()
            Exit Sub
        End If

        Try
            OpenKoneksi()

            Dim query As String = "
        SELECT * FROM tb_ormawa
        WHERE id_ormawa LIKE @cari
        OR nama_ormawa LIKE @cari"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@cari", "%" & keyword & "%")

                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable
                da.Fill(dt)

                If dt.Rows.Count = 0 Then
                    MessageBox.Show("Data tidak ditemukan")
                    TampilData()
                Else
                    dgvOrmawa.DataSource = dt
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseKoneksi()
        End Try
    End Sub


    Private Sub dgvOrmawa_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOrmawa.CellClick
        If e.RowIndex < 0 Then Exit Sub

        txtIdOrmawa.Text = dgvOrmawa.Rows(e.RowIndex).Cells("id_ormawa").Value.ToString()
        cbJenis.Text = dgvOrmawa.Rows(e.RowIndex).Cells("jenis_ormawa").Value.ToString()
        txtNama.Text = dgvOrmawa.Rows(e.RowIndex).Cells("nama_ormawa").Value.ToString()
        txtDeskripsi.Text = dgvOrmawa.Rows(e.RowIndex).Cells("deskripsi").Value.ToString()
        txtEmail.Text = dgvOrmawa.Rows(e.RowIndex).Cells("email_ormawa").Value.ToString()
        txtTelp.Text = dgvOrmawa.Rows(e.RowIndex).Cells("no_telp").Value.ToString()
        cbStatus.Text = dgvOrmawa.Rows(e.RowIndex).Cells("status_ormawa").Value.ToString()
    End Sub
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtIdOrmawa.Clear()
        txtNama.Clear()
        txtDeskripsi.Clear()
        txtEmail.Clear()
        txtTelp.Clear()
        cbJenis.SelectedIndex = -1
        cbStatus.SelectedIndex = -1
        txtIdOrmawa.Focus()
    End Sub
End Class
