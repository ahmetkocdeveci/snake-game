Imports System
Imports System.Drawing
Imports System.Reflection
Imports System.Windows.Forms

' Only the modal dialog is replaced. All game logic and controls are real.
Friend Class TestForm
    Inherits Form1
    Public LossMessage As String
    Public LossCount As Integer
    Public TimerStoppedAtMessage As Boolean

    Protected Overrides Sub ShowLossMessage(ByVal message As String)
        LossMessage = message
        LossCount += 1
        TimerStoppedAtMessage = Not tm_SnakeMover.Enabled
    End Sub
End Class

Friend Module TestCases
    Private failures As Integer
    Private ReadOnly flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic Or BindingFlags.Public

    Private Sub Assert(ByVal condition As Boolean, ByVal description As String)
        If Not condition Then Throw New Exception(description)
    End Sub

    Private Function Field(ByVal form As TestForm, ByVal name As String) As Object
        Return GetType(Form1).GetField(name, flags).GetValue(form)
    End Function

    Private Sub CallGame(ByVal form As TestForm, ByVal name As String, ParamArray args() As Object)
        GetType(Form1).GetMethod(name, flags).Invoke(form, args)
    End Sub

    Private Function Segments(ByVal form As TestForm) As PictureBox()
        Return DirectCast(Field(form, "snake"), PictureBox())
    End Function

    Private Function LastIndex(ByVal form As TestForm) As Integer
        Return CInt(Field(form, "lenght_of_Snake"))
    End Function

    Private Sub CheckLoss(ByVal form As TestForm)
        Assert(Not form.tm_SnakeMover.Enabled, "Timer must stop")
        Assert(form.TimerStoppedAtMessage, "Timer must stop before the dialog")
        Assert(form.LossMessage = "You Lost", "Loss message must be exactly You Lost")
        Assert(form.LossCount = 1, "Exactly one loss dialog is expected")
    End Sub

    Private Sub RunCase(ByVal id As Integer)
        Using form As New TestForm()
            CallGame(form, "Form1_Load", form, EventArgs.Empty)
            Dim head As PictureBox = Segments(form)(0)
            Dim food As PictureBox = DirectCast(Field(form, "Mouse"), PictureBox)
            Dim area As PictureBox = form.pb_Field
            Select Case id
                Case 1
                    Assert(head.Size = New Size(10, 10), "Head size")
                    Assert(head.BackColor = Color.White, "Head color")
                    Assert(head.Left = CInt((area.Left + area.Right) / 2), "Head center X")
                    Assert(head.Top = CInt((area.Top + area.Bottom) / 2), "Head center Y")
                    Assert(form.Controls.Contains(head), "Head must belong to the form")
                Case 2
                    ' A fresh game per wall, with actual movement ticks.
                    For Each direction As Char In "adws"
                        Using wallForm As New TestForm()
                            CallGame(wallForm, "Form1_Load", wallForm, EventArgs.Empty)
                            Dim wallFood = DirectCast(Field(wallForm, "Mouse"), PictureBox)
                            wallFood.Location = New Point(-100, -100)
                            CallGame(wallForm, "Form1_KeyPress", wallForm, New KeyPressEventArgs(direction))
                            For stepIndex As Integer = 1 To 100
                                CallGame(wallForm, "tm_SnakeMover_Tick", wallForm, EventArgs.Empty)
                                If wallForm.LossCount > 0 Then Exit For
                            Next
                            CheckLoss(wallForm)
                            CallGame(wallForm, "tm_SnakeMover_Tick", wallForm, EventArgs.Empty)
                            Assert(wallForm.LossCount = 1, "No repeated dialog after a wall collision")
                            CallGame(wallForm, "Form1_KeyPress", wallForm, New KeyPressEventArgs("d"c))
                            Assert(Not wallForm.tm_SnakeMover.Enabled, "Game must stay stopped after losing")
                        End Using
                    Next
                Case 3
                    food.Location = New Point(head.Left + 10, head.Top)
                    Dim oldCount As Integer = LastIndex(form)
                    CallGame(form, "Form1_KeyPress", form, New KeyPressEventArgs("d"c))
                    CallGame(form, "tm_SnakeMover_Tick", form, EventArgs.Empty)
                    Assert(LastIndex(form) = oldCount + 1, "Eating must add exactly one segment")
                    Assert(form.Controls.Contains(Segments(form)(LastIndex(form))), "Growth must be displayed")
                    Assert(area.Bounds.Contains(food.Bounds), "New food must be inside the field")
                    Assert(form.LossCount = 0, "Eating must not cause an immediate self collision")
                Case 4
                    Assert(food.Size = New Size(10, 10), "Food size")
                    Assert(food.BackColor = Color.Red, "Food color")
                    Assert(area.Bounds.Contains(food.Bounds), "Food must be inside the field")
                    Assert(form.Controls.Contains(food), "Food must belong to the form")
                Case 5
                    Dim keys As String = "adwsADWS"
                    Dim dx() As Integer = {-10, 10, 0, 0}
                    Dim dy() As Integer = {0, 0, -10, 10}
                    For i As Integer = 0 To keys.Length - 1
                        CallGame(form, "Form1_KeyPress", form, New KeyPressEventArgs(keys(i)))
                        Assert(CInt(Field(form, "left_right_mover")) = dx(i Mod 4), "Horizontal direction")
                        Assert(CInt(Field(form, "up_down_mover")) = dy(i Mod 4), "Vertical direction")
                        Assert(form.tm_SnakeMover.Enabled, "Direction keys must start the timer")
                    Next
                Case 6
                    CallGame(form, "lenght_Snake")
                    CallGame(form, "lenght_Snake")
                    Segments(form)(2).Left += 30
                    form.tm_SnakeMover.Start()
                    CallGame(form, "collide_with_itself")
                    CheckLoss(form)
                Case 7
                    For i As Integer = 1 To 5
                        Dim oldControls As Integer = form.Controls.Count
                        CallGame(form, "lenght_Snake")
                        Assert(form.Controls.Count = oldControls + 1, "Each growth adds one control")
                        Assert(form.Controls.Contains(Segments(form)(LastIndex(form))), "New segment must belong to the form")
                    Next
                Case 8
                    Assert(LastIndex(form) = 0, "Only the head must exist at startup")
                    Assert(Segments(form)(1) Is Nothing, "No hidden extra body segment")
                    Assert(Not form.tm_SnakeMover.Enabled, "Wait for the first direction key")
                    CallGame(form, "Form1_KeyPress", form, New KeyPressEventArgs("x"c))
                    Assert(Not form.tm_SnakeMover.Enabled, "Unrelated keys must not start the game")
                Case 9
                    CallGame(form, "lenght_Snake")
                    CallGame(form, "lenght_Snake")
                    Segments(form)(1).Left += 30
                    Segments(form)(LastIndex(form)).Location = head.Location
                    form.tm_SnakeMover.Start()
                    CallGame(form, "collide_with_itself")
                    CheckLoss(form)
            End Select
            form.tm_SnakeMover.Stop()
        End Using
    End Sub

    <STAThread()>
    Public Function Main() As Integer
        For id As Integer = 1 To 9
            Try
                RunCase(id)
                Console.WriteLine("TC-{0:000}: PASS", id)
            Catch ex As Exception
                failures += 1
                Console.WriteLine("TC-{0:000}: FAIL - {1}", id, ex.GetBaseException().Message)
            End Try
        Next
        Console.WriteLine("{0}/9 PASS", 9 - failures)
        Return If(failures = 0, 0, 1)
    End Function
End Module
