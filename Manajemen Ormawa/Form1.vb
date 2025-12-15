Public Class Form1
    Private Sub LoadFormIntoPanel(ByVal formTujuan As Form)

        PanelKontenUtama.Controls.Clear()

        formTujuan.TopLevel = False
        formTujuan.FormBorderStyle = FormBorderStyle.None
        formTujuan.Dock = DockStyle.Fill

        PanelKontenUtama.Controls.Add(formTujuan)

        formTujuan.Show()

    End Sub

    Private Sub btnOrmawa_Click(sender As Object, e As EventArgs) Handles btnOrmawa.Click
        LoadFormIntoPanel(New FormOrmawa)
    End Sub

    Private Sub btnAnggota_Click(sender As Object, e As EventArgs) Handles btnAnggota.Click
        LoadFormIntoPanel(New FormAnggotaOrmawa())
    End Sub

    Private Sub btnKegiatan_Click(sender As Object, e As EventArgs) Handles btnKegiatan.Click
        LoadFormIntoPanel(New FormKegiatanProgram())
    End Sub

    Private Sub btnAbsensi_Click(sender As Object, e As EventArgs) Handles btnAbsensi.Click
        LoadFormIntoPanel(New FormAbsensi())
    End Sub

    Private Sub btnKas_Click(sender As Object, e As EventArgs) Handles btnKas.Click
        LoadFormIntoPanel(New FormKeuanganKas())
    End Sub

    Private Sub btnDana_Click(sender As Object, e As EventArgs) Handles btnDana.Click
        LoadFormIntoPanel(New FormPengajuanDana())
    End Sub
End Class