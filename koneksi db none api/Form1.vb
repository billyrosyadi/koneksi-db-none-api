Imports MySql.Data.MySqlClient

Public Class Form1


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Bukakoneksi()

        Try
            Dim query As String = "
                                    Select * from tbl_user
                                    where username = @user and password = @pass
                                   "
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@user", TextUser.Text)
            cmd.Parameters.AddWithValue("@pass", TextPass.Text)

            rd = cmd.ExecuteReader()
            If rd.HasRows Then
                MsgBox("Login Berhasil", MsgBoxStyle.Information, "Sukses")
                dashboard.Show()
                Me.Hide()
            Else
                MsgBox("Login gagal", MsgBoxStyle.Information, "gagal")
            End If
        Catch ex As Exception
            MsgBox("Login error: " & ex.Message, MsgBoxStyle.Information, "error")
        End Try
    End Sub
End Class
