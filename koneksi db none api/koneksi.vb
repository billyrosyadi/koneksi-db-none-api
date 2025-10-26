Imports MySql.Data.MySqlClient

Module koneksi
    Public conn As MySqlConnection
    Public cmd As MySqlCommand
    Public rd As MySqlDataReader
    Public da As MySqlDataAdapter
    Public ds As DataSet
    Public str As String

    Sub Bukakoneksi()
        Try
            Dim str As String = "
                                   server=192.168.68.125;
                                   port=3306;
                                   user id=webserver2;
                                   password=087712672711;
                                   database=db_latihan
                                   "
            conn = New MySqlConnection(str)
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Module
