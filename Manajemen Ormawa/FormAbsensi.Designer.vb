<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAbsensi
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
        dgvAbsensi = New DataGridView()
        cmbStatus = New ComboBox()
        txtIdAnggota = New TextBox()
        txtIdKegiatan = New TextBox()
        txtIdAbsensi = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btnReset = New Button()
        btnHapus = New Button()
        btnEdit = New Button()
        btnTambah = New Button()
        btnCari = New Button()
        GroupBox1 = New GroupBox()
        CType(dgvAbsensi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvAbsensi
        ' 
        dgvAbsensi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAbsensi.Location = New Point(20, 274)
        dgvAbsensi.Name = "dgvAbsensi"
        dgvAbsensi.Size = New Size(660, 161)
        dgvAbsensi.TabIndex = 79
        ' 
        ' cmbStatus
        ' 
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"Hadir", "Izin", "Alpha"})
        cmbStatus.Location = New Point(20, 245)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(373, 23)
        cmbStatus.TabIndex = 75
        ' 
        ' txtIdAnggota
        ' 
        txtIdAnggota.Location = New Point(20, 197)
        txtIdAnggota.Name = "txtIdAnggota"
        txtIdAnggota.Size = New Size(373, 23)
        txtIdAnggota.TabIndex = 74
        ' 
        ' txtIdKegiatan
        ' 
        txtIdKegiatan.Location = New Point(20, 145)
        txtIdKegiatan.Name = "txtIdKegiatan"
        txtIdKegiatan.Size = New Size(373, 23)
        txtIdKegiatan.TabIndex = 73
        ' 
        ' txtIdAbsensi
        ' 
        txtIdAbsensi.Location = New Point(20, 99)
        txtIdAbsensi.Name = "txtIdAbsensi"
        txtIdAbsensi.Size = New Size(373, 23)
        txtIdAbsensi.TabIndex = 71
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(153, 221)
        Label5.Name = "Label5"
        Label5.Size = New Size(110, 21)
        Label5.TabIndex = 66
        Label5.Text = "Status Absensi"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(163, 169)
        Label4.Name = "Label4"
        Label4.Size = New Size(86, 21)
        Label4.TabIndex = 65
        Label4.Text = "Id Anggota"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(161, 119)
        Label3.Name = "Label3"
        Label3.Size = New Size(87, 21)
        Label3.TabIndex = 64
        Label3.Text = "Id Kegiatan"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(165, 75)
        Label2.Name = "Label2"
        Label2.Size = New Size(81, 21)
        Label2.TabIndex = 63
        Label2.Text = "Id Absensi"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(249, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(212, 37)
        Label1.TabIndex = 61
        Label1.Text = "FORM ABSENSI"
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(559, 155)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(104, 35)
        btnReset.TabIndex = 84
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(425, 155)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(104, 35)
        btnHapus.TabIndex = 83
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(559, 99)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(104, 35)
        btnEdit.TabIndex = 82
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(425, 99)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(104, 35)
        btnTambah.TabIndex = 81
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(499, 213)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(86, 37)
        btnCari.TabIndex = 80
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Location = New Point(408, 71)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(272, 197)
        GroupBox1.TabIndex = 85
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' FormAbsensi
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
        Controls.Add(dgvAbsensi)
        Controls.Add(cmbStatus)
        Controls.Add(txtIdAnggota)
        Controls.Add(txtIdKegiatan)
        Controls.Add(txtIdAbsensi)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "FormAbsensi"
        Text = "FormAbsensi"
        CType(dgvAbsensi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvAbsensi As DataGridView
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents txtIdAnggota As TextBox
    Friend WithEvents txtIdKegiatan As TextBox
    Friend WithEvents txtIdAbsensi As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnReset As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnCari As Button
    Friend WithEvents GroupBox1 As GroupBox
End Class
