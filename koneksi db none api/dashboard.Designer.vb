<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dashboard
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
        GroupBox1 = New GroupBox()
        Button2 = New Button()
        Button1 = New Button()
        txtJurusan = New ComboBox()
        txtDate = New DateTimePicker()
        txtJK = New ComboBox()
        txtEmail = New TextBox()
        txtAlamat = New TextBox()
        txtNama = New TextBox()
        txtNIM = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        dgvMahasiswa = New DataGridView()
        Button3 = New Button()
        GroupBox1.SuspendLayout()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Button3)
        GroupBox1.Controls.Add(Button2)
        GroupBox1.Controls.Add(Button1)
        GroupBox1.Controls.Add(txtJurusan)
        GroupBox1.Controls.Add(txtDate)
        GroupBox1.Controls.Add(txtJK)
        GroupBox1.Controls.Add(txtEmail)
        GroupBox1.Controls.Add(txtAlamat)
        GroupBox1.Controls.Add(txtNama)
        GroupBox1.Controls.Add(txtNIM)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(13, 16)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1040, 286)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "tabel daftar mahasiswa"
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(736, 180)
        Button2.Name = "Button2"
        Button2.Size = New Size(94, 29)
        Button2.TabIndex = 15
        Button2.Text = "Update"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(636, 180)
        Button1.Name = "Button1"
        Button1.Size = New Size(94, 29)
        Button1.TabIndex = 14
        Button1.Text = "Tambah"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' txtJurusan
        ' 
        txtJurusan.FormattingEnabled = True
        txtJurusan.Items.AddRange(New Object() {"Teknik Informatika", "Sistem Informasi", "Teknik Keperawatan", "Sastra Kedokteran", "Sastra Pertanian", "Teknik Peerhutanan", "Ekologi pertambangan"})
        txtJurusan.Location = New Point(777, 109)
        txtJurusan.Name = "txtJurusan"
        txtJurusan.Size = New Size(151, 28)
        txtJurusan.TabIndex = 13
        ' 
        ' txtDate
        ' 
        txtDate.Location = New Point(777, 71)
        txtDate.Name = "txtDate"
        txtDate.Size = New Size(250, 27)
        txtDate.TabIndex = 1
        ' 
        ' txtJK
        ' 
        txtJK.FormattingEnabled = True
        txtJK.Items.AddRange(New Object() {"laki-laki", "perempuan"})
        txtJK.Location = New Point(777, 33)
        txtJK.Name = "txtJK"
        txtJK.Size = New Size(151, 28)
        txtJK.TabIndex = 12
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(106, 141)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(317, 27)
        txtEmail.TabIndex = 11
        ' 
        ' txtAlamat
        ' 
        txtAlamat.Location = New Point(106, 106)
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(317, 27)
        txtAlamat.TabIndex = 10
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(106, 68)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(317, 27)
        txtNama.TabIndex = 9
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(106, 30)
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(317, 27)
        txtNIM.TabIndex = 8
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(636, 109)
        Label7.Name = "Label7"
        Label7.Size = New Size(57, 20)
        Label7.TabIndex = 6
        Label7.Text = "Jurusan"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(636, 71)
        Label6.Name = "Label6"
        Label6.Size = New Size(97, 20)
        Label6.TabIndex = 5
        Label6.Text = "Tanggal Lahir"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(636, 33)
        Label5.Name = "Label5"
        Label5.Size = New Size(95, 20)
        Label5.TabIndex = 4
        Label5.Text = "jenis kelamin"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(16, 141)
        Label4.Name = "Label4"
        Label4.Size = New Size(46, 20)
        Label4.TabIndex = 3
        Label4.Text = "Email"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(16, 109)
        Label3.Name = "Label3"
        Label3.Size = New Size(57, 20)
        Label3.TabIndex = 2
        Label3.Text = "Alamat"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(16, 71)
        Label2.Name = "Label2"
        Label2.Size = New Size(49, 20)
        Label2.TabIndex = 1
        Label2.Text = "Nama"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(16, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(37, 20)
        Label1.TabIndex = 0
        Label1.Text = "NIM"
        ' 
        ' dgvMahasiswa
        ' 
        dgvMahasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMahasiswa.Location = New Point(13, 308)
        dgvMahasiswa.Name = "dgvMahasiswa"
        dgvMahasiswa.RowHeadersWidth = 51
        dgvMahasiswa.Size = New Size(1040, 342)
        dgvMahasiswa.TabIndex = 15
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(836, 180)
        Button3.Name = "Button3"
        Button3.Size = New Size(94, 29)
        Button3.TabIndex = 16
        Button3.Text = "Delete"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' dashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1059, 651)
        Controls.Add(dgvMahasiswa)
        Controls.Add(GroupBox1)
        Name = "dashboard"
        Text = "dashboard"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents txtJurusan As ComboBox
    Friend WithEvents txtDate As DateTimePicker
    Friend WithEvents txtJK As ComboBox
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
