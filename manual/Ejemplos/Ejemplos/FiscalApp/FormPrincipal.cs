using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Threading;

namespace FiscalApp
{
    public enum TipoDocumento { FACTTURA, BOLETA, NCREDITO, NDEBITO };

    public partial class FormPrincipal : Form
    {
        static void ThreadWaiting()
        {
            FormAguardar form = new FormAguardar();
            form.Show();
        }

        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            if (!Configuracion.Exists())
            {
                configuracionesToolStripMenuItem_Click(sender, e);
            }
            else
            {
                Configuracion.LoadFromFile();
            }
            RefreshNumeroCupon();
            RefreshValues();
            //RefreshValues();

            //FormTestesDLL testes = new FormTestesDLL();
            //testes.ShowDialog();
            //this.Close();

            //Thread t = new Thread(ThreadWaiting);
            //t.Start();
            //Thread.Sleep(5000);
            //t.Abort();

        }

        private bool verificaConexion(object sender, EventArgs e, bool showConnectedMessage)
        {
            try
            {
                if (BemaMFD2PY.verificarConexion(Configuracion.Marca, Configuracion.Modelo, Configuracion.Puerto) == 1)
                {
                    if(showConnectedMessage)
                        MessageBox.Show("Impresora Conectada en el puerto " + Configuracion.Puerto, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                else
                {
                    MessageBox.Show("No hay conexión con la Impresora en el puerto " + Configuracion.Puerto, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void verificarConexiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            verificaConexion(sender, e, true);
        }

        private void configuracionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormConfiguraciones form = new FormConfiguraciones();
            form.ShowDialog();
        }

        private void obtenerEncabezadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void leerMemoriaFiscToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void lerrMemoriaAuditoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (verificaConexion(sender, e, false))
            {
                FormLeermemorias form = new FormLeermemorias(2,"");
                form.ShowDialog();
            }
        }

        private void generarBDSQLiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void abreFacturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BemaFI32.Bematech_FI_LecturaX();
        }

        private void abreFacturaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
          
        }

        private void anulacionComprobanteFiscalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int retorno = BemaFI32.Bematech_FI_AnulacionComprobanteFiscal();
            MessageBox.Show("Retorno " + retorno);
        }

        private void btAbreFactura_Click(object sender, EventArgs e)
        {
            FormAbreComprobante abre = new FormAbreComprobante(TipoDocumento.FACTTURA);
            abre.ShowDialog();
            RefreshNumeroCupon();

        }

        private void btAbreBoleta_Click(object sender, EventArgs e)
        {
            FormAbreComprobante abre = new FormAbreComprobante(TipoDocumento.BOLETA);
            abre.ShowDialog();
        }

        private void btAbreCredito_Click(object sender, EventArgs e)
        {
            FormAbreNotaCredito abre = new FormAbreNotaCredito();
            abre.ShowDialog();
            RefreshNumeroCupon();
        }

        private void btAbreDebito_Click(object sender, EventArgs e)
        {

        }

        private void btArticulo_Click(object sender, EventArgs e)
        {
            FormVentaArticulo venta = new FormVentaArticulo();
            venta.ShowDialog();
            RefreshValues();
        }

        private void btEmpiezaCierre_Click(object sender, EventArgs e)
        {
            FormEmpiezaCierreFiscal cierre = new FormEmpiezaCierreFiscal();
            cierre.ShowDialog();
            RefreshValues();
        }

        private void btTerminaCierre_Click(object sender, EventArgs e)
        {
            FormTerminaCierreFiscal cierre2 = new FormTerminaCierreFiscal();
            cierre2.ShowDialog();
            RefreshValues();
            RefreshNumeroCupon();
        }

        private void btLecturaX_Click(object sender, EventArgs e)
        {
            BemaFI32.AnalisaRetorno(BemaFI32.Bematech_FI_LecturaX());
        }

        private void btReporteZ_Click(object sender, EventArgs e)
        {
            FormReporteZ rz = new FormReporteZ();
            rz.ShowDialog();
        }

        private void btReporteMF_Click(object sender, EventArgs e)
        {
            FormReporteMF mf = new FormReporteMF();
            mf.ShowDialog();
        }

