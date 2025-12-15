<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormOrmawa
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        btnCari = New Button()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        cbJenis = New ComboBox()
        txtNama = New TextBox()
        txtDeskripsi = New RichTextBox()
        txtEmail = New TextBox()
        txtTelp = New TextBox()
        cbStatus = New ComboBox()
        txtLogo = New TextBox()
        btnTambah = New Button()
        btnReset = New Button()
        dgvOrmawa = New DataGridView()
        Label9 = New Label()
        txtIdOrmawa = New TextBox()
        btnEdit = New Button()
        btnHapus = New Button()
        CType(dgvOrmawa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(25, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(386, 46)
        Label1.TabIndex = 1
        Label1.Text = "FORM DATA ORMAWA"
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(681, 15)
        btnCari.Margin = New Padding(3, 4, 3, 4)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(98, 49)
        btnCari.TabIndex = 2
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(25, 139)
        Label2.Name = "Label2"
        Label2.Size = New Size(131, 28)
        Label2.TabIndex = 3
        Label2.Text = "Jenis Ormawa"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(25, 177)
        Label3.Name = "Label3"
        Label3.Size = New Size(142, 28)
        Label3.TabIndex = 4
        Label3.Text = "Nama Ormawa"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(25, 216)
        Label4.Name = "Label4"
        Label4.Size = New Size(91, 28)
        Label4.TabIndex = 5
        Label4.Text = "Deskripsi"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(25, 323)
        Label5.Name = "Label5"
        Label5.Size = New Size(59, 28)
        Label5.TabIndex = 6
        Label5.Text = "Email"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F)
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(25, 361)
        Label6.Name = "Label6"
        Label6.Size = New Size(79, 28)
        Label6.TabIndex = 7
        Label6.Text = "No Telp"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(25, 399)
        Label7.Name = "Label7"
        Label7.Size = New Size(65, 28)
        Label7.TabIndex = 8
        Label7.Text = "Status"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(435, 399)
        Label8.Name = "Label8"
        Label8.Size = New Size(57, 28)
        Label8.TabIndex = 9
        Label8.Text = "Logo"
        ' 
        ' cbJenis
        ' 
        cbJenis.DropDownStyle = ComboBoxStyle.DropDownList
        cbJenis.FormattingEnabled = True
        cbJenis.Items.AddRange(New Object() {"UKM", "BEM", "DPM", "HMPS", "HMJ"})
        cbJenis.Location = New Point(166, 139)
        cbJenis.Margin = New Padding(3, 4, 3, 4)
        cbJenis.Name = "cbJenis"
        cbJenis.Size = New Size(613, 28)
        cbJenis.TabIndex = 10
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(166, 177)
        txtNama.Margin = New Padding(3, 4, 3, 4)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(613, 27)
        txtNama.TabIndex = 11
        ' 
        ' txtDeskripsi
        ' 
        txtDeskripsi.Location = New Point(166, 216)
        txtDeskripsi.Margin = New Padding(3, 4, 3, 4)
        txtDeskripsi.Name = "txtDeskripsi"
        txtDeskripsi.Size = New Size(613, 99)
        txtDeskripsi.TabIndex = 12
        txtDeskripsi.Text = ""
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(166, 323)
        txtEmail.Margin = New Padding(3, 4, 3, 4)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(613, 27)
        txtEmail.TabIndex = 13
        ' 
        ' txtTelp
        ' 
        txtTelp.Location = New Point(166, 361)
        txtTelp.Margin = New Padding(3, 4, 3, 4)
        txtTelp.Name = "txtTelp"
        txtTelp.Size = New Size(613, 27)
        txtTelp.TabIndex = 14
        ' 
        ' cbStatus
        ' 
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cbStatus.FormattingEnabled = True
        cbStatus.Location = New Point(166, 396)
        cbStatus.Margin = New Padding(3, 4, 3, 4)
        cbStatus.Name = "cbStatus"
        cbStatus.Size = New Size(263, 28)
        cbStatus.TabIndex = 15
        ' 
        ' txtLogo
        ' 
        txtLogo.Location = New Point(494, 396)
        txtLogo.Margin = New Padding(3, 4, 3, 4)
        txtLogo.Name = "txtLogo"
        txtLogo.Size = New Size(285, 27)
        txtLogo.TabIndex = 16
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(166, 433)
        btnTambah.Margin = New Padding(3, 4, 3, 4)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(102, 31)
        btnTambah.TabIndex = 17
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(678, 435)
        btnReset.Margin = New Padding(3, 4, 3, 4)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(102, 31)
        btnReset.TabIndex = 18
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' dgvOrmawa
        ' 
        dgvOrmawa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvOrmawa.Location = New Point(25, 472)
        dgvOrmawa.Margin = New Padding(3, 4, 3, 4)
        dgvOrmawa.Name = "dgvOrmawa"
        dgvOrmawa.RowHeadersWidth = 51
        dgvOrmawa.Size = New Size(754, 112)
        dgvOrmawa.TabIndex = 19
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12F)
        Label9.ForeColor = SystemColors.ButtonHighlight
        Label9.Location = New Point(25, 103)
        Label9.Name = "Label9"
        Label9.Size = New Size(107, 28)
        Label9.TabIndex = 20
        Label9.Text = "Id Ormawa"
        ' 
        ' txtIdOrmawa
        ' 
        txtIdOrmawa.Location = New Point(166, 103)
        txtIdOrmawa.Margin = New Padding(3, 4, 3, 4)
        txtIdOrmawa.Name = "txtIdOrmawa"
        txtIdOrmawa.Size = New Size(613, 27)
        txtIdOrmawa.TabIndex = 21
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(328, 435)
        btnEdit.Margin = New Padding(3, 4, 3, 4)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(102, 31)
        btnEdit.TabIndex = 22
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(494, 435)
        btnHapus.Margin = New Padding(3, 4, 3, 4)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(102, 31)
        btnHapus.TabIndex = 23
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' FormOrmawa
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(807, 600)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(txtIdOrmawa)
        Controls.Add(Label9)
        Controls.Add(dgvOrmawa)
        Controls.Add(btnReset)
        Controls.Add(btnTambah)
        Controls.Add(txtLogo)
        Controls.Add(cbStatus)
        Controls.Add(txtTelp)
        Controls.Add(txtEmail)
        Controls.Add(txtDeskripsi)
        Controls.Add(txtNama)
        Controls.Add(cbJenis)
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
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "FormOrmawa"
        Text = "FormOrmawa"
        CType(dgvOrmawa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents btnCari As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents cbJenis As ComboBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtDeskripsi As RichTextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtTelp As TextBox
    Friend WithEvents cbStatus As ComboBox
    Friend WithEvents txtLogo As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents dgvOrmawa As DataGridView
    Friend WithEvents Label9 As Label
    Friend WithEvents txtIdOrmawa As TextBox
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button

End Class
