Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
        Try
            conn.Open()
            MessageBox.Show("Connected")
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        LoadTracks()
    End Sub

    ' Insert new track
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim duration As Integer
        If Not Integer.TryParse(txtDuration.Text, duration) OrElse duration <= 0 Then
            MessageBox.Show("Duration must be a positive number.")
            Return
        End If

        Dim query As String = "INSERT INTO tracks_tbl (title, artist, genre, duration, is_deleted) VALUES (@title, @artist, @genre, @duration, 0);"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", duration)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Inserted Successfully")
                    txtTitle.Clear()
                    txtArtist.Clear()
                    cmbGenre.SelectedIndex = -1
                    txtDuration.Clear()
                End Using
            End Using
            LoadTracks()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' Display non-deleted tracks
    Private Sub LoadTracks()
        Dim query As String = "SELECT id, title, artist, genre, duration FROM tracks_tbl WHERE is_deleted = 0;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table
                If DataGridView1.Columns.Contains("id") Then
                    DataGridView1.Columns("id").Visible = False
                End If
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' Load selected row into textboxes for editing
    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txtID.Text = selectedRow.Cells("id").Value.ToString()
            txtTitle.Text = selectedRow.Cells("title").Value.ToString()
            txtArtist.Text = selectedRow.Cells("artist").Value.ToString()
            cmbGenre.Text = selectedRow.Cells("genre").Value.ToString()
            txtDuration.Text = selectedRow.Cells("duration").Value.ToString()
        End If
    End Sub

    ' Update existing track
    Private Sub ButtonUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim duration As Integer
        If Not Integer.TryParse(txtDuration.Text, duration) OrElse duration <= 0 Then
            MessageBox.Show("Duration must be a positive number.")
            Return
        End If

        Dim query As String = "UPDATE tracks_tbl SET title=@title, artist=@artist, genre=@genre, duration=@duration WHERE id=@id;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", duration)
                    cmd.Parameters.AddWithValue("@id", txtID.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Updated Successfully")
                End Using
            End Using
            LoadTracks()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' Soft delete track
    Private Sub ButtonDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrEmpty(txtID.Text) Then
            MessageBox.Show("Select a record to delete.")
            Return
        End If

        Dim query As String = "UPDATE tracks_tbl SET is_deleted=1 WHERE id=@id;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", txtID.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Deleted (Soft Delete) Successfully")
                End Using
            End Using
            LoadTracks()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' Numeric input validation for duration textbox
    Private Sub txtDuration_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDuration.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class