Public Class Datos_personales
    Private usuarioActual As String = ""   ' Guarda el usuario logueado
    Private Sub Iniciar_S_Click(sender As Object, e As EventArgs) Handles Iniciar_S.Click
        panel_inicioS.Visible = True
    End Sub

    Private Sub Datos_personales_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        panel_inicioS.Visible = False
        PanelHub.Visible = False
        PanelCompras.Visible = False
        PanelDeposito.Visible = False
        PanelRetiro.Visible = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.AutoScaleMode = AutoScaleMode.Dpi
        PanelHub.Dock = DockStyle.Fill
        PanelDeposito.Dock = DockStyle.Fill
        PanelRetiro.Dock = DockStyle.Fill
        PanelCompras.Dock = DockStyle.Fill
        panel_inicioS.Dock = DockStyle.Fill
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        panel_inicioS.Visible = False
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim resultado As String = BancoSimple.Registrar(TextBox1.Text, TextBox2.Text, TextBox3.Text)
        MessageBox.Show(resultado)

        If resultado.StartsWith("Registro exitoso") Then
            ' Guardar usuario actual
            usuarioActual = TextBox1.Text

            ' Limpiar TextBoxes
            TextBox1.Clear()
            TextBox2.Clear()
            TextBox3.Clear()

            ' Cambiar de panel
            panel_inicioS.Visible = False
            PanelHub.Visible = True

            ' Mostrar saldo
            LabelSaldo.Text = "Saldo: " & BancoSimple.ConsultarSaldo(usuarioActual).ToString("C2")
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim resultado As String = BancoSimple.Login(TextBox6.Text, TextBox5.Text)
        MessageBox.Show(resultado)

        If resultado.StartsWith("Login exitoso") Then
            ' Guardar usuario actual
            usuarioActual = TextBox6.Text

            ' Limpiar TextBoxes
            TextBox6.Clear()
            TextBox5.Clear()

            ' Cambiar de panel
            panel_inicioS.Visible = False
            PanelHub.Visible = True

            ' Mostrar saldo
            LabelSaldo.Text = "Saldo: " & BancoSimple.ConsultarSaldo(usuarioActual).ToString("C2")
        End If
    End Sub





    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        PanelCompras.Visible = True
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        PanelCompras.Visible = False
    End Sub
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        ' Usar la variable global usuarioActual
        If String.IsNullOrEmpty(usuarioActual) Then
            MessageBox.Show("No hay usuario logueado.")
            Return
        End If

        Dim saldo = ConsultarSaldo(usuarioActual)
        MessageBox.Show("Su saldo es: " & saldo.ToString("C2"), "Saldo Actual")
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        ' Comprar artículo de 7
        If String.IsNullOrEmpty(usuarioActual) Then
            MessageBox.Show("No hay usuario logueado.")
            Return
        End If

        Dim resultado = Comprar(usuarioActual, 5D)
        MessageBox.Show(resultado)

        ' Actualizar saldo en Label
        LabelSaldo.Text = "Saldo: " & ConsultarSaldo(usuarioActual).ToString("C2")
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If String.IsNullOrEmpty(usuarioActual) Then
            MessageBox.Show("No hay usuario logueado.")
            Return
        End If

        Dim resultado = Comprar(usuarioActual, 7D)
        MessageBox.Show(resultado)

        ' Actualizar saldo en Label
        LabelSaldo.Text = "Saldo: " & ConsultarSaldo(usuarioActual).ToString("C2")
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If String.IsNullOrEmpty(usuarioActual) Then
            MessageBox.Show("No hay usuario logueado.")
            Return
        End If

        Dim resultado = Comprar(usuarioActual, 14D)
        MessageBox.Show(resultado)

        ' Actualizar saldo en Label
        LabelSaldo.Text = "Saldo: " & ConsultarSaldo(usuarioActual).ToString("C2")
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        If String.IsNullOrEmpty(usuarioActual) Then
            MessageBox.Show("No hay usuario logueado.")
            Return
        End If

        Dim resultado = Comprar(usuarioActual, 20D)
        MessageBox.Show(resultado)

        ' Actualizar saldo en Label
        LabelSaldo.Text = "Saldo: " & ConsultarSaldo(usuarioActual).ToString("C2")
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        ' Confirmación opcional
        Dim respuesta = MessageBox.Show("¿Deseas cerrar sesión?", "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If respuesta = DialogResult.No Then Exit Sub

        ' Vaciar usuario actual
        usuarioActual = ""

        ' Ocultar el panel principal
        PanelHub.Visible = False
        PanelCompras.Visible = False

        ' Mostrar el panel de inicio de sesión
        panel_inicioS.Visible = True

        ' Limpiar label de saldo (opcional)
        LabelSaldo.Text = "Saldo: ---"

        MessageBox.Show("Sesión cerrada correctamente.", "BancoSimple")
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        If String.IsNullOrEmpty(usuarioActual) Then
            MessageBox.Show("No hay sesión iniciada.", "Error")
            Return
        End If

        ' Verificar que el valor ingresado sea válido
        Dim monto As Decimal
        If Not Decimal.TryParse(TextBox4.Text, monto) OrElse monto <= 0 Then
            MessageBox.Show("Ingrese un monto válido para depositar.", "Error")
            Return
        End If

        ' Depositar
        Dim resultado = Depositar(usuarioActual, monto)
        MessageBox.Show(resultado, "Depósito")

        ' Limpiar el TextBox
        TextBox4.Clear()

        ' Actualizar el label del saldo
        LabelSaldo.Text = "Saldo: " & ConsultarSaldo(usuarioActual).ToString("C2")
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        PanelDeposito.Visible = True
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        PanelDeposito.Visible = False
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs)
        ' Verificar que haya sesión iniciada
        If String.IsNullOrEmpty(usuarioActual) Then
            MessageBox.Show("No hay sesión iniciada.", "Error")
            Return
        End If

        ' Verificar que el valor ingresado sea válido
        Dim monto As Decimal
        If Not Decimal.TryParse(TextBox7.Text, monto) OrElse monto <= 0 Then
            MessageBox.Show("Ingrese un monto válido para retirar.", "Error")
            Return
        End If

        ' Retirar
        Dim resultado = Retirar(usuarioActual, monto)
        MessageBox.Show(resultado, "Retiro")

        ' Limpiar el TextBox
        TextBox7.Clear()

        ' Actualizar el label del saldo
        LabelSaldo.Text = "Saldo: " & ConsultarSaldo(usuarioActual).ToString("C2")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Application.Exit()
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs)
        PanelRetiro.Visible = False
    End Sub

    Private Sub Button18_Click_1(sender As Object, e As EventArgs) Handles Button18.Click
        If String.IsNullOrEmpty(usuarioActual) Then
            MessageBox.Show("No hay sesión iniciada.", "Error")
            Return
        End If

        ' Verificar que el valor ingresado sea válido
        Dim monto As Decimal
        If Not Decimal.TryParse(TextBox7.Text, monto) OrElse monto <= 0 Then
            MessageBox.Show("Ingrese un monto válido para retirar.", "Error")
            Return
        End If

        ' Retirar
        Dim resultado As String = BancoSimple.Retirar(usuarioActual, monto)
        MessageBox.Show(resultado, "Retiro")

        ' Limpiar el TextBox
        TextBox7.Clear()

        ' Actualizar el label del saldo
        LabelSaldo.Text = "Saldo: " & BancoSimple.ConsultarSaldo(usuarioActual).ToString("C2")
    End Sub

    Private Sub Button17_Click_1(sender As Object, e As EventArgs) Handles Button17.Click
        PanelRetiro.Visible = False
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        PanelRetiro.Visible = True
    End Sub

    Private Sub PanelHub_Paint(sender As Object, e As PaintEventArgs) Handles PanelHub.Paint

    End Sub
End Class