        private void btGeneraBD_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Quieres seleccionar un archivo binário en su computadora?", "Opción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FormGenerarBD form = new FormGenerarBD();
                form.ShowDialog();
            }
            else
            {
                if (MessageBox.Show("Esta operación puede tardar vários minutos, desea continuar?", "Confirmar", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (verificaConexion(sender, e, false))
                    {
                        //if (BemaFI32.AnalisaRetorno(BemaFI32.Bematech_FI_DownloadMRA("download.tmp", "0", "000000", "000000", "1")))
                        int ret = BemaMFD2PY.BemaDownloadMFD(Configuracion.Puerto, "download.tmp", "0", "0", "0", "0");
                        if (ret == 0)
                        {
                            if (MessageBox.Show("Download Completado!\nSelecciona OK para continuar!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                            {
                                FormGenerarBD form = new FormGenerarBD("download.tmp");
                                form.ShowDialog();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Error en el Download de las Memorias!\nOperación anulada!\nRet:" + ret, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btEncabezado_Click(object sender, EventArgs e)
        {
            try
            {
                if (verificaConexion(sender, e, false))
                {
                    SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                    saveFileDialog1.Filter = "Archivo Texto|*.txt";
                    saveFileDialog1.Title = "Obtener encabezado..";
                    saveFileDialog1.ShowDialog();

                    if (saveFileDialog1.FileName != "")
                    {
                        int ret = BemaMFD2PY.obtenerEncabezado(Configuracion.Marca, Configuracion.Modelo, saveFileDialog1.FileName);
                        if (ret == 1)
                        {
                            System.Diagnostics.Process.Start("notepad.exe", saveFileDialog1.FileName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btLeerMF_Click(object sender, EventArgs e)
        {
            //if (verificaConexion(sender, e, false))
            {
                if (MessageBox.Show("Quieres seleccionar un archivo binário en su computadora?", "Opción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    OpenFileDialog file = new OpenFileDialog();
                    file.Filter = "Archivo Binario MF|*.mf|Todos los tipos (*.*)|*.*";
                    file.Title = "Obtener binario..";
                    if (file.ShowDialog() == DialogResult.Cancel)
                        return;

                    FormLeermemorias form = new FormLeermemorias(1, file.FileName);
                    form.ShowDialog();
                }
                else
                {
                    FormLeermemorias form = new FormLeermemorias(1, "");
                    form.ShowDialog();
                }
            }
        }
        private void btLeerMA_Click(object sender, EventArgs e)
        {
            //if (verificaConexion(sender, e, false))
            {
                if (MessageBox.Show("Quieres seleccionar un archivo binário en su computadora?", "Opción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    OpenFileDialog file = new OpenFileDialog();
                    file.Filter = "Archivo Binario MRA|*.mra|Todos los tipos (*.*)|*.*";
                    file.Title = "Obtener binario..";
                    if (file.ShowDialog() == DialogResult.Cancel)
                        return;

                    FormLeermemorias form = new FormLeermemorias(2, file.FileName);
                    form.ShowDialog();
                }
                else
                {
                    FormLeermemorias mra = new FormLeermemorias(2, "");
                    mra.ShowDialog();
                }
            }
        }

        private void btAnulacionComprobante_Click(object sender, EventArgs e)
        {
            BemaFI32.AnalisaRetorno(BemaFI32.Bematech_FI_AnulaCupon());
            RefreshValues();
            RefreshNumeroCupon();
        }

        private void btAnulacionArticulo_Click(object sender, EventArgs e)
        {
            FormAnulacionArticulo anula = new FormAnulacionArticulo();
            anula.ShowDialog();
            RefreshValues();
        }

        private void RefreshValues()
        {
            short flag = 0;
            string aux = new string('\x0', 50);
            double value = 0;

            tbSubtotal.Text = "";
            tbIVAIncluido.Text = "";
            tbIVANoIncluido.Text = "";

            if (BemaFI32.Bematech_FI_FlagsFiscales(ref flag) == 1)
            {
                if ((flag & 0x01) != 0) //if cupón abierto
                {
                    if (BemaFI32.Bematech_FI_SubTotal(ref aux) == 1)
                    {
                        value = Convert.ToDouble(aux);
                        value = value / 100;
                    }
                    tbSubtotal.Text = value.ToString();


                    value = 0;
                    aux = new string('\x0', 50);
                    if (BemaFI32.Bematech_FI_SubTotal_Iva_Incluso(ref aux) == 1)
                    {
                        value = Convert.ToDouble(aux);
                        value = value / 100;
                    }
                    tbIVAIncluido.Text = value.ToString();

                    value = 0;
                    aux = new string('\x0', 50);
                    if (BemaFI32.Bematech_FI_SubTotal_Iva_No_Incluso(ref aux) == 1)
                    {
                        value = Convert.ToDouble(aux);
                        value = value / 100;
                    }
                    tbIVANoIncluido.Text = value.ToString();
                }
            }          
        }

        private void RefreshNumeroCupon()
        {
            short flag = 0;
            string aux = new string('\x0', 6);

            lbCOO.Text = "";
            grbActual.Text = "Comprobante Actual - CERRADO";

            if (BemaFI32.Bematech_FI_FlagsFiscales(ref flag) == 1)
            {
                if ((flag & 0x01) != 0) //if cupón abierto
                {
                    if (BemaFI32.Bematech_FI_NumeroCupon(ref aux) == 1)
                    {
                        lbCOO.Text = "COO: " + aux;
                        grbActual.Text = "Comprobante Actual - ABIERTO";
                    }
                }
            }            

        }

        private void btEfetuaFormaPago_Click(object sender, EventArgs e)
        {
            FormEfectuaFormaPago pago = new FormEfectuaFormaPago();
            pago.ShowDialog();
        }

        private void btRolloAuditoria_Click(object sender, EventArgs e)
        {
            String FileMem = "";
            if (MessageBox.Show("Quieres seleccionar un archivo binário en su computadora?", "Opción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                OpenFileDialog fileOpen = new OpenFileDialog();
                fileOpen.Filter = "Archivo Binario MRA|*.mra|Todos los tipos (*.*)|*.*";
                fileOpen.Title = "Obtener binario..";
                if (fileOpen.ShowDialog() == DialogResult.Cancel)
                    return;
                FileMem = fileOpen.FileName;
            }
            else
            {
                if (MessageBox.Show("Esta operación puede tardar vários minutos, desea continuar?", "Confirmar", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    FileMem = "download.tmp";
                    int ret2 = BemaMFD2PY.BemaDownloadMFD(Configuracion.Puerto, "download.tmp", "0", "0", "0", "0");
                    if (ret2 == 0)
                    {
                        if (MessageBox.Show("Download Completado!\nSelecciona OK para continuar!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information) != DialogResult.OK)
                        {
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error en el Download de las Memorias!\nOperación anulada!\nRet:" + ret2, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            SaveFileDialog fileSave = new SaveFileDialog();
            fileSave.Filter = "Archivo texto TXT|*.txt|Todos los tipos (*.*)|*.*";
            fileSave.Title = "Guardar..";
            if (fileSave.ShowDialog() == DialogResult.Cancel)
                return;

            int ret = BemaMFD2PY.BemaGeraTxtTotal(FileMem, fileSave.FileName);
            if (ret == 0)
            {
                System.Diagnostics.Process.Start("notepad.exe", fileSave.FileName);
            }
            else
            {
                MessageBox.Show("Ret " + ret, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btDownload_Click(object sender, EventArgs e)
        {
            FormDownloadMemorias dw = new FormDownloadMemorias();
            dw.ShowDialog();
        }

        private void testesBemaFIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTestesDLL dll = new FormTestesDLL();
            dll.ShowDialog();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btAbreDebito_Click_1(object sender, EventArgs e)
        {
            FormAbreComprobante abre = new FormAbreComprobante(TipoDocumento.NDEBITO);
            abre.ShowDialog();
            RefreshNumeroCupon();
        }
    }

    class BemaFI32
    {
        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AbreComprobanteDeVenta(string ruc, string nombre);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AbreComprobanteDeVentaEx(string ruc, string nombre, string direccion);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_RetornoImpressoraMFD(ref short ACK, ref short ST1, ref short ST2, ref short ST3);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_VendeArticulo(string Codigo, string descripcion, string alicuota, string tipoCantidad, string cantidad, 
                                                           int casasDecimales, string valorUnitario, string tipoDescuento, string descuento);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_SubTotal([MarshalAs(UnmanagedType.VBByRefStr)] ref string subTotal);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_SubTotal_Iva_Incluso([MarshalAs(UnmanagedType.VBByRefStr)] ref string subTotal);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_SubTotal_Iva_No_Incluso([MarshalAs(UnmanagedType.VBByRefStr)] ref string subTotal);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_NumeroCupon([MarshalAs(UnmanagedType.VBByRefStr)] ref string subTotal);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_ReduccionZ(string date, string hour);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_LecturaX();

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AnulaCupon();

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_IniciaCierreCupon(string incrementDiscount, string incrementDiscountType, string value);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_EfectuaFormaPago(string paymentForm, string value, string payments, string description);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_EfectuaFormaPago(string paymentForm, string value);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_EfectuaFormaPagoDescripcionForma(string paymentForm, string value, string description);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_FinalizarCierreCupon(string message);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AnulaArticuloGenerico(string item);
        
        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_FlagsFiscales(ref short flag);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AbreNotaDeCredito(string nombre, string serie, string ruc, string dia, string mes, string ano, 
                                                               string horas, string minutos, string segundos, string coo);
        
        [DllImport("BemaFI32PY.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_ActivaDesactivaRetornoExtendido(short extendedFlag);              
             
        [DllImport("BemaFI32PY.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_LecturaMemoriaFiscalFecha(string initialDate, string finalDate, string readFlag);

        [DllImport("BemaFI32PY.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_LecturaMemoriaFiscalInforme(string initialReduction, string finalReduction, string readFlag);

        [DllImport("BemaFI32PY.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AnulacionComprobanteFiscal();
        
        [DllImport("BemaFI32PY.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AbreBoletaVenta(string nombre, string ruc, string dv, string domicilio, int simbolo_moneda, short decimales, string descripcion_moneda, string cambio);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AbreNotaCredito(string coo, string name, string RUC, string direccion);

        [DllImport("BemaFI32.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Bematech_FI_AbreNotaDeDebitoMFD(string coo, string name, string RUC, string direccion);
                      

        public static bool AnalisaRetorno(int retorno)
        {
            short ack=9, st1=9, st2=9, st3=9;
            Bematech_FI_RetornoImpressoraMFD(ref ack, ref st1, ref st2, ref st3);

            if (ack == 6 && st1 == 0 && st2 == 0 && retorno == 1)
            {
                return true;
            }
            else
            {
                string msg1 = "(" + ack + "," + st1 + "," + st2 + "," + st3 + ")";
                string msg = "";

                if (st1 >= 128)
                {
                    st1 -= 128;
                    msg += "Sin Papel\n";
                }
                if (st1 >= 64)
                {
                    st1 -= 64;
                    msg += "Poco Papel\n";
                }
                if (st1 >= 32)
                {
                    st1 -= 32;
                    msg += "Error en el Reloj\n";
                }
                if (st1 >= 16)
                {
                    st1 -= 16;
                    msg += "Error en la impresora\n";
                }
                if (st1 >= 8)
                {
                    st1 -= 8;
                    msg += "Comando incorrecto\n";
                }
                if (st1 >= 4)
                {
                    st1 -= 4;
                    msg += "Comando no valido\n";
                }
                if (st1 >= 2)
                {
                    st1 -= 2;
                    msg += "Comprobante fiscal aberto\n";
                }
                if (st1 >= 1)
                {
                    st1 -= 1;
                    msg += "Cantidad de parámetros no valido\n";
                }

                if (st2 >= 128)
                {
                    st2 -= 128;
                    msg += "Tipo de parámetro no valido\n";
                }
                if (st2 >= 64)
                {
                    st2 -= 64;
                    msg += "Memoria fiscal llena\n";
                }
                if (st2 >= 32)
                {
                    st2 -= 32;
                    msg += "Error en la memoria RAM\n";
                }
                if (st2 >= 16)
                {
                    st2 -= 16;
                    msg += "Tasa no programada\n";
                }
                if (st2 >= 8)
                {
                    st2 -= 8;
                    msg += "Todas tasas ya programadas\n";
                }
                if (st2 >= 4)
                {
                    st2 -= 4;
                    msg += "Anulación no permitida\n";
                }
                if (st2 >= 2)
                {
                    st2 -= 2;
                    msg += "RIF no programado\n";
                }
                if (st2 >= 1)
                {
                    st2 -= 1;
                    msg += "Comando no ejecutado\n";
                }
                if (st3 > 0)
                {
                    msg += GetMsgST3(st3);
                }

                string resp = "";
                if (retorno == 0) resp = "Error de Comunicación";
                if (retorno == -1) resp = "Error durante la ejecución";
                if (retorno == -2) resp = "Parámetro no valido";
                if (retorno == -3) resp = "Alicuota no programada";
                if (retorno == -4) resp = "Archivo BemaFI32.INI no encontrado";
                if (retorno == -5) resp = "Error al abrir el puerto de comunicación";
                if (retorno == -6) resp = "Impresora apagada o desconectada";
                if (retorno == -7) resp = "Banco no registrado en el Archivo BemaFI32.ini";
                if (retorno == -8) resp = "Error al crear o Grabar en el archivo Retorno.txt o Status.txt";
                if (retorno == -18) resp = "No fué posíble abrir el archivo INTPOS.001";
                if (retorno == -19) resp = "Parámetros diferentes";
                if (retorno == -20) resp = "Transación anulada por el operador";
                if (retorno == -21) resp = "La transación no fué aprobada";
                if (retorno == -22) resp = "No fué posible finalizar la impresión";
                if (retorno == -23) resp = "No fué posible finalizar la impresión";
                if (retorno == -24) resp = "No fué posible finalizar la operación";
                if (retorno == -25) resp = "No fué posible finalizar la operación";
                if (retorno == -26) resp = "Totalizador no fiscal no programado";
                if (retorno == -27) resp = "Transación ya efectuada";
                if (retorno == -28) resp = "No hay informaciones para imprimir";
                
                string msgBox = "";
                if (msg.Length > 0)
                {
                    msgBox = "Retorno (" + retorno + "): " + resp + "\n" + msg1 + " Mesajes: \n" + msg;
                }
                else
                {
                    msgBox = "Retorno (" + retorno + "): " + resp;
                }
                MessageBox.Show(msgBox, "Respuesta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static string GetMsgST3(short st3)
        {
            string msg = "";
            switch(st3)
            {
                case 0: msg = "COMANDO OK"; break;
                case 1: msg = "COMANDO INVÁLIDO"; break;
                case 2: msg = "ERROR DESCONOCIDO"; break;
                case 3: msg = "NÚMERO DE PARÁMETRO INVÁLIDO"; break;
                case 4: msg = "TIPO DE PARÁMETRO INVÁLIDO"; break;
                case 5: msg = "TODAS LAS ALÍCUOTAS YA PROGRAMADAS"; break;
                case 6: msg = "TOTALIZADOR NO FISCAL YA PROGRAMADO"; break;
                case 7: msg = "COMPROBANTE DE VENTA ABIERTO"; break;
                case 8: msg = "COMPROBANTE DE VENTA ENCERRADO"; break;
                case 9: msg = "ECF OCUPADO"; break;
                case 10: msg = "IMPRESORA EN ERROR"; break;
                case 11: msg = "IMPRESORA SIN PAPEL"; break;
                case 12: msg = "IMPRESORA CON CABEZA LEVANTADA"; break;
                case 13: msg = "IMPRESORA OFF LINE"; break;
                case 14: msg = "ALÍCUOTA NO PROGRAMADA"; break;
                case 15: msg = "TERMINADOR DE STRING FALTANDO"; break;
                case 16: msg = "RECARGO EL DESCUENTO MAYOR QUE EL TOTAL DEL COMPROBANTE DE VENTA"; break;
                case 17: msg = "COMPROBANTE DE VENTA SIN ARTÍCULO VENDIDO"; break;
                case 18: msg = "COMANDO NO EN EFECTIVO"; break;
                case 19: msg = "SIN ESPACIO PARA NUEVAS FORMAS DE PAGO"; break;
                case 20: msg = "FORMA DE PAGO NO PROGRAMADA"; break;
                case 21: msg = "ÍNDICE MAYOR QUE NÚMERO DE FORMA DE PAGO"; break;
                case 22: msg = "FORMAS DE PAGO ENCERRADAS"; break;
                case 23: msg = "COMPROBANTE NO TOTALIZADO"; break;
                case 24: msg = "COMANDO MAYOR QUE 7Fh (127d)"; break;
                case 25: msg = "COMPROBANTE DE VENTA ABIERTO Y SIN ÍTEM"; break;
                case 26: msg = "ANULACIÓN NO INMEDIATAMENTE DESPUÉS DE"; break;
                case 27: msg = "ANULACIÓN YA EFECTUADA"; break;
                case 28: msg = "COMPROBANTE DE CRÉDITO EL DÉBITO NO PERMITIDO O YA EMITIDO"; break;
                case 29: msg = "MEDIO DE PAGO NO PERMITE TEF"; break;
                case 30: msg = "SIN COMPROBANTE NO FISCAL ABIERTO"; break;
                case 31: msg = "COMPROBANTE DE CRÉDITO EL DÉBITO YA ABIERTO"; break;
                case 32: msg = "REIMPRESIÓN NO PERMITIDA"; break;
                case 33: msg = "COMPROBANTE NO FISCAL YA ABIERTO"; break;
                case 34: msg = "TOTALIZADOR NO FISCAL NO PROGRAMADO"; break;
                case 35: msg = "COMPROBANTE NO FISCAL SIN ÍTEM VENDIDO"; break;
                case 36: msg = "RECARGO Y DESCUENTO MAYOR QUE TOTAL CNF"; break;
                case 37: msg = "FORMA DE PAGO NO INDICADO"; break;
                case 38: msg = "FORMA DE PAGO DIFERENTE DEL TOTAL DEL RECIBIMIENTO"; break;
                case 39: msg = "NO PERMITIDO MÁS DE UNA RETIRADA DE CAJA O APORTE"; break;
                case 40: msg = "INFORME GERENCIAL YA PROGRAMADO"; break;
                case 41: msg = "INFORME GERENCIAL NO PROGRAMADO"; break;
                case 42: msg = "INFORME GERENCIAL NO PERMITIDO"; break;
                case 43: msg = "MFD NO INICIALIZADA"; break;
                case 44: msg = "MFD AUSENTE"; break;
                case 45: msg = "MFD SIN NÚMERO DE SERIE"; break;
                case 46: msg = "MFD YA INICIALIZADA"; break;
                case 47: msg = "MFD LLENA"; break;
                case 48: msg = "COMPROBANTE NO FISCAL ABIERTO"; break;
                case 49: msg = "MEMORIA FISCAL DESCONECTADA"; break;
                case 50: msg = "MEMORIA FISCAL SIN NÚMERO DE SERIE DE LA MFD"; break;
                case 51: msg = "MEMORIA FISCAL LLENA"; break;
                case 52: msg = "FECHA INICIAL INVÁLIDA"; break;
                case 53: msg = "FECHA FINAL INVÁLIDA"; break;
                case 54: msg = "CONTADOR DE REPORTE Z INICIAL INVÁLIDO"; break;
                case 55: msg = "CONTADOR DE REPORTE Z FINAL INVÁLIDO"; break;
                case 56: msg = "ERROR DE UBICACIÓN"; break;
                case 57: msg = "DATOS DEL RTC INCORRECTOS"; break;
                case 58: msg = "FECHA ANTERIOR AL ÚLTIMO DOCUMENTO EMITIDO"; break;
                case 59: msg = "NO EN INTERVENCIÓN TÉCNICA"; break;
                case 60: msg = "EN INTERVENCIÓN TÉCNICA"; break;
                case 61: msg = "ERROR EN LA MEMORIA DE TRABAJO"; break;
                case 62: msg = "YA HUBO MOVIMIENTO EN EL DÍA"; break;
                case 63: msg = "BLOQUEO POR RZ"; break;
                case 64: msg = "FORMA DE PAGO ABIERTA"; break;
                case 65: msg = "AGUARDANDO PRIMER PROPIETARIO"; break;
                case 66: msg = "AGUARDANDO RZ"; break;
                case 67: msg = "ECF O TIENDA IGUAL A CERO"; break;
                case 68: msg = "COMPROBANTE ADICIONAL NO PERMITIDO"; break;
                case 69: msg = "DESCUENTO MAYOR QUE TOTAL VENDIDO EN IVA"; break;
                case 70: msg = "RECIBIMIENTO NO FISCAL NULO NO PERMITIDO"; break;
                case 71: msg = "RECARGO O DESCUENTO MAYOR QUE TOTAL NO FISCAL"; break;
                case 72: msg = "MEMORIA FISCAL LLENA PARA NUEVO CARTUCHO"; break;
                case 73: msg = "ERROR DE GRABACIÓN EN LA MF"; break;
                case 74: msg = "ERROR DE GRABACIÓN EN LA MRA"; break;
                case 75: msg = "DATOS DEL RTC ANTERIORES AL ÚLTIMO DOC ALMACENADO"; break;
                case 76: msg = "MEMORIA FISCAL SIN ESPACIO PARA GRABAR LECTURAS DE LA MFD"; break;
                case 77: msg = "MEMORIA FISCAL SIN ESPACIO PARA GRABAR VERSIÓN DEL SB"; break;
                case 78: msg = "DESCRIPCIÓN IGUAL A DEFAULT NO PERMITIDO"; break;
                case 79: msg = "EXTRAPOLADO NÚMERO DE REPETICIONES PERMITIDAS"; break;
                case 80: msg = "COPIA DEL CLIENTE DEL COMPROBANTE DE CRÉDITO O DÉBITO NO PERMITIDO"; break;
                case 81: msg = "PARCELACIÓN FUERA DE LA SECUENCIA"; break;
                case 82: msg = "COMPROBANTE DE CRÉDITO O DÉBITO ABIERTO"; break;
                case 83: msg = "TEXTO CON SECUENCIA DE ESC INVÁLIDA"; break;
                case 84: msg = "TEXTO CON SECUENCIA DE ESC INCOMPLETA"; break;
                case 85: msg = "VENTA CON VALOR NULO"; break;
                case 86: msg = "RECTIFICACIÓN DE VALOR NULO"; break;
                case 87: msg = "FORMA DE PAGO DIFERENTE DEL TOTAL DE LA RETIRADA DE CAJA"; break;
                case 88: msg = "REPORTE Z NO PERMITIDO EN INTERVENCIÓN TÉCNICA"; break;
                case 89: msg = "AGUARDANDO RZ PARA ENTRADA EN INTERVENCIÓN TÉCNICA"; break;
                case 90: msg = "FORMA DE PAGO CON VALOR NULO NO PERMITIDO"; break;
                case 91: msg = "RECARGO Y DESCUENTO MAYOR QUE VALOR DEL ÍTEM"; break;
                case 92: msg = "AUTENTICACIÓN NO PERMITIDA"; break;
                case 93: msg = "TIMEOUT AL VALIDAR"; break;
                case 94: msg = "COMANDO NO EJECUTADO EN IMPRESORA BOLETO DE PASAJE"; break;
                case 95: msg = "COMANDO NO EJECUTADO EN IMPRESORA DE COMPROBANTE DE VENTA"; break;
                case 96: msg = "COMPROBANTE NO FISCAL ENCERRADO"; break;
                case 97: msg = "PARÁMETRO NO ASCII EN CAMPO ASCII"; break;
                case 98: msg = "PARÁMETRO NO ASCII NUMÉRICO EN CAMPO ASCII NUMÉRICO"; break;
                case 99: msg = "TIPO DE TRANSPORTE INVÁLIDO"; break;
                case 100: msg = "FECHA Y HORA INVÁLIDA"; break;
                case 101: msg = "SIN INFORME GERENCIAL O COMPROBANTE DE CRÉDITO O DÉBITO ABIERTO"; break;
                case 102: msg = "NÚMERO DEL TOTALIZADOR NO FISCAL INVÁLIDO"; break;
                case 103: msg = "PARÁMETRO DE RECARGO O DESCUENTO INVÁLIDO"; break;
                case 104: msg = "RECARGO O DESCUENTO EN RETIRADA DE CAJA O APORTE NO PERMITIDO"; break;
                case 105: msg = "NÚMERO DEL INFORME GERENCIAL INVÁLIDO"; break;
                case 106: msg = "FORMA DE PAGO ORIGEN NO PROGRAMADA"; break;
                case 107: msg = "FORMA DE PAGO DESTINO NO PROGRAMADA"; break;
                case 108: msg = "RECTIFICACIÓN MAYOR QUE FORMA PAGO"; break;
                case 109: msg = "SIGNO NUMÉRICO EN LA CODIFICACIÓN GT NO PERMITIDO"; break;
                case 110: msg = "ERROR EN LA INICIALIZACIÓN DE LA MF"; break;
                case 111: msg = "NOMBRE DEL TOTALIZADOR EN BLANCO NO PERMITIDO"; break;
                case 112: msg = "FECHA Y HORA ANTERIORES AL ÚLTIMO DOC ALMACENADO"; break;
                case 113: msg = "PARÁMETRO DE RECARGO O DESCUENTO INVÁLIDO"; break;
                case 114: msg = "ÍTEM ANTERIOR A LOS TRESCIENTOS ÚLTIMOS"; break;
                case 115: msg = "ÍTEM NO EXISTE O YA CANCELADO"; break;
                case 116: msg = "CÓDIGO CON ESPACIOS NO PERMITIDO"; break;
                case 117: msg = "DESCRIPCIÓN SIN SIGNO ALFABÉTICO NO PERMITIDO"; break;
                case 118: msg = "RECARGO MAYOR QUE VALOR DEL ÍTEM"; break;
                case 119: msg = "DESCUENTO MAYOR QUE VALOR DEL ÍTEM"; break;
                case 120: msg = "DESCUENTO EN ISS NO PERMITIDO"; break;
                case 121: msg = "RECARGO EN ÍTEM YA EFECTUADO"; break;
                case 122: msg = "DESCUENTO EN ÍTEM YA EFECTUADO"; break;
                case 123: msg = "ERROR EN LA MEMORIA FISCAL LLAMAR ACREDITADOS"; break;
                case 124: msg = "AGUARDANDO GRABACIÓN EN LA MEMORIA FISCAL"; break;
                case 125: msg = "SIGNO REPETIDO EN LA CODIFICACIÓN DEL GT"; break;
                case 126: msg = "VERSIÓN YA GRABADA EN LA MEMORIA FISCAL"; break;
                case 127: msg = "PASÓ EN LÍMITE DE CAPACIDAD EN EL CHEQUE"; break;
                case 128: msg = "TIMEOUT EN LA LECTURA DEL CHEQUE"; break;
                case 129: msg = "MES INVÁLIDO"; break;
                case 130: msg = "COORDINADA INVÁLIDA"; break;
                case 131: msg = "SOBREPUESTO EL TEXTO"; break;
                case 132: msg = "SOBREPUESTO EL TEXTO EN EL VALOR"; break;
                case 133: msg = "SOBREPUESTO EL TEXTO EN EL EXTENSO"; break;
                case 134: msg = "SOBREPUESTO EL TEXTO EN EL FAVORECIDO"; break;
                case 135: msg = "SOBREPUESTO EL TEXTO EN LA LOCALIDAD"; break;
                case 136: msg = "SOBREPUESTO EL TEXTO EN EL OPCIONAL"; break;
                case 137: msg = "SOBREPUESTO EL TEXTO EN EL DÍA"; break;
                case 138: msg = "SOBREPUESTO EL TEXTO EN EL MES"; break;
                case 139: msg = "SOBREPUESTO EL TEXTO EN EL AÑO"; break;
                case 140: msg = "USANDO MFD DE OTRO ECF"; break;
                case 141: msg = "PRIMER DATO DIFERENTE DE ESC O 1C"; break;
                case 142: msg = "NO PERMITIDO ALTERAR SIN INTERVENCIÓN TÉCNICA"; break;
                case 143: msg = "DATOS DE LA ÚLTIMA RZ CORROMPIDOS"; break;
                case 144: msg = "COMANDO NO PERMITIDO EN EL MODO INICIALIZACIÓN"; break;
                case 145: msg = "AGUARDANDO AJUSTE DE RELOJ"; break;
                case 146: msg = "MFD YA INICIALIZADA PARA OTRA MF"; break;
                case 147: msg = "AGUARDANDO AJUSTE DEL RELOJ O DESBLOQUEO POR EL TECLADO"; break;
                case 148: msg = "VALOR FORMA DE PAGO MAYOR QUE MÁXIMO PERMITIDO"; break;
                case 149: msg = "NOMBRE DE REGISTRO EN BLANCO"; break;
                case 150: msg = "NOMBRE COMERCIAL EN BLANCO"; break;
                case 151: msg = "DIRECCIÓN EN BLANCO"; break;
                case 152: msg = "RECTIFICACIÓN DE CDC NO PERMITIDO"; break;
                case 153: msg = "DATOS DEL PROPIETARIO IGUALES AL ACTUAL"; break;
                case 154: msg = "RECTIFICACIÓN DE FORMA DE PAGO NO PERMITIDA"; break;
                case 155: msg = "DESCRIPCIÓN FORMA DE PAGO IGUAL YA PROGRAMADA"; break;
                case 156: msg = "AJUSTE DE HORARIO DE VERANO SÓLO INMEDIATAMENTE DESPUÉS DE RZ"; break;
                case 157: msg = "IT NO PERMITIDA MF RESERVADA PARA RZ"; break;
                case 158: msg = "SEÑA DE CNPJ (CATASTRO NACIONAL DE PERSONA JURÍDICA) INVÁLIDA"; break;
                case 159: msg = "TIMEOUT EN LA INICIALIZACIÓN DE LA NUEVA MF"; break;
                case 160: msg = "NO ENCONTRADOS DATOS EN LA MFD"; break;
                case 161: msg = "RETIRADA DE CAJA O APORTE DEBEN SER ÚNICOS EN EL CNF"; break;
                case 162: msg = "ÍNDICE DE LA FORMA DE PAGO NULO NO PERMITIDO"; break;
                case 163: msg = "UF DESTINO INVÁLIDO"; break;
                case 164: msg = "TIPO DE TRANSPORTE INCOMPATIBLE CON UF DE DESTINO"; break;
                case 165: msg = "DESCRIPCIÓN DEL PRIMER ÍTEM DEL BOLETO DE PASAJE DIFERENTE DE 'TARIFA'"; break;
                case 166: msg = "AGUARDANDO IMPRESIÓN DE CHEQUE O AUTENTICACIÓN"; break;
                case 167: msg = "NO PERMITIDA PROGRAMACIÓN RUC Y DV CON ESPACIOS EN BLANCO"; break;
                case 168: msg = "NO PERMITIDA PROGRAMACIÓN UF CON ESPACIOS EN BLANCO"; break;
                case 169: msg = "NÚMERO DE IMPRESIONES DE LA CINTA DETALLE EN ESTA INTERVENCIÓN TÉCNICA AGOTADO"; break;
                case 170: msg = "CCOMPROBANTE FISCAL YA HECHO SUBTOTAL"; break;
                case 171: msg = "COMPROBANTE NO HECHO SUBTOTAL"; break;
                case 172: msg = "RECARGO EN SUBTOTAL YA EFECTUADO"; break;
                case 173: msg = "DESCUENTO EN SUBTOTAL YA EFECTUADO"; break;
                case 174: msg = "RECARGO NULO NO PERMITIDO"; break;
                case 175: msg = "DESCUENTO NULO NO PERMITIDO"; break;
                case 176: msg = "ANULACIÓN DE RECARGO O DESCUENTO EN SUBTOTAL NO PERMITIDO"; break;
                case 177: msg = "FECHA INVÁLIDA"; break;
                case 178: msg = "VALOR DEL CHEQUE NULO NO PERMITIDO"; break;
                case 179: msg = "VALOR DEL CHEQUE INVÁLIDO"; break;
                case 180: msg = "CHEQUE SIN LOCALIDAD NO PERMITIDO"; break;
                case 181: msg = "ANULACIÓN DE RECARGO EN ÍTEM NO PERMITIDO"; break;
                case 182: msg = "ANULACIÓN DE DESCUENTO EN ÍTEM NO PERMITIDO"; break;
                case 183: msg = "NÚMERO MÁXIMO DE ARTÍCULOS IMPLICADOS"; break;
                case 184: msg = "NÚMERO DE ÍTEM NULO NO PERMITIDO"; break;
                case 185: msg = "MÁS QUE DOS ALÍCUOTAS DIFERENTES EN EL BOLETO DE PASAJE NO PERMITIDO"; break;
                case 186: msg = "RECARGO O DESCUENTO EN ARTÍCULO NO PERMITIDO"; break;
                case 187: msg = "ANULACIÓN DE RECARGO O DESCUENTO EN ARTÍCULO NO PERMITIDO"; break;
                case 188: msg = "MODELO YA IMPRESO"; break;
                case 189: msg = "TEXTO OPCIONAL DEL CHEQUE EXCEDIÓ MÁXIMO PERMITIDO"; break;
                case 190: msg = "IMPRESIÓN AUTOMÁTICA EN EL REVERSO NO PERMITIDO EN ESTE EQUIPO"; break;
                case 191: msg = "TIMEOUT EN LA INSERCIÓN DEL CHEQUE"; break;
                case 192: msg = "OVERFLOW EN LA CAPACIDAD DE TEXTO DEL COMPROBANTE DE CRÉDITO O DÉBITO"; break;
                case 193: msg = "PROGRAMACIÓN DE ESPACIOS ENTRE CUPONES, MENOR QUE EL MÍNIMO PERMITIDO"; break;
                case 194: msg = "EQUIPAMIENTO NO POSEE LECTOR DE CHEQUE"; break;
                case 195: msg = "PROGRAMACIÓN DE ALÍCUOTA CON VALOR NULO NO PERMITIDO"; break;
                case 196: msg = "PARÁMETRO BAUD RATE INVÁLIDO"; break;
                case 197: msg = "CONFIGURACIÓN PERMITIDA SOLAMENTE POR LA PUERTA DE FISCO"; break;
                case 198: msg = "VALOR TOTAL DEL ARTÍCULO EXCEDE 11 DÍGITOS"; break;
                case 199: msg = "PROGRAMACIÓN DE LA MONEDA CON ESPACIOS EN BLANCO NO PERMITIDO"; break;
                case 200: msg = "CASAS DECIMALES DEBEN SER PROGRAMADAS CON 2 Ó 3"; break;
                case 201: msg = "NO PERMITE CATASTRAR USUARIOS DIFERENTES EN LA MISMA MFD"; break;
                case 202: msg = "IDENTIFICACIÓN DEL CONSUMIDOR NO PERMITIDA PARA RETIRADA DE CAJA O APORTE"; break;
                case 203: msg = "CASAS DECIMALES EN CANTIDAD MAYOR QUE LA PERMITIDA"; break;
                case 204: msg = "CASAS DECIMALES DEL UNITARIO MAYOR QUE LA PERMITIDA"; break;
                case 205: msg = "POSICIÓN RESERVADA PARA ICMS"; break;
                case 206: msg = "POSICIÓN RESERVADA PARA ISS"; break;
                case 207: msg = "TODAS LAS ALÍCUOTAS CON LA MISMA VINCULACIÓN NO PERMITIDO"; break;
                case 208: msg = "FECHA DE EMBARQUE ANTERIOR A LA FECHA DE EMISIÓN"; break;
                case 214: msg = "INTERVALO INVÁLIDO"; break;
                case 215: msg = "CONTRIBUYENTE YA PROGRAMADO"; break;
                case 217: msg = "DETECTADA ABERTURA DEL EQUIPO"; break;
                case 4113: msg = "CANTIDÁD MAXIMA DE DOCUMENTOS ALCANZADA"; break;
                case 4114: msg = "DATOS DEL CONTRIBUYENTE EM BLANCO"; break;
                case 4115: msg = "TIMBRADO NO PROGRAMADO"; break;
            }
            return msg;
        }
    }

    class BemaMFD2PY
    {
        [DllImport("BemaMFD2PY.dll")]
        public static extern int verificarConexion(string idMarca, string idModelo, string strPuerto);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int obtenerEncabezado(string idMarca, string idModelo, string strArchivo);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int leerMemoriaFiscalArchivo(string idMarca, string idModelo, string fechaDesde, string fechaHasta, string strArchivo, string archivoMemoria);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int leerMemoriaAuditoriaArchivo(string idMarca, string idModelo, string fechaDesde, string fechaHasta, string strArchivo, string archivoMemoria);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int BemaGeneraBDTotal(string archivoMA, string strArchivoBD);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int BemaGeraTxtTotal(string archivoMA, string strArchivoTXT);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int BemaDownloadMF(string puerto, string strArchivoMF);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int BemaDownloadMFD(string szCom, string szFileName, string tipo, string p1, string p2, string p3);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int BemaRelatorioMFTxt(string szMemFileName, string szReportFileName, string szTipo, string szParam1, string szParam2);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int BemaRelatorioMFRtf(string szMemFileName, string szReportFileName, string szTipo, string szParam1, string szParam2);

        [DllImport("BemaMFD2PY.dll")]
        public static extern int BemaImprimeFitaDetalhe(string szCom, string tipo, string p1, string p2, string p3);
    }

    static class Configuracion
    {
        static string puerto;
        static string modelo;
        static string marca;

        public static string Puerto
        {
            get { return puerto; }
            set { puerto = value; }
        }
        public static string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }
        public static string Marca
        {
            get { return marca; }
            set { marca = value; }
        }

        public static bool Exists()
        {
            ConfigFile cfg = new ConfigFile();
            return cfg.exists();
        }

        public static void LoadFromFile()
        {
            ConfigFile cfg = new ConfigFile();
            if (!cfg.exists())
            {
                puerto = "USB";
                marca = "BEMATECH";
                modelo = "001";
                SaveToFile();
            }
            puerto = cfg.readKey("PUERTO");
            modelo = cfg.readKey("MODELO");
            marca = cfg.readKey("MARCA");
        }

        public static void SaveToFile()
        {
            ConfigFile cfg = new ConfigFile();
            cfg.writeKey("PUERTO", puerto);
            cfg.writeKey("MODELO", modelo);
            cfg.writeKey("MARCA", marca);
        }
    }

    class ConfigFile
    {
        String FileName;

        public ConfigFile()
        {
            FileName = "FiscalAppConfig.cfg";
        }
        public String readKey(String key)
        {
            StreamReader reader = File.OpenText(FileName);
            String line, findKey, value;
            findKey = key + "=";

            while ((line = reader.ReadLine()) != null)
            {
                if (line.Contains(findKey))
                {
                    value = line.Substring(findKey.Length);
                    reader.Close();
                    return value;
                }
            }
            reader.Close();
            return "";
        }

        public bool writeKey(String key, String value)
        {
            if (!File.Exists(FileName))
            {
                File.CreateText(FileName).Close();
            }
            bool achouChave = false;
            StreamReader reader = File.OpenText(FileName);
            String line, findKey;
            findKey = key + "=";
            List<String> cfgFileLines = new List<string>();
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Contains(findKey))
                {
                    line = findKey + value;
                    achouChave = true;
                }
                cfgFileLines.Add(line);
            }
            reader.Close();

            File.Delete(FileName);
            File.CreateText(FileName).Close();

            StreamWriter writer = new StreamWriter(FileName);
            writer.Flush();

            if (achouChave == false)
            {
                cfgFileLines.Add(findKey + value);
            }
            for (int i = 0; i < cfgFileLines.Count; i++)
            {
                writer.WriteLine(cfgFileLines[i]);
            }
            writer.Close();
            return true;
        }

        public bool exists()
        {
            FileInfo file = new FileInfo(FileName);
            return file.Exists;
        }
    }

    class Utils
    {
        public static void FiltraValoresFinanceiros(object sender, KeyPressEventArgs e)
        {
            const string numeros = ",0123456789";
            char key = e.KeyChar;
            e.KeyChar = (numeros.IndexOf(key) != -1) || (key == (char)Keys.Back) ? key : (char)Keys.None;
        }

        public static void FiltraNumeros(object sender, KeyPressEventArgs e)
        {
            const string numeros = "0123456789";
            char key = e.KeyChar;
            e.KeyChar = (numeros.IndexOf(key) != -1) || (key == (char)Keys.Back) ? key : (char)Keys.None;
        }
    }
}
