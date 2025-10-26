Imports MySql.Data.MySqlClient
Public Class dashboard

    Private Sub tampilData()
        Bukakoneksi()
        Try
            Dim vData As New MySqlDataAdapter("
                                            SELECT  
                                            * 
                                            FROM 
                                            tbl_mahasiswa
                                            ", conn)
            Dim ds As New DataSet()
            vData.Fill(ds, "mahasiswa")
            dgvMahasiswa.DataSource = ds.Tables("mahasiswa")
        Catch ex As Exception
            MsgBox("data gagal di tampilkan" & ex.Message, MsgBoxStyle.Information)
        End Try
    End Sub

    Private Sub ClearForm()
        txtNIM.Clear()
        txtNama.Clear()
        txtAlamat.Clear()
        txtEmail.Clear()
        txtDate.Value = DateTime.Now
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Bukakoneksi()

        Try
            Dim query = "
                                    INSERT INTO 
                                        `tbl_mahasiswa`
                                    (
                                        `id`, 
                                        `nim`, 
                                        `nama`, 
                                        `alamat`, 
                                        `email`, 
                                        `jenis_kelamin`, 
                                        `tgl_lahir`, 
                                        `jurusan`
                                    ) 
                               VALUES
                                    (
                                        NULL, 
                                        @nim, 
                                        @nama, 
                                        @alamat, 
                                        @email, 
                                        @jenis_kelamin, 
                                        @tgl_lahir, 
                                        @jurusan
                                    )
                                    "
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nim", txtNIM.Text)
                cmd.Parameters.AddWithValue("@nama", txtNama.Text)
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text)
                cmd.Parameters.AddWithValue("@email", txtEmail.Text)
                cmd.Parameters.AddWithValue("@jenis_kelamin", txtJK.Text)
                cmd.Parameters.AddWithValue("@tgl_lahir", txtDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@jurusan", txtJurusan.Text)
                Dim result = cmd.ExecuteNonQuery
                If result > 0 Then
                    MsgBox("Data Berhasil Disimpan", MsgBoxStyle.Information, "Sukses")
                Else
                    MsgBox("Data Gagal Disimpan", MsgBoxStyle.Critical, "Gagal")
                End If
            End Using
            tampilData()
            ClearForm()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tampilData()
    End Sub

    Private Sub dgvMahasiswa_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMahasiswa.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvMahasiswa.Rows(e.RowIndex)
            txtNIM.Text = row.Cells("nim").Value.ToString()
            txtNama.Text = row.Cells("nama").Value.ToString()
            txtAlamat.Text = row.Cells("alamat").Value.ToString()
            txtEmail.Text = row.Cells("email").Value.ToString()
            txtJK.Text = row.Cells("jenis_kelamin").Value.ToString()
            txtDate.Value = Convert.ToDateTime(row.Cells("tgl_lahir").Value)
            txtJurusan.Text = row.Cells("jurusan").Value.ToString()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Bukakoneksi()

        Try
            Dim query = "
                                    UPDATE 
                                        `tbl_mahasiswa`
                                    SET
                                        `nama` = @nama,
                                        `alamat` = @alamat,
                                        `email` = @email,
                                        `jenis_kelamin` = @jenis_kelamin,
                                        `tgl_lahir` = @tgl_lahir,
                                        `jurusan` = @jurusan
                                    WHERE 
                                        `nim` = @nim
                                    "
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nim", txtNIM.Text)
                cmd.Parameters.AddWithValue("@nama", txtNama.Text)
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text)
                cmd.Parameters.AddWithValue("@email", txtEmail.Text)
                cmd.Parameters.AddWithValue("@jenis_kelamin", txtJK.Text)
                cmd.Parameters.AddWithValue("@tgl_lahir", txtDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@jurusan", txtJurusan.Text)
                cmd.ExecuteNonQuery()

            End Using

            MsgBox("Data Berhasil Diupdate", MsgBoxStyle.Information)
            tampilData()
            ClearForm()

        Catch ex As Exception
            MsgBox("Data Gagal Diupdate: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Bukakoneksi()
        Try
            Dim query As String = "
                                    DELETE FROM 
                                        `tbl_mahasiswa`
                                    WHERE 
                                        `nim` = @nim
                                    "
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nim", txtNIM.Text)
                cmd.ExecuteNonQuery()
            End Using
            MsgBox("Data Berhasil Dihapus", MsgBoxStyle.Information)
            tampilData()
            ClearForm()
        Catch ex As Exception
            MsgBox("Data Gagal Dihapus: " & ex.Message, MsgBoxStyle.Critical)
        End Try

    End Sub
End Class