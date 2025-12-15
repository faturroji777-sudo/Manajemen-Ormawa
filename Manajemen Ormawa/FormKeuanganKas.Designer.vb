<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormKeuanganKas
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
        dgvKeuangan = New DataGridView()
        btnTambah = New Button()
        txtJumlah = New TextBox()
        txtTanggal = New TextBox()
        txtIdKas = New TextBox()
        cmbJenis = New ComboBox()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        btnCari = New Button()
        Label1 = New Label()
        txtSumber = New TextBox()
        txtKegiatan = New TextBox()
        rtbKeterangan = New RichTextBox()
        btnEdit = New Button()
        btnHapus = New Button()
        btnReset = New Button()
        CType(dgvKeuangan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvKeuangan
        ' 
        dgvKeuangan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvKeuangan.Location = New Point(15, 346)
        dgvKeuangan.Name = "dgvKeuangan"
        dgvKeuangan.Size = New Size(660, 90)
        dgvKeuangan.TabIndex = 99
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(150, 317)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(89, 23)
        btnTambah.TabIndex = 97
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Location = New Point(150, 160)
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(513, 23)
        txtJumlah.TabIndex = 94
        ' 
        ' txtTanggal
        ' 
        txtTanggal.Location = New Point(150, 131)
        txtTanggal.Name = "txtTanggal"
        txtTanggal.Size = New Size(513, 23)
        txtTanggal.TabIndex = 93
        ' 
        ' txtIdKas
        ' 
        txtIdKas.Location = New Point(150, 74)
        txtIdKas.Name = "txtIdKas"
        txtIdKas.Size = New Size(513, 23)
        txtIdKas.TabIndex = 91
        ' 
        ' cmbJenis
        ' 
        cmbJenis.FormattingEnabled = True
        cmbJenis.Items.AddRange(New Object() {"Tunai", "Non-Tunai"})
        cmbJenis.Location = New Point(150, 102)
        cmbJenis.Name = "cmbJenis"
        cmbJenis.Size = New Size(513, 23)
        cmbJenis.TabIndex = 90
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F)
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(15, 247)
        Label8.Name = "Label8"
        Label8.Size = New Size(89, 21)
        Label8.TabIndex = 89
        Label8.Text = "Keterangan"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(15, 218)
        Label7.Name = "Label7"
        Label7.Size = New Size(116, 21)
        Label7.TabIndex = 88
        Label7.Text = "Untuk Kegiatan"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F)
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(15, 189)
        Label6.Name = "Label6"
        Label6.Size = New Size(65, 21)
        Label6.TabIndex = 87
        Label6.Text = "Sumber"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(15, 160)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 21)
        Label5.TabIndex = 86
        Label5.Text = "Jumlah"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(15, 131)
        Label4.Name = "Label4"
        Label4.Size = New Size(63, 21)
        Label4.TabIndex = 85
        Label4.Text = "Tanggal"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(15, 102)
        Label3.Name = "Label3"
        Label3.Size = New Size(44, 21)
        Label3.TabIndex = 84
        Label3.Text = "Jenis"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(15, 74)
        Label2.Name = "Label2"
        Label2.Size = New Size(51, 21)
        Label2.TabIndex = 83
        Label2.Text = "Id Kas"
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(589, 9)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(86, 37)
        btnCari.TabIndex = 82
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(15, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(330, 37)
        Label1.TabIndex = 81
        Label1.Text = "FORM KEUANGAN / KAS"
        ' 
        ' txtSumber
        ' 
        txtSumber.Location = New Point(150, 189)
        txtSumber.Name = "txtSumber"
        txtSumber.Size = New Size(513, 23)
        txtSumber.TabIndex = 100
        ' 
        ' txtKegiatan
        ' 
        txtKegiatan.Location = New Point(150, 218)
        txtKegiatan.Name = "txtKegiatan"
        txtKegiatan.Size = New Size(513, 23)
        txtKegiatan.TabIndex = 101
        ' 
        ' rtbKeterangan
        ' 
        rtbKeterangan.Location = New Point(150, 247)
        rtbKeterangan.Name = "rtbKeterangan"
        rtbKeterangan.Size = New Size(513, 64)
        rtbKeterangan.TabIndex = 102
        rtbKeterangan.Text = ""
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(290, 317)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(89, 23)
        btnEdit.TabIndex = 103
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(429, 317)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(89, 23)
        btnHapus.TabIndex = 104
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(574, 317)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(89, 23)
        btnReset.TabIndex = 105
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' FormKeuanganKas
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(700, 450)
        Controls.Add(btnReset)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(rtbKeterangan)
        Controls.Add(txtKegiatan)
        Controls.Add(txtSumber)
        Controls.Add(dgvKeuangan)
        Controls.Add(btnTambah)
        Controls.Add(txtJumlah)
        Controls.Add(txtTanggal)
        Controls.Add(txtIdKas)
        Controls.Add(cmbJenis)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(btnCari)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "FormKeuanganKas"
        Text = "FormKeuanganKas"
        CType(dgvKeuangan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvKeuangan As DataGridView
    Friend WithEvents btnTambah As Button
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents txtTanggal As TextBox
    Friend WithEvents txtIdKas As TextBox
    Friend WithEvents cmbJenis As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnCari As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSumber As TextBox
    Friend WithEvents txtKegiatan As TextBox
    Friend WithEvents rtbKeterangan As RichTextBox
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnReset As Button
End Class
