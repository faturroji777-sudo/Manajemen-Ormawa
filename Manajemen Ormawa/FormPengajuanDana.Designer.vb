<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPengajuanDana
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
        dgvPengajuanDana = New DataGridView()
        cmbStatus = New ComboBox()
        txtNominal = New TextBox()
        txtNamaKegiatan = New TextBox()
        txtIdOrmawa = New TextBox()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        txtIdPengajuan = New TextBox()
        btnReset = New Button()
        btnHapus = New Button()
        btnEdit = New Button()
        btnTambah = New Button()
        btnCari = New Button()
        GroupBox1 = New GroupBox()
        CType(dgvPengajuanDana, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvPengajuanDana
        ' 
        dgvPengajuanDana.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPengajuanDana.Location = New Point(17, 268)
        dgvPengajuanDana.Name = "dgvPengajuanDana"
        dgvPengajuanDana.Size = New Size(660, 169)
        dgvPengajuanDana.TabIndex = 99
        ' 
        ' cmbStatus
        ' 
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"Disetujui", "Ditolak", "Proses"})
        cmbStatus.Location = New Point(156, 212)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(228, 23)
        cmbStatus.TabIndex = 95
        ' 
        ' txtNominal
        ' 
        txtNominal.Location = New Point(156, 176)
        txtNominal.Name = "txtNominal"
        txtNominal.Size = New Size(228, 23)
        txtNominal.TabIndex = 94
        ' 
        ' txtNamaKegiatan
        ' 
        txtNamaKegiatan.Location = New Point(156, 140)
        txtNamaKegiatan.Name = "txtNamaKegiatan"
        txtNamaKegiatan.Size = New Size(228, 23)
        txtNamaKegiatan.TabIndex = 93
        ' 
        ' txtIdOrmawa
        ' 
        txtIdOrmawa.Location = New Point(156, 105)
        txtIdOrmawa.Name = "txtIdOrmawa"
        txtIdOrmawa.Size = New Size(228, 23)
        txtIdOrmawa.TabIndex = 91
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F)
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(17, 212)
        Label6.Name = "Label6"
        Label6.Size = New Size(128, 21)
        Label6.TabIndex = 87
        Label6.Text = "Status Pengajuan"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(17, 176)
        Label5.Name = "Label5"
        Label5.Size = New Size(70, 21)
        Label5.TabIndex = 86
        Label5.Text = "Nominal"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(17, 140)
        Label4.Name = "Label4"
        Label4.Size = New Size(116, 21)
        Label4.TabIndex = 85
        Label4.Text = "Nama Kegiatan"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(17, 105)
        Label3.Name = "Label3"
        Label3.Size = New Size(87, 21)
        Label3.TabIndex = 84
        Label3.Text = "Id Ormawa"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(17, 70)
        Label2.Name = "Label2"
        Label2.Size = New Size(99, 21)
        Label2.TabIndex = 83
        Label2.Text = "Id Pengajuan"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(17, 10)
        Label1.Name = "Label1"
        Label1.Size = New Size(350, 37)
        Label1.TabIndex = 81
        Label1.Text = "FORM PENGAJUAN DANA"
        ' 
        ' txtIdPengajuan
        ' 
        txtIdPengajuan.Location = New Point(156, 70)
        txtIdPengajuan.Name = "txtIdPengajuan"
        txtIdPengajuan.Size = New Size(228, 23)
        txtIdPengajuan.TabIndex = 100
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(556, 149)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(104, 35)
        btnReset.TabIndex = 105
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(422, 149)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(104, 35)
        btnHapus.TabIndex = 104
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(556, 93)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(104, 35)
        btnEdit.TabIndex = 103
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(422, 93)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(104, 35)
        btnTambah.TabIndex = 102
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(496, 207)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(86, 37)
        btnCari.TabIndex = 101
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Location = New Point(405, 65)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(272, 197)
        GroupBox1.TabIndex = 106
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' FormPengajuanDana
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(700, 450)
        Controls.Add(btnReset)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(btnTambah)
        Controls.Add(btnCari)
        Controls.Add(GroupBox1)
        Controls.Add(txtIdPengajuan)
        Controls.Add(dgvPengajuanDana)
        Controls.Add(cmbStatus)
        Controls.Add(txtNominal)
        Controls.Add(txtNamaKegiatan)
        Controls.Add(txtIdOrmawa)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "FormPengajuanDana"
        Text = "FormPengajuanDana"
        CType(dgvPengajuanDana, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvPengajuanDana As DataGridView
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents txtNominal As TextBox
    Friend WithEvents txtNamaKegiatan As TextBox
    Friend WithEvents txtIdOrmawa As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtIdPengajuan As TextBox
    Friend WithEvents btnReset As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnCari As Button
    Friend WithEvents GroupBox1 As GroupBox
End Class
