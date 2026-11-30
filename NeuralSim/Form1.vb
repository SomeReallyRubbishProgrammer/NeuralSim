Imports System.ComponentModel
Imports System.IO
Imports System.Linq.Expressions
Imports System.Net.Sockets
Imports System.Runtime.CompilerServices
Imports System.Text.RegularExpressions
Imports System.Threading


Public Class Form1
    Dim backColor As Color
    Dim foreColor As Color
    Dim controlColor As Color
    Public r As New Random
    Public simgrid As SimGrid
    Dim sim As Simulation
    Dim t As New System.Windows.Forms.Timer()
    Dim tpsTimer As New System.Windows.Forms.Timer()
    Dim paused As Boolean = True
    Dim speed As Integer = 0
    Dim DarkMode As Boolean = False



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load


        simgrid = New SimGrid(Panel1)
        simgrid.SquareSize = 48
        simgrid.GridSize = 20                                                'create the simulation grid
        ResetSimulation()


        AddHandler tpsTimer.Tick, Sub(s, eventargs) UpdateTPS()              ' set up handlers for button clicks, timers etc
        AddHandler t.Tick, Sub(s, eventargs) sim.updateSimulation()
        AddHandler nup_MaxFood.ValueChanged, Sub() UpdateSettings()
        AddHandler nup_FoodSpawnRate.ValueChanged, Sub() UpdateSettings()
        AddHandler nup_MaxFoodTime.ValueChanged, Sub() UpdateSettings()
        AddHandler btn_Menustrip_Reset.Click, Sub() ResetSimulation()
        AddHandler tsp_Reset.Click, Sub() ResetSimulation()
        AddHandler ExitToolStripMenuItem.Click, Sub() End
        AddHandler btn_Menustrip_Pause.Click, Sub() pause()
        AddHandler tsb_PausePlay.Click, Sub() pause()
        loadConfig()
        tpsTimer.Interval = 500
        t.Interval = 1
        tpsTimer.Start()                                                    'set up timers for tps counter and simulation timer
        SetTheme()

    End Sub
    Sub SaveConfig()
        Using writer As New StreamWriter("Config.txt")
            writer.Flush()
            writer.Write($"Darkmode={DarkMode.ToString};HiddenLayerNodes={nup_HiddenLayerNodes.Value};HidddenLayers={nup_HiddenLayers.Value};MaxFood={nup_MaxFood.Value};FoodSpawnRate={nup_FoodSpawnRate.Value};MinFoodTime={nup_MinFoodTime.Value};MaxFoodTime={nup_MaxFoodTime.Value};TicksPerGeneration={nup_TicksPerGeneration.Value},OrganismCount={nup_Organisms.Value};GridSize={nup_SimGridSize.Value}")
        End Using
    End Sub
    Function loadConfig() As Boolean
        Using reader As New System.IO.StreamReader("Config.txt")
            Dim Configtext As String = reader.ReadToEnd
            Dim TextcheckPattern As String = "^DarkMode=(True|False);HiddenLayerNodes=[0-9]+;HidddenLayers=[0-9]+;MaxFood=[0-9]+;FoodSpawnRate=[0-9]+;MinFoodTime=[0-9]+;MaxFoodTime=[0-9]+;TicksPerGeneration=[0-9]+,OrganismCount=[0-9]+;GridSize=[0-9]+$"
            'If Regex.IsMatch(Configtext, TextcheckPattern) Then
            If Split(Configtext, ";").First.Contains("T") Then
                DarkMode = True
            Else
                DarkMode = False
                End If
            'End If



        End Using

    End Function
    Sub UpdateTPS()

        lbl_TicksThisSecond.Text = $"Ticks/s: {sim.TicksThisSecond * 2}"
        sim.TicksThisSecond = 0
    End Sub
    Sub setspeed()
        Select Case speed
            Case 0
                t.Interval = 250
            Case 1
                t.Interval = 75
            Case 2
                t.Interval = 1
        End Select
    End Sub
    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles tsb_SimulationSpeed.Click
        If speed < 2 Then speed += 1 Else speed = 0
        setspeed()
        Select Case speed


            Case 0
                tsb_SimulationSpeed.Image = My.Resources._1x
            Case 1
                tsb_SimulationSpeed.Image = My.Resources._2x
            Case 2
                tsb_SimulationSpeed.Image = My.Resources._3x

        End Select


    End Sub
    Sub pause()
        Select Case paused
            Case True
                tsb_Skip.Visible = False
                t.Start()

            Case False
                tsb_Skip.Visible = True
                t.Stop()
        End Select
        paused = Not paused
    End Sub
    Sub ResetSimulation()
        simgrid.Clear()
        simgrid.GridSize = nup_SimGridSize.Value
        sim = New Simulation(simgrid, nup_Organisms.Value)
        sim.SetParameters(nup_MaxFood.Value, nup_MinFoodTime.Value, nup_MaxFoodTime.Value, nup_FoodSpawnRate.Value, nup_TicksPerGeneration.Value)
    End Sub
    Sub UpdateSettings()
        sim.SetParameters(nup_MaxFood.Value, nup_MinFoodTime.Value, nup_MaxFoodTime.Value, nup_FoodSpawnRate.Value, nup_TicksPerGeneration.Value)
    End Sub



    Private Sub NumericUpDown3_ValueChanged(sender As Object, e As EventArgs) Handles nup_MinFoodTime.ValueChanged
        nup_MaxFoodTime.Minimum = nup_MinFoodTime.Value
    End Sub

    Private Sub nup_MaxFoodTime_ValueChanged(sender As Object, e As EventArgs) Handles nup_MaxFoodTime.ValueChanged
        nup_MinFoodTime.Maximum = nup_MaxFoodTime.Value
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        OpenWebPage("https://github.com/SomeReallyRubbishProgrammer/NeuralSim")
    End Sub

    Sub OpenWebPage(p_url As String)
        Try
            Dim psi As New ProcessStartInfo()
            psi.FileName = p_url
            psi.UseShellExecute = True
            Process.Start(psi)
        Catch ex As Exception
            MsgBox($"{ex.Message} opening webpage {p_url}")
        End Try
    End Sub

    Private Sub tsb_PausePlay_Click(sender As Object, e As EventArgs) Handles tsb_PausePlay.Click

    End Sub

    Private Sub HelpToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles HelpToolStripMenuItem1.Click

        OpenWebPage("https://github.com/SomeReallyRubbishProgrammer/NeuralSim/wiki/Help")
    End Sub

    Private Sub DarkModeToolStripMenuItem_Click(
            sender As Object,
            e As EventArgs) Handles DarkModeToolStripMenuItem.Click

        DarkMode = Not DarkMode
        DarkModeToolStripMenuItem.Checked = DarkMode

        SaveConfig()

        SetTheme()
    End Sub
    Private Sub SetTheme()
        If DarkMode Then
            backColor = Color.FromArgb(32, 32, 32)
            foreColor = Color.Gray
            controlColor = Color.FromArgb(45, 45, 48)
        Else
            backColor = Color.White
            foreColor = Color.Black
            controlColor = SystemColors.Window
        End If

        ThemeControl(Me, backColor, foreColor, controlColor)

        For Each i As ToolStripItem In msp_Sumulation.Items
            Debug.WriteLine(i.Name)
            ThemeToolStripItem(i, backColor, foreColor)
        Next

        For Each i As ToolStripItem In tsp_SimulationControls.Items
            i.BackColor = backColor
            i.ForeColor = foreColor
        Next
    End Sub

    Sub ThemeControl(control As Control, backColor As Color, foreColor As Color, controlColor As Color)
        If TypeOf control IsNot SimGrid Then
            control.ForeColor = foreColor
            control.BackColor = backColor
            control.BackColor = controlColor

            For Each c As Control In control.Controls
                ThemeControl(c, backColor, foreColor, controlColor)
            Next
        End If
    End Sub
    Sub ThemeToolStripItem(item As ToolStripItem, backColor As Color, foreColor As Color)
        item.BackColor = backColor
        item.ForeColor = foreColor
        If TypeOf item Is ToolStripMenuItem Then
            Dim dropdownitem As ToolStripDropDownItem = item
            dropdownitem.DropDown.BackColor = backColor
            dropdownitem.DropDown.ForeColor = foreColor
        End If


    End Sub

    Sub tsb_Skip_Click(sender As Object, e As EventArgs) Handles tsb_Skip.Click
        sim.updateSimulation()
    End Sub

    Private Sub ExportParametersToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportParametersToolStripMenuItem.Click
        sfd_SaveSimSettings.ShowDialog()
    End Sub

    Private Sub sfd_SaveSimSettings_FileOk(sender As Object, e As CancelEventArgs) Handles sfd_SaveSimSettings.FileOk
        Using writer As New System.IO.StreamWriter(sfd_SaveSimSettings.OpenFile())
            writer.Write($"HiddenLayerNodes={nup_HiddenLayerNodes.Value};HidddenLayers={nup_HiddenLayers.Value};MaxFood={nup_MaxFood.Value};FoodSpawnRate={nup_FoodSpawnRate.Value};MinFoodTime={nup_MinFoodTime.Value};MaxFoodTime={nup_MaxFoodTime.Value};TicksPerGeneration={nup_TicksPerGeneration.Value},OrganismCount={nup_Organisms.Value};GridSize={nup_SimGridSize.Value}")
        End Using
    End Sub
End Class
