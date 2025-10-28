Public Class Form1

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Dim artName As New List(Of String) From {txtTitle.Text}
        Dim artistName As New List(Of String) From {txtArtistName.Text}
        Dim artworkPrice As New List(Of Integer) From {txtPrice.Text.ToString}
        Dim artworkCategory As New List(Of String) From {cbCategory.SelectedItem}

        For Each list In artName
            ListView1.Items.Add(list)
        Next

        For Each list In artistName
            ListView1.Items.Add(list)
        Next

        For Each list In artworkPrice
            ListView1.Items.Add(list)
        Next

        For Each list In artworkCategory
            ListView1.Items.Add(list)
        Next

        Label1.Text = "Total Artwork: "
        Label2.Text = "Average Price: "
        Label3.Text = "Highest Priced Artwork: "
        Label4.Text = "Lowest Priced Artwork: "
        Label5.Text = "Category Breakdown: "


    End Sub


End Class
