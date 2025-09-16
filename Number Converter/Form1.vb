Public Class Form1
    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Try
            Dim number As Integer = Integer.Parse(txtInput.Text.Trim())
            lblResult.Text = "Converted number: " & number.ToString()
        Catch ex As FormatException
            lblResult.Text = "Invalid input! Please enter a valid number."
        End Try
    End Sub
End Class
