<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        btnDana = New Button()
        btnKas = New Button()
        btnAbsensi = New Button()
        btnKegiatan = New Button()
        btnAnggota = New Button()
        btnOrmawa = New Button()
        PanelKontenUtama = New Panel()
        SuspendLayout()
        ' 
        ' btnDana
        ' 
        btnDana.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnDana.FlatAppearance.BorderSize = 0
        btnDana.FlatStyle = FlatStyle.Flat
        btnDana.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDana.ForeColor = Color.White
        btnDana.Location = New Point(30, 371)
        btnDana.Name = "btnDana"
        btnDana.Size = New Size(166, 46)
        btnDana.TabIndex = 11
        btnDana.Text = "Pengajuan Dana"
        btnDana.UseVisualStyleBackColor = False
        ' 
        ' btnKas
        ' 
        btnKas.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnKas.FlatAppearance.BorderSize = 0
        btnKas.FlatStyle = FlatStyle.Flat
        btnKas.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnKas.ForeColor = Color.White
        btnKas.Location = New Point(30, 305)
        btnKas.Name = "btnKas"
        btnKas.Size = New Size(166, 46)
        btnKas.TabIndex = 10
        btnKas.Text = "Keuangan/Kas"
        btnKas.UseVisualStyleBackColor = False
        ' 
        ' btnAbsensi
        ' 
        btnAbsensi.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAbsensi.FlatAppearance.BorderSize = 0
        btnAbsensi.FlatStyle = FlatStyle.Flat
        btnAbsensi.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnAbsensi.ForeColor = Color.White
        btnAbsensi.Location = New Point(30, 239)
        btnAbsensi.Name = "btnAbsensi"
        btnAbsensi.Size = New Size(166, 46)
        btnAbsensi.TabIndex = 9
        btnAbsensi.Text = "Absensi"
        btnAbsensi.UseVisualStyleBackColor = False
        ' 
        ' btnKegiatan
        ' 
        btnKegiatan.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnKegiatan.FlatAppearance.BorderSize = 0
        btnKegiatan.FlatStyle = FlatStyle.Flat
        btnKegiatan.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnKegiatan.ForeColor = Color.White
        btnKegiatan.Location = New Point(30, 172)
        btnKegiatan.Name = "btnKegiatan"
        btnKegiatan.RightToLeft = RightToLeft.Yes
        btnKegiatan.Size = New Size(166, 46)
        btnKegiatan.TabIndex = 8
        btnKegiatan.Text = "Kegiatan dan Program Kerja"
        btnKegiatan.UseVisualStyleBackColor = False
        ' 
        ' btnAnggota
        ' 
        btnAnggota.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAnggota.FlatAppearance.BorderSize = 0
        btnAnggota.FlatStyle = FlatStyle.Flat
        btnAnggota.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnAnggota.ForeColor = Color.White
        btnAnggota.Location = New Point(30, 106)
        btnAnggota.Name = "btnAnggota"
        btnAnggota.Size = New Size(166, 46)
        btnAnggota.TabIndex = 7
        btnAnggota.Text = "Anggota Ormawa"
        btnAnggota.UseVisualStyleBackColor = False
        ' 
        ' btnOrmawa
        ' 
        btnOrmawa.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnOrmawa.FlatAppearance.BorderSize = 0
        btnOrmawa.FlatStyle = FlatStyle.Flat
        btnOrmawa.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnOrmawa.ForeColor = Color.White
        btnOrmawa.Location = New Point(30, 41)
        btnOrmawa.Name = "btnOrmawa"
        btnOrmawa.Size = New Size(166, 46)
        btnOrmawa.TabIndex = 6
        btnOrmawa.Text = "Ormawa"
        btnOrmawa.UseVisualStyleBackColor = False
        ' 
        ' PanelKontenUtama
        ' 
        PanelKontenUtama.Location = New Point(213, 12)
        PanelKontenUtama.Name = "PanelKontenUtama"
        PanelKontenUtama.Size = New Size(700, 450)
        PanelKontenUtama.TabIndex = 12
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GradientActiveCaption
        ClientSize = New Size(933, 483)
        Controls.Add(PanelKontenUtama)
        Controls.Add(btnDana)
        Controls.Add(btnKas)
        Controls.Add(btnAbsensi)
        Controls.Add(btnKegiatan)
        Controls.Add(btnAnggota)
        Controls.Add(btnOrmawa)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnDana As Button
    Friend WithEvents btnKas As Button
    Friend WithEvents btnAbsensi As Button
    Friend WithEvents btnKegiatan As Button
    Friend WithEvents btnAnggota As Button
    Friend WithEvents btnOrmawa As Button
    Friend WithEvents PanelKontenUtama As Panel
End Class
