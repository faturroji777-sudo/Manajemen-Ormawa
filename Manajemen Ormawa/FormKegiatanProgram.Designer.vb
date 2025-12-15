<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormKegiatanProgram
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        dgvKegiatanProgram = New DataGridView()
        txtIdKegiatan = New TextBox()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        txtNamaKegiatan = New TextBox()
        txtPenanggungJawab = New TextBox()
        txtAnggaran = New TextBox()
        txtLokasi = New TextBox()
        txtStatus = New TextBox()
        btnReset = New Button()
        btnHapus = New Button()
        btnEdit = New Button()
        btnTambah = New Button()
        btnCari = New Button()
        GroupBox1 = New GroupBox()
        dtMulai = New DateTimePicker()
        dtSelesai = New DateTimePicker()
        txtIdOrmawa = New TextBox()
        CType(dgvKegiatanProgram, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvKegiatanProgram
        ' 
        dgvKegiatanProgram.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvKegiatanProgram.Location = New Point(19, 440)
        dgvKegiatanProgram.Margin = New Padding(3, 4, 3, 4)
        dgvKegiatanProgram.Name = "dgvKegiatanProgram"
        dgvKegiatanProgram.RowHeadersWidth = 51
        dgvKegiatanProgram.Size = New Size(754, 141)
        dgvKegiatanProgram.TabIndex = 59
        ' 
        ' txtIdKegiatan
        ' 
        txtIdKegiatan.Location = New Point(192, 131)
        txtIdKegiatan.Margin = New Padding(3, 4, 3, 4)
        txtIdKegiatan.Name = "txtIdKegiatan"
        txtIdKegiatan.Size = New Size(269, 27)
        txtIdKegiatan.TabIndex = 51
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F)
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(19, 321)
        Label8.Name = "Label8"
        Label8.Size = New Size(98, 28)
        Label8.TabIndex = 49
        Label8.Text = "Anggaran"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(19, 283)
        Label7.Name = "Label7"
        Label7.Size = New Size(180, 28)
        Label7.TabIndex = 48
        Label7.Text = "Penanggung Jawab"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F)
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(19, 244)
        Label6.Name = "Label6"
        Label6.Size = New Size(144, 28)
        Label6.TabIndex = 47
        Label6.Text = "Tanggal Selesai"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(19, 205)
        Label5.Name = "Label5"
        Label5.Size = New Size(134, 28)
        Label5.TabIndex = 46
        Label5.Text = "Tanggal Mulai"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(19, 167)
        Label4.Name = "Label4"
        Label4.Size = New Size(146, 28)
        Label4.TabIndex = 45
        Label4.Text = "Nama Kegiatan"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(19, 128)
        Label3.Name = "Label3"
        Label3.Size = New Size(111, 28)
        Label3.TabIndex = 44
        Label3.Text = "Id Kegiatan"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(19, 89)
        Label2.Name = "Label2"
        Label2.Size = New Size(107, 28)
        Label2.TabIndex = 43
        Label2.Text = "Id Ormawa"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(88, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(669, 46)
        Label1.TabIndex = 41
        Label1.Text = "FORM KEGIATAN DAN PROGRAM KERJA"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12F)
        Label9.ForeColor = SystemColors.ButtonHighlight
        Label9.Location = New Point(19, 360)
        Label9.Name = "Label9"
        Label9.Size = New Size(66, 28)
        Label9.TabIndex = 60
        Label9.Text = "Lokasi"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 12F)
        Label10.ForeColor = SystemColors.ButtonHighlight
        Label10.Location = New Point(19, 399)
        Label10.Name = "Label10"
        Label10.Size = New Size(65, 28)
        Label10.TabIndex = 61
        Label10.Text = "Status"
        ' 
        ' txtNamaKegiatan
        ' 
        txtNamaKegiatan.Location = New Point(192, 169)
        txtNamaKegiatan.Margin = New Padding(3, 4, 3, 4)
        txtNamaKegiatan.Name = "txtNamaKegiatan"
        txtNamaKegiatan.Size = New Size(269, 27)
        txtNamaKegiatan.TabIndex = 62
        ' 
        ' txtPenanggungJawab
        ' 
        txtPenanggungJawab.Location = New Point(192, 285)
        txtPenanggungJawab.Margin = New Padding(3, 4, 3, 4)
        txtPenanggungJawab.Name = "txtPenanggungJawab"
        txtPenanggungJawab.Size = New Size(269, 27)
        txtPenanggungJawab.TabIndex = 65
        ' 
        ' txtAnggaran
        ' 
        txtAnggaran.Location = New Point(192, 324)
        txtAnggaran.Margin = New Padding(3, 4, 3, 4)
        txtAnggaran.Name = "txtAnggaran"
        txtAnggaran.Size = New Size(269, 27)
        txtAnggaran.TabIndex = 66
        ' 
        ' txtLokasi
        ' 
        txtLokasi.Location = New Point(192, 363)
        txtLokasi.Margin = New Padding(3, 4, 3, 4)
        txtLokasi.Name = "txtLokasi"
        txtLokasi.Size = New Size(269, 27)
        txtLokasi.TabIndex = 67
        ' 
        ' txtStatus
        ' 
        txtStatus.Location = New Point(192, 401)
        txtStatus.Margin = New Padding(3, 4, 3, 4)
        txtStatus.Name = "txtStatus"
        txtStatus.Size = New Size(269, 27)
        txtStatus.TabIndex = 68
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(648, 243)
        btnReset.Margin = New Padding(3, 4, 3, 4)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(119, 47)
        btnReset.TabIndex = 73
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(495, 243)
        btnHapus.Margin = New Padding(3, 4, 3, 4)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(119, 47)
        btnHapus.TabIndex = 72
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(648, 168)
        btnEdit.Margin = New Padding(3, 4, 3, 4)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(119, 47)
        btnEdit.TabIndex = 71
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(495, 168)
        btnTambah.Margin = New Padding(3, 4, 3, 4)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(119, 47)
        btnTambah.TabIndex = 70
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(579, 320)
        btnCari.Margin = New Padding(3, 4, 3, 4)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(98, 49)
        btnCari.TabIndex = 69
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Location = New Point(475, 131)
        GroupBox1.Margin = New Padding(3, 4, 3, 4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 4, 3, 4)
        GroupBox1.Size = New Size(311, 263)
        GroupBox1.TabIndex = 74
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' dtMulai
        ' 
        dtMulai.Location = New Point(192, 208)
        dtMulai.Margin = New Padding(3, 4, 3, 4)
        dtMulai.Name = "dtMulai"
        dtMulai.Size = New Size(269, 27)
        dtMulai.TabIndex = 75
        ' 
        ' dtSelesai
        ' 
        dtSelesai.Location = New Point(192, 247)
        dtSelesai.Margin = New Padding(3, 4, 3, 4)
        dtSelesai.Name = "dtSelesai"
        dtSelesai.Size = New Size(269, 27)
        dtSelesai.TabIndex = 76
        ' 
        ' txtIdOrmawa
        ' 
        txtIdOrmawa.Location = New Point(192, 89)
        txtIdOrmawa.Margin = New Padding(3, 4, 3, 4)
        txtIdOrmawa.Name = "txtIdOrmawa"
        txtIdOrmawa.Size = New Size(269, 27)
        txtIdOrmawa.TabIndex = 77
        ' 
        ' FormKegiatanProgram
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(800, 600)
        Controls.Add(txtIdOrmawa)
        Controls.Add(dtSelesai)
        Controls.Add(dtMulai)
        Controls.Add(btnReset)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(btnTambah)
        Controls.Add(btnCari)
        Controls.Add(GroupBox1)
        Controls.Add(txtStatus)
        Controls.Add(txtLokasi)
        Controls.Add(txtAnggaran)
        Controls.Add(txtPenanggungJawab)
        Controls.Add(txtNamaKegiatan)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(dgvKegiatanProgram)
        Controls.Add(txtIdKegiatan)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 4, 3, 4)
        Name = "FormKegiatanProgram"
        Text = "FormKegiatanProgram"
        CType(dgvKegiatanProgram, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvKegiatanProgram As DataGridView
    Friend WithEvents txtIdKegiatan As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtNamaKegiatan As TextBox
    Friend WithEvents txtPenanggungJawab As TextBox
    Friend WithEvents txtAnggaran As TextBox
    Friend WithEvents txtLokasi As TextBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents btnReset As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnCari As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dtMulai As DateTimePicker
    Friend WithEvents dtSelesai As DateTimePicker
    Friend WithEvents txtIdOrmawa As TextBox
End Class
