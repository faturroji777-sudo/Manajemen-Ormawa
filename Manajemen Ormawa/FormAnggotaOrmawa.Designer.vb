<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAnggotaOrmawa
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
        dgvAnggotaOrmawa = New DataGridView()
        btnTambah = New Button()
        txtJabatan = New TextBox()
        txtNamaAnggota = New TextBox()
        txtIdOrmawa = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        btnCari = New Button()
        Label1 = New Label()
        txtNim = New TextBox()
        txtPeriode = New TextBox()
        btnEdit = New Button()
        btnHapus = New Button()
        btnReset = New Button()
        txtIdAnggota = New TextBox()
        GroupBox1 = New GroupBox()
        CType(dgvAnggotaOrmawa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvAnggotaOrmawa
        ' 
        dgvAnggotaOrmawa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAnggotaOrmawa.Location = New Point(24, 365)
        dgvAnggotaOrmawa.Margin = New Padding(3, 4, 3, 4)
        dgvAnggotaOrmawa.Name = "dgvAnggotaOrmawa"
        dgvAnggotaOrmawa.RowHeadersWidth = 51
        dgvAnggotaOrmawa.Size = New Size(754, 219)
        dgvAnggotaOrmawa.TabIndex = 39
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(483, 116)
        btnTambah.Margin = New Padding(3, 4, 3, 4)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(119, 47)
        btnTambah.TabIndex = 37
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' txtJabatan
        ' 
        txtJabatan.Location = New Point(165, 259)
        txtJabatan.Margin = New Padding(3, 4, 3, 4)
        txtJabatan.Name = "txtJabatan"
        txtJabatan.Size = New Size(277, 27)
        txtJabatan.TabIndex = 34
        ' 
        ' txtNamaAnggota
        ' 
        txtNamaAnggota.Location = New Point(165, 220)
        txtNamaAnggota.Margin = New Padding(3, 4, 3, 4)
        txtNamaAnggota.Name = "txtNamaAnggota"
        txtNamaAnggota.Size = New Size(277, 27)
        txtNamaAnggota.TabIndex = 33
        ' 
        ' txtIdOrmawa
        ' 
        txtIdOrmawa.Location = New Point(165, 143)
        txtIdOrmawa.Margin = New Padding(3, 4, 3, 4)
        txtIdOrmawa.Name = "txtIdOrmawa"
        txtIdOrmawa.Size = New Size(277, 27)
        txtIdOrmawa.TabIndex = 31
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(24, 297)
        Label7.Name = "Label7"
        Label7.Size = New Size(78, 28)
        Label7.TabIndex = 28
        Label7.Text = "Periode"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F)
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(24, 259)
        Label6.Name = "Label6"
        Label6.Size = New Size(79, 28)
        Label6.TabIndex = 27
        Label6.Text = "Jabatan"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(24, 220)
        Label5.Name = "Label5"
        Label5.Size = New Size(146, 28)
        Label5.TabIndex = 26
        Label5.Text = "Nama Anggota"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(24, 181)
        Label4.Name = "Label4"
        Label4.Size = New Size(50, 28)
        Label4.TabIndex = 25
        Label4.Text = "NIM"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(24, 143)
        Label3.Name = "Label3"
        Label3.Size = New Size(107, 28)
        Label3.TabIndex = 24
        Label3.Text = "Id Ormawa"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(24, 107)
        Label2.Name = "Label2"
        Label2.Size = New Size(111, 28)
        Label2.TabIndex = 23
        Label2.Text = "Id Anggota"
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(568, 268)
        btnCari.Margin = New Padding(3, 4, 3, 4)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(98, 49)
        btnCari.TabIndex = 22
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(194, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(464, 46)
        Label1.TabIndex = 21
        Label1.Text = "FORM ANGGOTA ORMAWA"
        ' 
        ' txtNim
        ' 
        txtNim.Location = New Point(165, 181)
        txtNim.Margin = New Padding(3, 4, 3, 4)
        txtNim.Name = "txtNim"
        txtNim.Size = New Size(277, 27)
        txtNim.TabIndex = 40
        ' 
        ' txtPeriode
        ' 
        txtPeriode.Location = New Point(165, 297)
        txtPeriode.Margin = New Padding(3, 4, 3, 4)
        txtPeriode.Name = "txtPeriode"
        txtPeriode.Size = New Size(277, 27)
        txtPeriode.TabIndex = 41
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(637, 116)
        btnEdit.Margin = New Padding(3, 4, 3, 4)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(119, 47)
        btnEdit.TabIndex = 42
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(483, 191)
        btnHapus.Margin = New Padding(3, 4, 3, 4)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(119, 47)
        btnHapus.TabIndex = 43
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(637, 191)
        btnReset.Margin = New Padding(3, 4, 3, 4)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(119, 47)
        btnReset.TabIndex = 44
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' txtIdAnggota
        ' 
        txtIdAnggota.Location = New Point(165, 104)
        txtIdAnggota.Margin = New Padding(3, 4, 3, 4)
        txtIdAnggota.Name = "txtIdAnggota"
        txtIdAnggota.Size = New Size(277, 27)
        txtIdAnggota.TabIndex = 45
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Location = New Point(464, 79)
        GroupBox1.Margin = New Padding(3, 4, 3, 4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 4, 3, 4)
        GroupBox1.Size = New Size(311, 263)
        GroupBox1.TabIndex = 46
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' FormAnggotaOrmawa
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(800, 600)
        Controls.Add(txtIdAnggota)
        Controls.Add(btnReset)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(txtPeriode)
        Controls.Add(txtNim)
        Controls.Add(dgvAnggotaOrmawa)
        Controls.Add(btnTambah)
        Controls.Add(txtJabatan)
        Controls.Add(txtNamaAnggota)
        Controls.Add(txtIdOrmawa)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(btnCari)
        Controls.Add(Label1)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 4, 3, 4)
        Name = "FormAnggotaOrmawa"
        Text = "FormAnggotaOrmawa"
        CType(dgvAnggotaOrmawa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvAnggotaOrmawa As DataGridView
    Friend WithEvents btnTambah As Button
    Friend WithEvents txtJabatan As TextBox
    Friend WithEvents txtNamaAnggota As TextBox
    Friend WithEvents txtIdOrmawa As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnCari As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtNim As TextBox
    Friend WithEvents txtPeriode As TextBox
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents txtIdAnggota As TextBox
    Friend WithEvents GroupBox1 As GroupBox

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub txtIdAnggota_TextChanged(sender As Object, e As EventArgs) Handles txtIdAnggota.TextChanged

    End Sub

    Private Sub txtIdOrmawa_TextChanged(sender As Object, e As EventArgs) Handles txtIdOrmawa.TextChanged

    End Sub
End Class
