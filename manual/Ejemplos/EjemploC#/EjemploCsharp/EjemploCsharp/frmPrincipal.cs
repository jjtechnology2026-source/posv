using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using FiscalPrinterBematech;

namespace EjemploCsharp
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		private System.Windows.Forms.MainMenu mainMenu1;
		private System.Windows.Forms.MenuItem menuItem1;
		private System.Windows.Forms.MenuItem menuItem2;
		private System.Windows.Forms.MenuItem menuItem3;
		private System.Windows.Forms.MenuItem menuItem4;
		private System.Windows.Forms.MenuItem menuItem5;
		private System.Windows.Forms.MenuItem menuItem6;
		private System.Windows.Forms.MenuItem menuItem17;
		private System.Windows.Forms.MenuItem menuItem18;
		private System.Windows.Forms.MenuItem menuItem20;
		private System.Windows.Forms.MenuItem menuItem24;
		private System.Windows.Forms.MenuItem menuItem28;
		private int IRetorno;
		private System.Windows.Forms.MenuItem mnuAbrirComprobante;
		private System.Windows.Forms.MenuItem mnuAbrirComprobanteExtendido;
		private System.Windows.Forms.MenuItem mnuVenderArticulo;
		private System.Windows.Forms.MenuItem mnuEmpezaCierre;
		private System.Windows.Forms.MenuItem mnuFormadePago;
		private System.Windows.Forms.MenuItem mnuFinalizaCierre;
		private System.Windows.Forms.MenuItem mnuAnulaComprobante;
		private System.Windows.Forms.MenuItem mnuDevolucionArticulo;
		private System.Windows.Forms.MenuItem mnuAbreNotaCredito;
		private System.Windows.Forms.MenuItem mnuAnulaArticulo;
		private System.Windows.Forms.MenuItem mnuAutenticacion;
		private System.Windows.Forms.MenuItem mnuSalir;
		private System.Windows.Forms.MenuItem mnuAbrirInforme;
		private System.Windows.Forms.MenuItem mnuCerrarInforme;
		private System.Windows.Forms.MenuItem mnuAbrirComprobanteNoFiscalVinculado;
		private System.Windows.Forms.MenuItem mnuUtilizarComprobanteNoFiscalVinculado;
		private System.Windows.Forms.MenuItem mnuCerrarComprobanteNoFiscalVinculado;
		private System.Windows.Forms.MenuItem mnuSangria;
		private System.Windows.Forms.MenuItem mnuProvision;
		private System.Windows.Forms.MenuItem mnuLecturaX;
		private System.Windows.Forms.MenuItem mnuLecturaXSerial;
		private System.Windows.Forms.MenuItem mnuReduccionZ;
		private System.Windows.Forms.MenuItem mnuProgramaAlicuota;
		private System.Windows.Forms.MenuItem mnuProgramaRedondeo;
		private System.Windows.Forms.MenuItem mnuProgramaCaracter;
		private System.Windows.Forms.MenuItem mnuProgramaTruncamiento;
		private System.Windows.Forms.MenuItem mnuIncrementos;
		private System.Windows.Forms.MenuItem mnuAlicuotasRegistradas;
		private System.Windows.Forms.MenuItem mnuAnulaciones;
		private System.Windows.Forms.MenuItem mnuDatosUltimaReduccion;
		private System.Windows.Forms.MenuItem mnuDescuentos;
		private System.Windows.Forms.MenuItem mnuAbrirGaveta;
		private System.Windows.Forms.MenuItem mnuStatusGaveta;
        private Label label1;
        private TextBox txtLinea;
        private Button cmdActivaDesactivaUnaLinea;
        private Button cmdAbreFactura;
        private Label label2;
        private TextBox txtDescripcion;
        private Label label3;
        private TextBox txtValor;
        private Button cmdVendeArticulo;
        private Button cmdCierraFactura;
        private Button cmdAnulaFactura;
        private Button button1;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private IContainer components;

        public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.menuItem1 = new System.Windows.Forms.MenuItem();
            this.mnuAbrirComprobante = new System.Windows.Forms.MenuItem();
            this.mnuAbrirComprobanteExtendido = new System.Windows.Forms.MenuItem();
            this.mnuVenderArticulo = new System.Windows.Forms.MenuItem();
            this.mnuEmpezaCierre = new System.Windows.Forms.MenuItem();
            this.mnuFormadePago = new System.Windows.Forms.MenuItem();
            this.mnuFinalizaCierre = new System.Windows.Forms.MenuItem();
            this.mnuAnulaArticulo = new System.Windows.Forms.MenuItem();
            this.mnuAnulaComprobante = new System.Windows.Forms.MenuItem();
            this.menuItem17 = new System.Windows.Forms.MenuItem();
            this.mnuDevolucionArticulo = new System.Windows.Forms.MenuItem();
            this.mnuAbreNotaCredito = new System.Windows.Forms.MenuItem();
            this.menuItem18 = new System.Windows.Forms.MenuItem();
            this.mnuAutenticacion = new System.Windows.Forms.MenuItem();
            this.menuItem20 = new System.Windows.Forms.MenuItem();
            this.mnuSalir = new System.Windows.Forms.MenuItem();
            this.menuItem2 = new System.Windows.Forms.MenuItem();
            this.mnuAbrirInforme = new System.Windows.Forms.MenuItem();
            this.mnuCerrarInforme = new System.Windows.Forms.MenuItem();
            this.menuItem24 = new System.Windows.Forms.MenuItem();
            this.mnuAbrirComprobanteNoFiscalVinculado = new System.Windows.Forms.MenuItem();
            this.mnuUtilizarComprobanteNoFiscalVinculado = new System.Windows.Forms.MenuItem();
            this.mnuCerrarComprobanteNoFiscalVinculado = new System.Windows.Forms.MenuItem();
            this.menuItem28 = new System.Windows.Forms.MenuItem();
            this.mnuSangria = new System.Windows.Forms.MenuItem();
            this.mnuProvision = new System.Windows.Forms.MenuItem();
            this.menuItem3 = new System.Windows.Forms.MenuItem();
            this.mnuLecturaX = new System.Windows.Forms.MenuItem();
            this.mnuLecturaXSerial = new System.Windows.Forms.MenuItem();
            this.mnuReduccionZ = new System.Windows.Forms.MenuItem();
            this.menuItem4 = new System.Windows.Forms.MenuItem();
            this.mnuProgramaAlicuota = new System.Windows.Forms.MenuItem();
            this.mnuProgramaRedondeo = new System.Windows.Forms.MenuItem();
            this.mnuProgramaCaracter = new System.Windows.Forms.MenuItem();
            this.mnuProgramaTruncamiento = new System.Windows.Forms.MenuItem();
            this.menuItem5 = new System.Windows.Forms.MenuItem();
            this.mnuIncrementos = new System.Windows.Forms.MenuItem();
            this.mnuAlicuotasRegistradas = new System.Windows.Forms.MenuItem();
            this.mnuAnulaciones = new System.Windows.Forms.MenuItem();
            this.mnuDatosUltimaReduccion = new System.Windows.Forms.MenuItem();
            this.mnuDescuentos = new System.Windows.Forms.MenuItem();
            this.menuItem6 = new System.Windows.Forms.MenuItem();
            this.mnuAbrirGaveta = new System.Windows.Forms.MenuItem();
            this.mnuStatusGaveta = new System.Windows.Forms.MenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLinea = new System.Windows.Forms.TextBox();
            this.cmdActivaDesactivaUnaLinea = new System.Windows.Forms.Button();
            this.cmdAbreFactura = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.cmdVendeArticulo = new System.Windows.Forms.Button();
            this.cmdCierraFactura = new System.Windows.Forms.Button();
            this.cmdAnulaFactura = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem1,
            this.menuItem2,
            this.menuItem3,
            this.menuItem4,
            this.menuItem5,
            this.menuItem6});
            // 
            // menuItem1
            // 
            this.menuItem1.Index = 0;
            this.menuItem1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuAbrirComprobante,
            this.mnuAbrirComprobanteExtendido,
            this.mnuVenderArticulo,
            this.mnuEmpezaCierre,
            this.mnuFormadePago,
            this.mnuFinalizaCierre,
            this.mnuAnulaArticulo,
            this.mnuAnulaComprobante,
            this.menuItem17,
            this.mnuDevolucionArticulo,
            this.mnuAbreNotaCredito,
            this.menuItem18,
            this.mnuAutenticacion,
            this.menuItem20,
            this.mnuSalir});
            this.menuItem1.Text = "Comprobante Fiscal";
            // 
            // mnuAbrirComprobante
            // 
            this.mnuAbrirComprobante.Index = 0;
            this.mnuAbrirComprobante.Text = "1. Abrir Comprobante";
            this.mnuAbrirComprobante.Click += new System.EventHandler(this.mnuAbrirComprobante_Click);
            // 
            // mnuAbrirComprobanteExtendido
            // 
            this.mnuAbrirComprobanteExtendido.Index = 1;
            this.mnuAbrirComprobanteExtendido.Text = "1.1 Abrir Comprobante Extendido";
            this.mnuAbrirComprobanteExtendido.Click += new System.EventHandler(this.mnuAbrirComprobanteExtendido_Click);
            // 
            // mnuVenderArticulo
            // 
            this.mnuVenderArticulo.Index = 2;
            this.mnuVenderArticulo.Text = "2. Vender Artículo";
            this.mnuVenderArticulo.Click += new System.EventHandler(this.mnuVenderArticulo_Click);
            // 
            // mnuEmpezaCierre
            // 
            this.mnuEmpezaCierre.Index = 3;
            this.mnuEmpezaCierre.Text = "3.Empeza Cierre del Comprobante";
            this.mnuEmpezaCierre.Click += new System.EventHandler(this.mnuEmpezaCierre_Click);
            // 
            // mnuFormadePago
            // 
            this.mnuFormadePago.Index = 4;
            this.mnuFormadePago.Text = "4. Efectua Forma de Pago";
            this.mnuFormadePago.Click += new System.EventHandler(this.mnuFormadePago_Click);
            // 
            // mnuFinalizaCierre
            // 
            this.mnuFinalizaCierre.Index = 5;
            this.mnuFinalizaCierre.Text = "5.Finaliza Cierre del Comprobante";
            this.mnuFinalizaCierre.Click += new System.EventHandler(this.mnuFinalizaCierre_Click);
            // 
            // mnuAnulaArticulo
            // 
            this.mnuAnulaArticulo.Index = 6;
            this.mnuAnulaArticulo.Text = "Anula Artículo Anterior";
            this.mnuAnulaArticulo.Click += new System.EventHandler(this.mnuAnulaArticulo_Click);
            // 
            // mnuAnulaComprobante
            // 
            this.mnuAnulaComprobante.Index = 7;
            this.mnuAnulaComprobante.Text = "Anula Comprobante";
            this.mnuAnulaComprobante.Click += new System.EventHandler(this.mnuAnulaComprobante_Click);
            // 
            // menuItem17
            // 
            this.menuItem17.Index = 8;
            this.menuItem17.Text = "-";
            // 
            // mnuDevolucionArticulo
            // 
            this.mnuDevolucionArticulo.Index = 9;
            this.mnuDevolucionArticulo.Text = "Devolución de Artículo";
            this.mnuDevolucionArticulo.Click += new System.EventHandler(this.mnuDevolucionArticulo_Click);
            // 
            // mnuAbreNotaCredito
            // 
            this.mnuAbreNotaCredito.Index = 10;
            this.mnuAbreNotaCredito.Text = "Abre Nota de Crédito";
            this.mnuAbreNotaCredito.Click += new System.EventHandler(this.mnuAbreNotaCredito_Click);
            // 
            // menuItem18
            // 
            this.menuItem18.Index = 11;
            this.menuItem18.Text = "-";
            // 
            // mnuAutenticacion
            // 
            this.mnuAutenticacion.Index = 12;
            this.mnuAutenticacion.Text = "Autenticación";
            this.mnuAutenticacion.Click += new System.EventHandler(this.mnuAutenticacion_Click);
            // 
            // menuItem20
            // 
            this.menuItem20.Index = 13;
            this.menuItem20.Text = "-";
            // 
            // mnuSalir
            // 
            this.mnuSalir.Index = 14;
            this.mnuSalir.Text = "Salir";
            this.mnuSalir.Click += new System.EventHandler(this.mnuSalir_Click);
            // 
            // menuItem2
            // 
            this.menuItem2.Index = 1;
            this.menuItem2.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuAbrirInforme,
            this.mnuCerrarInforme,
            this.menuItem24,
            this.mnuAbrirComprobanteNoFiscalVinculado,
            this.mnuUtilizarComprobanteNoFiscalVinculado,
            this.mnuCerrarComprobanteNoFiscalVinculado,
            this.menuItem28,
            this.mnuSangria,
            this.mnuProvision});
            this.menuItem2.Text = "Operaciones No Fiscales";
            // 
            // mnuAbrirInforme
            // 
            this.mnuAbrirInforme.Index = 0;
            this.mnuAbrirInforme.Text = "1. Abrir Informe Gerencial";
            this.mnuAbrirInforme.Click += new System.EventHandler(this.mnuAbrirInforme_Click);
            // 
            // mnuCerrarInforme
            // 
            this.mnuCerrarInforme.Index = 1;
            this.mnuCerrarInforme.Text = "2.Cerrar Informe Gerencial";
            this.mnuCerrarInforme.Click += new System.EventHandler(this.mnuCerrarInforme_Click);
            // 
            // menuItem24
            // 
            this.menuItem24.Index = 2;
            this.menuItem24.Text = "-";
            // 
            // mnuAbrirComprobanteNoFiscalVinculado
            // 
            this.mnuAbrirComprobanteNoFiscalVinculado.Index = 3;
            this.mnuAbrirComprobanteNoFiscalVinculado.Text = "3. Abrir Comprobante No Fiscal Vinculado";
            this.mnuAbrirComprobanteNoFiscalVinculado.Click += new System.EventHandler(this.mnuAbrirComprobanteNoFiscalVinculado_Click);
            // 
            // mnuUtilizarComprobanteNoFiscalVinculado
            // 
            this.mnuUtilizarComprobanteNoFiscalVinculado.Index = 4;
            this.mnuUtilizarComprobanteNoFiscalVinculado.Text = "4. Utilizar Comprobante No Fiscal Vinculado";
            this.mnuUtilizarComprobanteNoFiscalVinculado.Click += new System.EventHandler(this.mnuUtilizarComprobanteNoFiscalVinculado_Click);
            // 
            // mnuCerrarComprobanteNoFiscalVinculado
            // 
            this.mnuCerrarComprobanteNoFiscalVinculado.Index = 5;
            this.mnuCerrarComprobanteNoFiscalVinculado.Text = "5. Cerrar Comprobante No Fiscal Vinculado";
            this.mnuCerrarComprobanteNoFiscalVinculado.Click += new System.EventHandler(this.mnuCerrarComprobanteNoFiscalVinculado_Click);
            // 
            // menuItem28
            // 
            this.menuItem28.Index = 6;
            this.menuItem28.Text = "-";
            // 
            // mnuSangria
            // 
            this.mnuSangria.Index = 7;
            this.mnuSangria.Text = "Sangria";
            this.mnuSangria.Click += new System.EventHandler(this.mnuSangria_Click);
            // 
            // mnuProvision
            // 
            this.mnuProvision.Index = 8;
            this.mnuProvision.Text = "Provisión";
            this.mnuProvision.Click += new System.EventHandler(this.mnuProvision_Click);
            // 
            // menuItem3
            // 
            this.menuItem3.Index = 2;
            this.menuItem3.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuLecturaX,
            this.mnuLecturaXSerial,
            this.mnuReduccionZ});
            this.menuItem3.Text = "Informes";
            // 
            // mnuLecturaX
            // 
            this.mnuLecturaX.Index = 0;
            this.mnuLecturaX.Text = "Lectura X";
            this.mnuLecturaX.Click += new System.EventHandler(this.mnuLecturaX_Click);
            // 
            // mnuLecturaXSerial
            // 
            this.mnuLecturaXSerial.Index = 1;
            this.mnuLecturaXSerial.Text = "Lectura X Serial";
            this.mnuLecturaXSerial.Click += new System.EventHandler(this.mnuLecturaXSerial_Click);
            // 
            // mnuReduccionZ
            // 
            this.mnuReduccionZ.Index = 2;
            this.mnuReduccionZ.Text = "Reducción Z";
            this.mnuReduccionZ.Click += new System.EventHandler(this.mnuReduccionZ_Click);
            // 
            // menuItem4
            // 
            this.menuItem4.Index = 3;
            this.menuItem4.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuProgramaAlicuota,
            this.mnuProgramaRedondeo,
            this.mnuProgramaCaracter,
            this.mnuProgramaTruncamiento});
            this.menuItem4.Text = "Inicialización";
            // 
            // mnuProgramaAlicuota
            // 
            this.mnuProgramaAlicuota.Index = 0;
            this.mnuProgramaAlicuota.Text = "Programa Alicuota";
            this.mnuProgramaAlicuota.Click += new System.EventHandler(this.mnuProgramaAlicuota_Click);
            // 
            // mnuProgramaRedondeo
            // 
            this.mnuProgramaRedondeo.Index = 1;
            this.mnuProgramaRedondeo.Text = "Programa Redondeo";
            this.mnuProgramaRedondeo.Click += new System.EventHandler(this.mnuProgramaRedondeo_Click);
            // 
            // mnuProgramaCaracter
            // 
            this.mnuProgramaCaracter.Index = 2;
            this.mnuProgramaCaracter.Text = "Programa Caracter Grafico de Autenticación";
            this.mnuProgramaCaracter.Click += new System.EventHandler(this.mnuProgramaCaracter_Click);
            // 
            // mnuProgramaTruncamiento
            // 
            this.mnuProgramaTruncamiento.Index = 3;
            this.mnuProgramaTruncamiento.Text = "Programa Truncamiento";
            this.mnuProgramaTruncamiento.Click += new System.EventHandler(this.mnuProgramaTruncamiento_Click);
            // 
            // menuItem5
            // 
            this.menuItem5.Index = 4;
            this.menuItem5.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuIncrementos,
            this.mnuAlicuotasRegistradas,
            this.mnuAnulaciones,
            this.mnuDatosUltimaReduccion,
            this.mnuDescuentos});
            this.menuItem5.Text = "Informaciones de la Impresora";
            // 
            // mnuIncrementos
            // 
            this.mnuIncrementos.Index = 0;
            this.mnuIncrementos.Text = "Incrementos";
            this.mnuIncrementos.Click += new System.EventHandler(this.mnuIncrementos_Click);
            // 
            // mnuAlicuotasRegistradas
            // 
            this.mnuAlicuotasRegistradas.Index = 1;
            this.mnuAlicuotasRegistradas.Text = "Alicuotas Registradas";
            this.mnuAlicuotasRegistradas.Click += new System.EventHandler(this.mnuAlicuotasRegistradas_Click);
            // 
            // mnuAnulaciones
            // 
            this.mnuAnulaciones.Index = 2;
            this.mnuAnulaciones.Text = "Anulaciones";
            this.mnuAnulaciones.Click += new System.EventHandler(this.mnuAnulaciones_Click);
            // 
            // mnuDatosUltimaReduccion
            // 
            this.mnuDatosUltimaReduccion.Index = 3;
            this.mnuDatosUltimaReduccion.Text = "Datos de la Ultima Reducción Z";
            this.mnuDatosUltimaReduccion.Click += new System.EventHandler(this.mnuDatosUltimaReduccion_Click);
            // 
            // mnuDescuentos
            // 
            this.mnuDescuentos.Index = 4;
            this.mnuDescuentos.Text = "Descuentos";
            this.mnuDescuentos.Click += new System.EventHandler(this.mnuDescuentos_Click);
            // 
            // menuItem6
            // 
            this.menuItem6.Index = 5;
            this.menuItem6.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuAbrirGaveta,
            this.mnuStatusGaveta});
            this.menuItem6.Text = "Gaveta";
            // 
            // mnuAbrirGaveta
            // 
            this.mnuAbrirGaveta.Index = 0;
            this.mnuAbrirGaveta.Text = "Abrir Gaveta";
            this.mnuAbrirGaveta.Click += new System.EventHandler(this.mnuAbrirGaveta_Click);
            // 
            // mnuStatusGaveta
            // 
            this.mnuStatusGaveta.Index = 1;
            this.mnuStatusGaveta.Text = "Status Gaveta";
            this.mnuStatusGaveta.Click += new System.EventHandler(this.mnuStatusGaveta_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(70, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "1 - Activa o 0 - Desactiva";
            // 
            // txtLinea
            // 
            this.txtLinea.Location = new System.Drawing.Point(21, 23);
            this.txtLinea.Name = "txtLinea";
            this.txtLinea.Size = new System.Drawing.Size(43, 20);
            this.txtLinea.TabIndex = 1;
            this.txtLinea.Text = "0";
            // 
            // cmdActivaDesactivaUnaLinea
            // 
            this.cmdActivaDesactivaUnaLinea.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdActivaDesactivaUnaLinea.Location = new System.Drawing.Point(21, 49);
            this.cmdActivaDesactivaUnaLinea.Name = "cmdActivaDesactivaUnaLinea";
            this.cmdActivaDesactivaUnaLinea.Size = new System.Drawing.Size(287, 33);
            this.cmdActivaDesactivaUnaLinea.TabIndex = 2;
            this.cmdActivaDesactivaUnaLinea.Text = "Activa/Desactiva Venta una Linea";
            this.cmdActivaDesactivaUnaLinea.UseVisualStyleBackColor = false;
            this.cmdActivaDesactivaUnaLinea.Click += new System.EventHandler(this.cmdActivaDesactivaUnaLinea_Click);
            // 
            // cmdAbreFactura
            // 
            this.cmdAbreFactura.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdAbreFactura.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAbreFactura.Location = new System.Drawing.Point(21, 88);
            this.cmdAbreFactura.Name = "cmdAbreFactura";
            this.cmdAbreFactura.Size = new System.Drawing.Size(287, 32);
            this.cmdAbreFactura.TabIndex = 3;
            this.cmdAbreFactura.Text = "1 - Abre Factura";
            this.cmdAbreFactura.UseVisualStyleBackColor = false;
            this.cmdAbreFactura.Click += new System.EventHandler(this.cmdAbreFactura_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(29, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Description de artículo:";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(152, 133);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(156, 20);
            this.txtDescripcion.TabIndex = 5;
            this.txtDescripcion.Text = "Prueba sin valor fiscal";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(29, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Valor:";
            // 
            // txtValor
            // 
            this.txtValor.Location = new System.Drawing.Point(152, 162);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(156, 20);
            this.txtValor.TabIndex = 7;
            this.txtValor.Text = "1,00";
            // 
            // cmdVendeArticulo
            // 
            this.cmdVendeArticulo.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdVendeArticulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdVendeArticulo.Location = new System.Drawing.Point(21, 200);
            this.cmdVendeArticulo.Name = "cmdVendeArticulo";
            this.cmdVendeArticulo.Size = new System.Drawing.Size(287, 31);
            this.cmdVendeArticulo.TabIndex = 8;
            this.cmdVendeArticulo.Text = "2 - Vende Articulo";
            this.cmdVendeArticulo.UseVisualStyleBackColor = false;
            this.cmdVendeArticulo.Click += new System.EventHandler(this.cmdVendeArticulo_Click);
            // 
            // cmdCierraFactura
            // 
            this.cmdCierraFactura.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdCierraFactura.Location = new System.Drawing.Point(21, 237);
            this.cmdCierraFactura.Name = "cmdCierraFactura";
            this.cmdCierraFactura.Size = new System.Drawing.Size(287, 30);
            this.cmdCierraFactura.TabIndex = 9;
            this.cmdCierraFactura.Text = "3 - Cierra Factura";
            this.cmdCierraFactura.UseVisualStyleBackColor = false;
            this.cmdCierraFactura.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmdAnulaFactura
            // 
            this.cmdAnulaFactura.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdAnulaFactura.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAnulaFactura.Location = new System.Drawing.Point(21, 273);
            this.cmdAnulaFactura.Name = "cmdAnulaFactura";
            this.cmdAnulaFactura.Size = new System.Drawing.Size(287, 31);
            this.cmdAnulaFactura.TabIndex = 10;
            this.cmdAnulaFactura.Text = "4 - Anula Factura (Solo con cupon abierto)";
            this.cmdAnulaFactura.UseVisualStyleBackColor = false;
            this.cmdAnulaFactura.Click += new System.EventHandler(this.cmdAnulaFactura_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(533, 145);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(202, 33);
            this.button1.TabIndex = 11;
            this.button1.Text = "Impresion del Rollo de Auditoria";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(339, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(290, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Tipo de Impresion (0 para total, 1 para fecha o 2 para COO):";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(332, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(297, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Parámetro Inicial (DDMMAA para fecha o 999999 para COO):";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(337, 91);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(292, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "Parámetro Final (DDMMAA para fecha o 999999 para COO):";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(543, 113);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Numero Usuario:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(635, 46);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 16;
            this.textBox1.Text = "2";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(635, 67);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 17;
            this.textBox2.Text = "000001";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(635, 88);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 18;
            this.textBox3.Text = "000005";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(635, 109);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 20);
            this.textBox4.TabIndex = 19;
            this.textBox4.Text = "1";
            // 
            // Form1
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(752, 349);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmdAnulaFactura);
            this.Controls.Add(this.cmdCierraFactura);
            this.Controls.Add(this.cmdVendeArticulo);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmdAbreFactura);
            this.Controls.Add(this.cmdActivaDesactivaUnaLinea);
            this.Controls.Add(this.txtLinea);
            this.Controls.Add(this.label1);
            this.Menu = this.mainMenu1;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "Ejemplo utilizando el BEMAFI32.dll para Impresoras Fiscales";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}

		

		private void mnuAbrirComprobante_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_AbreComprobanteDeVenta("123.456.789-10","Fulano");					
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuAnulaComprobante_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_AnulaCupon();					
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void Form1_Load(object sender, System.EventArgs e)
		{
            /*
			IRetorno = BemaFI32.Bematech_FI_AbrePuertaSerial();
			BemaFI32.Analisa_iRetorno(IRetorno);
		    BemaFI32.Analisa_RetornoImpresora();
            */
		}

		private void mnuSalir_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_CierraPuertaSerial();
			BemaFI32.Analisa_iRetorno(IRetorno);
			this.Close();
		}

		private void mnuVenderArticulo_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_VendeArticulo("123","Pantalon","FF","I","2",2,"350,00","%","0100");
            BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuEmpezaCierre_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_IniciaCierreCupon("A","%","0000");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuFormadePago_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_EfectuaFormaPago("Efectivo","5000,00");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuFinalizaCierre_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_CierraCupon("Tarjeta","A","%","0000","5000,00","Vuelva Siempre!");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuAbrirComprobanteExtendido_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_AbreComprobanteDeVentaEx("123.456.789-10","Fulano","Calle sin Fin");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuDevolucionArticulo_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_DevolucionArticulo("123","Boligrafo","FF","I","15",3,"50,00","%","0000");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuAbreNotaCredito_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_AbreNotaDeCredito("Fulano","123456789101112","123.456.789-10","01","01","06","09","37","56","123456","Gracias, Vuelva Siempre");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuAnulaArticulo_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_AnulaArticuloAnterior();
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuAutenticacion_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_Autenticacion();
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuAbrirInforme_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_InformeGerencial("Escriba su texto aqui");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuCerrarInforme_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_CierraInformeGerencial();
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuAbrirComprobanteNoFiscalVinculado_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_AbreComprobanteNoFiscalVinculado("Tarjeta","","");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuUtilizarComprobanteNoFiscalVinculado_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_ImprimeComprobanteNoFiscalVinculado("Escriba su texto aquí");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuCerrarComprobanteNoFiscalVinculado_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_CierraComprobanteNoFiscalVinculado();
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuSangria_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_Sangria("5000,00");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuProvision_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_Provision("3000,00","Efectivo");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuLecturaX_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_LecturaX();
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuLecturaXSerial_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_LecturaXSerial();
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuReduccionZ_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_ReduccionZ("","");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuProgramaAlicuota_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_ProgramaAlicuota("0500",0);
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuProgramaRedondeo_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_ProgramaRedondeo();
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuProgramaCaracter_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_ProgramaCaracterAutenticacion("001,002,004,008,016,032,064,128,064,032,016,008,004,002,129,129,129,129");
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuProgramaTruncamiento_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_ProgramaTruncamiento();
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuIncrementos_Click(object sender, System.EventArgs e)
		{
			string Incrementos = new string('\x20',14);
			IRetorno = BemaFI32.Bematech_FI_Agregado(ref Incrementos);
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
			MessageBox.Show("Total de Incrementos\n" + Incrementos,"Bematech",MessageBoxButtons.OK);
		}

		private void mnuAlicuotasRegistradas_Click(object sender, System.EventArgs e)
		{
			string Alicuotas = new string('\x20',79);
			IRetorno = BemaFI32.Bematech_FI_RetornoAlicuotas(ref Alicuotas);
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
			MessageBox.Show("Alicuotas Programadas : " + Alicuotas,"Bematech",MessageBoxButtons.OK);
		}

		private void mnuAnulaciones_Click(object sender, System.EventArgs e)
		{
			string NumCupones = new string('\x20',4);
			IRetorno = BemaFI32.Bematech_FI_NumeroCuponesAnulados(ref NumCupones);
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
			MessageBox.Show("Numero de cupones anulados: " + NumCupones,"Bematech",MessageBoxButtons.OK);
		
		}

		private void mnuDatosUltimaReduccion_Click(object sender, System.EventArgs e)
		{
			string Datos = new string('\x20',1279);
			IRetorno = BemaFI32.Bematech_FI_DatosUltimaReduccionMFD(ref Datos);
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
			MessageBox.Show("Datos de la Última Reducción Z: \n\n" + Datos,"Bematech",MessageBoxButtons.OK);
		
		}

		private void mnuDescuentos_Click(object sender, System.EventArgs e)
		{
			string ValorDescuentos = new string('\x20',14);
			IRetorno = BemaFI32.Bematech_FI_Descuentos(ref ValorDescuentos);
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
			MessageBox.Show("Valor de los Descuentos : " + ValorDescuentos,"Bematech",MessageBoxButtons.OK);
		
		}

		private void mnuAbrirGaveta_Click(object sender, System.EventArgs e)
		{
			IRetorno = BemaFI32.Bematech_FI_AccionaGaveta();			
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
		}

		private void mnuStatusGaveta_Click(object sender, System.EventArgs e)
		{
			int EstadoGaveta;
			IRetorno = BemaFI32.Bematech_FI_VerificaEstadoGaveta(out EstadoGaveta);
			BemaFI32.Analisa_iRetorno(IRetorno);
			BemaFI32.Analisa_RetornoImpresora();
			if (EstadoGaveta == 1)
			{
				MessageBox.Show("Gaveta abierta","Bematech",MessageBoxButtons.OK);
			}
			else
				MessageBox.Show("Gaveta cerrada","Bematech",MessageBoxButtons.OK);
			}

        private void cmdActivaDesactivaUnaLinea_Click(object sender, EventArgs e)
        {
            IRetorno = BemaFI32.Bematech_FI_ActivaDesactivaVentaUnaLineaMFD(Convert.ToInt32(txtLinea.Text));
            BemaFI32.Analisa_iRetorno(IRetorno);
            BemaFI32.Analisa_RetornoImpresora();
        }

        private void cmdAbreFactura_Click(object sender, EventArgs e)
        {
            IRetorno = BemaFI32.Bematech_FI_AbreCuponMFD("","","");
            BemaFI32.Analisa_iRetorno(IRetorno);
            BemaFI32.Analisa_RetornoImpresora();
        }

        private void cmdVendeArticulo_Click(object sender, EventArgs e)
        {
            string cCodigo = "1";
            string cAlicuota = "II";
            string cTipoCantidad = "I";
            string cCantidad = "1";
            int cCasasDecimales = 2;
            string cTipoDescuento = "%";
            string cValorDescuento = "0";

            IRetorno = BemaFI32.Bematech_FI_VendeArticulo(cCodigo,
                                                          txtDescripcion.Text,
                                                          cAlicuota,
                                                          cTipoCantidad,
                                                          cCantidad,
                                                          cCasasDecimales,
                                                          txtValor.Text,
                                                          cTipoDescuento,
                                                          cValorDescuento);
            BemaFI32.Analisa_iRetorno(IRetorno);
            BemaFI32.Analisa_RetornoImpresora();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cFormaPago = "Credito";
            string cAcresDesc = "D";
            string cTipoAcresDesc = "$";
            string cValorAcresDesc = "0000";
            string cMsgPromocional = "Gracias, vuelva siempre !!!";

            string cSubtotal = new string('\x20', 14);

            IRetorno = BemaFI32.Bematech_FI_SubTotal(ref cSubtotal);
            BemaFI32.Analisa_iRetorno(IRetorno);
            BemaFI32.Analisa_RetornoImpresora();

            IRetorno = BemaFI32.Bematech_FI_CierraCupon(cFormaPago,
                                                        cAcresDesc,
                                                        cTipoAcresDesc,
                                                        cValorAcresDesc,
                                                        cSubtotal,
                                                        cMsgPromocional);
            BemaFI32.Analisa_iRetorno(IRetorno);
            BemaFI32.Analisa_RetornoImpresora();

        }

        private void cmdAnulaFactura_Click(object sender, EventArgs e)
        {
            IRetorno = BemaFI32.Bematech_FI_AnulaCupon();
            BemaFI32.Analisa_iRetorno(IRetorno);
            BemaFI32.Analisa_RetornoImpresora();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            IRetorno = BemaFI32.Bematech_FI_ImpresionCintaDetalle(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
            BemaFI32.Analisa_iRetorno(IRetorno);
            BemaFI32.Analisa_RetornoImpresora();
        }
    }
}
