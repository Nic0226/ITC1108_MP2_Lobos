Imports System.IO
Public Class Form1
    Dim words(,) As String = {{"science"}, {"sense"}, {"scene"}, {"niece"}, {"since"}, {"seen"}, {"nice"}, {"ice"}, {"see"}}
    Dim CapWords(,) As String = {{"SCIENCE"}, {"SENSE"}, {"SCENE"}, {"NIECE"}, {"SINCE"}, {"SEEN"}, {"NICE"}, {"ICE"}, {"SEE"}}

    Private Sub txtAnswer_TextChanged(sender As Object, e As EventArgs) Handles txtAnswer.TextChanged





    End Sub

    Private Sub btnSubmitAnswer_Click(sender As Object, e As EventArgs)



    End Sub


    Private Sub txtAnswer_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAnswer.KeyDown
        Dim congratulation As DialogResult

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If txtAnswer.Text <> "" Then
                If IsNumeric(txtAnswer.Text) Then
                    lblsign.ForeColor = Color.Red
                    lblsign.Text = ""
                    lblsign.Text &= "Answer should be letter!"
                Else

                    If String.Compare(txtAnswer.Text, CapWords(0, 0), True) Or String.Compare(txtAnswer.Text, words(0, 0), True) Then
                        If String.Compare(txtAnswer.Text, CapWords(1, 0), True) Or String.Compare(txtAnswer.Text, words(1, 0), True) Then
                            If String.Compare(txtAnswer.Text, CapWords(2, 0), True) Or String.Compare(txtAnswer.Text, words(2, 0), True) Then
                                If String.Compare(txtAnswer.Text, CapWords(3, 0), True) Or String.Compare(txtAnswer.Text, words(3, 0), True) Then
                                    If String.Compare(txtAnswer.Text, CapWords(4, 0), True) Or String.Compare(txtAnswer.Text, words(4, 0), True) Then
                                        If String.Compare(txtAnswer.Text, CapWords(5, 0), True) Or String.Compare(txtAnswer.Text, words(5, 0), True) Then
                                            If String.Compare(txtAnswer.Text, CapWords(6, 0), True) Or String.Compare(txtAnswer.Text, words(6, 0), True) Then
                                                If String.Compare(txtAnswer.Text, CapWords(7, 0), True) Or String.Compare(txtAnswer.Text, words(7, 0), True) Then
                                                    If String.Compare(txtAnswer.Text, CapWords(8, 0), True) Or String.Compare(txtAnswer.Text, words(8, 0), True) Then
                                                        lblsign.ForeColor = Color.Red
                                                        lblsign.Text = ""
                                                        lblsign.Text &= "The Word doesn't exist!"
                                                    Else
                                                        If txtseeS.Text.Length = 1 And txtseeE.Text.Length = 1 Then
                                                            lblsign.ForeColor = Color.Red
                                                            lblsign.Text = ""
                                                            lblsign.Text &= "Answer already found!"

                                                        Else
                                                            txtseeS.Text &= "S"
                                                            txticeE.Text = ""
                                                            txticeE.Text &= "E"
                                                            txtseeE.Text &= "E"
                                                            lblsign.ForeColor = Color.Green
                                                            lblsign.Text = ""
                                                            lblsign.Text &= "You found one!"
                                                        End If
                                                    End If
                                                Else
                                                    If txticeC.Text.Length = 1 Then
                                                        lblsign.ForeColor = Color.Red
                                                        lblsign.Text = ""
                                                        lblsign.Text &= "Answer already found!"

                                                    Else
                                                        txtniceI.Text = ""
                                                        txtniceI.Text &= "I"
                                                        txticeC.Text &= "C"
                                                        txticeE.Text = ""
                                                        txticeE.Text &= "E"
                                                        lblsign.ForeColor = Color.Green
                                                        lblsign.Text = ""
                                                        lblsign.Text &= "You found one!"
                                                    End If
                                                End If
                                            Else
                                                If txtniceC.Text.Length = 1 And txtniceE.Text.Length = 1 Then
                                                    lblsign.ForeColor = Color.Red
                                                    lblsign.Text = ""
                                                    lblsign.Text &= "Answer already found!"

                                                Else
                                                    txtseenN.Text = ""
                                                    txtseenN.Text &= "N"
                                                    txtniceI.Text = ""
                                                    txtniceI.Text &= "I"
                                                    txtniceC.Text &= "C"
                                                    txtniceE.Text &= "E"
                                                    lblsign.ForeColor = Color.Green
                                                    lblsign.Text = ""
                                                    lblsign.Text &= "You found one!"
                                                End If
                                            End If
                                        Else
                                            If txtseenE2.Text.Length = 1 And txtseenE.Text.Length = 1 Then
                                                lblsign.ForeColor = Color.Red
                                                lblsign.Text = ""
                                                lblsign.Text &= "Answer already found!"

                                            Else
                                                txtsinceS.Text = ""
                                                txtsinceS.Text &= "S"
                                                txtseenE.Text &= "E"
                                                txtseenE2.Text &= "E"
                                                txtseenN.Text = ""
                                                txtseenN.Text &= "N"
                                                lblsign.ForeColor = Color.Green
                                                lblsign.Text = ""
                                                lblsign.Text &= "You found one!"
                                            End If
                                        End If
                                    Else
                                        If txtsinceI.Text.Length = 1 And txtsinceE.Text.Length = 1 And txtsinceN.Text.Length = 1 Then
                                            lblsign.ForeColor = Color.Red
                                            lblsign.Text = ""
                                            lblsign.Text &= "Answer already found!"

                                        Else
                                            txtsinceS.Text = ""
                                            txtsinceS.Text &= "S"
                                            txtsinceI.Text &= "I"
                                            txtsinceN.Text &= "N"
                                            txtscienceC2.Text = ""
                                            txtscienceC2.Text = "C"
                                            txtsinceE.Text &= "E"
                                            lblsign.ForeColor = Color.Green
                                            lblsign.Text = ""
                                            lblsign.Text &= "You found one!"
                                        End If
                                    End If
                                Else
                                    If txtnieceI.Text.Length = 1 And txtnieceE.Text.Length = 1 And txtnieceC.Text.Length = 1 And txtnieceE2.Text.Length = 1 Then
                                        lblsign.ForeColor = Color.Red
                                        lblsign.Text = ""
                                        lblsign.Text &= "Answer already found!"

                                    Else
                                        txtsceneN.Text = ""
                                        txtsceneN.Text &= "N"
                                        txtnieceI.Text &= "I"
                                        txtnieceE.Text &= "E"
                                        txtnieceC.Text &= "C"
                                        txtnieceE2.Text &= "E"
                                        lblsign.ForeColor = Color.Green
                                        lblsign.Text = ""
                                        lblsign.Text &= "You found one!"
                                    End If
                                End If
                            Else
                                If txtsceneC.Text.Length = 1 And txtsceneE.Text.Length = 1 And txtsceneE2.Text.Length = 1 Then
                                    lblsign.ForeColor = Color.Red
                                    lblsign.Text = ""
                                    lblsign.Text &= "Answer already found!"

                                Else
                                    txtsenseS.Text = ""
                                    txtsenseS.Text &= "S"
                                    txtsceneC.Text &= "C"
                                    txtsceneE.Text &= "E"
                                    txtsceneN.Text = ""
                                    txtsceneN.Text &= "N"
                                    txtsceneE2.Text &= "E"
                                    lblsign.ForeColor = Color.Green
                                    lblsign.Text = ""
                                    lblsign.Text &= "You found one!"
                                End If
                            End If
                        Else
                            If txtsenseE.Text.Length = 1 And txtsenseN.Text.Length = 1 And txtsenseE2.Text.Length = 1 Then
                                lblsign.ForeColor = Color.Red
                                lblsign.Text = ""
                                lblsign.Text &= "Answer already found!"

                            Else
                                txtscienceS.Text = ""
                                txtscienceS.Text &= "S"
                                txtsenseE.Text &= "E"
                                txtsenseN.Text &= "N"
                                txtsenseS.Text = ""
                                txtsenseS.Text &= "S"
                                txtsenseE2.Text &= "E"
                                lblsign.ForeColor = Color.Green
                                lblsign.Text = ""
                                lblsign.Text &= "You found one!"
                            End If
                        End If
                    Else
                        If txtscienceC.Text.Length = 1 And txtscienceI.Text.Length = 1 And txtscienceE.Text.Length = 1 And txtscienceN.Text.Length = 1 And txtscienceE2.Text.Length = 1 Then
                            lblsign.ForeColor = Color.Red
                            lblsign.Text = ""
                            lblsign.Text &= "Answer already found!"

                        Else
                            txtscienceS.Text = ""
                            txtscienceS.Text &= "S"
                            txtscienceC.Text &= "C"
                            txtscienceI.Text &= "I"
                            txtscienceE.Text &= "E"
                            txtscienceN.Text &= "N"
                            txtscienceC2.Text = ""
                            txtscienceC2.Text &= "C"
                            txtscienceE2.Text &= "E"
                            lblsign.ForeColor = Color.Green
                            lblsign.Text = ""
                            lblsign.Text &= "You found one!"
                        End If

                    End If
                End If
            Else
                lblsign.ForeColor = Color.Red
                lblsign.Text = ""
                lblsign.Text &= "No Answer!"


            End If
        End If


        If txtscienceC.Text <> "" And txtscienceI.Text <> "" And txtscienceE.Text <> "" And txtscienceN.Text <> "" And txtscienceE2.Text <> "" Then
            If txtsenseE.Text <> "" And txtsenseN.Text <> "" And txtsenseE2.Text <> "" Then
                If txtsceneC.Text <> "" And txtsceneE.Text <> "" And txtsceneE2.Text <> "" Then
                    If txtnieceI.Text <> "" And txtnieceE.Text <> "" And txtnieceC.Text <> "" And txtnieceE2.Text <> "" Then
                        If txtsinceI.Text <> "" And txtsinceE.Text <> "" And txtsinceN.Text <> "" Then
                            If txtseenE2.Text <> "" And txtseenE.Text <> "" Then
                                If txtniceC.Text <> "" And txtniceE.Text <> "" Then
                                    If txticeC.Text <> "" Then
                                        If txtseeS.Text <> "" And txtseeE.Text <> "" Then
                                            lblsign.ForeColor = Color.Green
                                            lblsign.Text = ""
                                            lblsign.Text &= "You Won!"
                                            My.Computer.Audio.Play(My.Resources.Godzilla, AudioPlayMode.BackgroundLoop)
                                            congratulation = MessageBox.Show("You Won!", "Congratulation!", MessageBoxButtons.OK)
                                            If congratulation = congratulation.OK Then
                                                Me.Close()
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If

        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        My.Computer.Audio.Play(My.Resources.SneakyAdventure, AudioPlayMode.BackgroundLoop)
    End Sub

    Private Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs)

    End Sub

    Private Sub btnjumble_Click(sender As Object, e As EventArgs) Handles btnjumble.Click
        Dim jumbledwords() As String = {"S", "I", "C", "N", "E", "E", "S", "C"}
        Dim allNumbers1 As ArrayList = New ArrayList()
        Dim randomNumbers1 As ArrayList = New ArrayList()
        Dim rand1 As New Random

        For i As Integer = 0 To 7 Step 1
            allNumbers1.Add(jumbledwords(i))
        Next i
        lblJumbledWords.Text = ""
        For i As Integer = 0 To 7 Step 1
            Dim selectedIndex1 As Integer = rand1.Next(0, (allNumbers1.Count - 1))
            Dim selectedNumber1 As String = allNumbers1(selectedIndex1)
            randomNumbers1.Add(selectedNumber1)
            allNumbers1.Remove(selectedNumber1)


            lblJumbledWords.Text &= selectedNumber1
            lblJumbledWords.Text &= " "
        Next i

    End Sub

    Private Sub lblJumbledWords_Click(sender As Object, e As EventArgs) Handles lblJumbledWords.Click

    End Sub
End Class
