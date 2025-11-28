Imports System.Runtime.InteropServices

Public Class Form1
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Label1.Text = $"DPI={DeviceDpi}"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ShowDpiInfo()
    End Sub

    Private Sub ShowDpiInfo()
        Dim ctx = GetThreadDpiAwarenessContext()
        Dim aware = GetAwarenessFromDpiAwarenessContext(ctx)
        Dim dpi = If(Me.IsHandleCreated, CInt(GetDpiForWindow(Me.Handle)), 0)

        MessageBox.Show($"Awareness={aware}  DeviceDpi={Me.DeviceDpi}  GetDpiForWindow={dpi}")
    End Sub

    Private Sub Form1_DpiChanged(sender As Object, e As DpiChangedEventArgs) Handles Me.DpiChanged
        Label1.Text = $"DPI={e.DeviceDpiNew}"
    End Sub

    <DllImport("user32.dll")> Private Shared Function GetThreadDpiAwarenessContext() As IntPtr
    End Function
    <DllImport("user32.dll")> Private Shared Function GetAwarenessFromDpiAwarenessContext(ctx As IntPtr) As Integer
    End Function
    <DllImport("user32.dll")> Private Shared Function GetDpiForWindow(hWnd As IntPtr) As UInteger
    End Function
End Class


