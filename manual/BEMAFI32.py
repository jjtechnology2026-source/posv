import ctypes

# 🔹 Ajusta esta ruta a donde realmente tengas la DLL
DLL_PATH = r"C:\Users\Abraham\Desktop\Homologacion\pruebas de Bemafi64\BemaFI64.DLL"

# Cargar la DLL
bema = ctypes.WinDLL(DLL_PATH)

# -------------------
# Declaración de funciones
# -------------------

#Finaliza cierre cupon con QR
bema.Bematech_FI_FinalizaCierreCuponCodigoBarrasMFD.restype = ctypes.c_int
bema.Bematech_FI_FinalizaCierreCuponCodigoBarrasMFD.argtypes = [
    ctypes.c_char_p,  # cMensaje
    ctypes.c_char_p,  # cTipoCodigo
    ctypes.c_char_p,  # cCodigo
    ctypes.c_int,     # iAltura
    ctypes.c_int,     # iLargura
    ctypes.c_int,     # iPosicionCaracteres
    ctypes.c_int,     # iFonte
    ctypes.c_int,     # iMargen
    ctypes.c_int,     # iCorreccionErrores
    ctypes.c_int      # iColunas
]

#Genera QR
bema.Bematech_FI_CodigoBarrasPDF417MFD.restype = ctypes.c_int
bema.Bematech_FI_CodigoBarrasPDF417MFD.argtypes = [ctypes.c_int, ctypes.c_int, ctypes.c_int, ctypes.c_int, ctypes.c_char_p]

# Acciona guillotina
bema.Bematech_FI_AccionaGuillotinaMFD.restype = ctypes.c_int
bema.Bematech_FI_AccionaGuillotinaMFD.argtypes = [ctypes.c_int]

# Abre / cierra puerto serial
bema.Bematech_FI_AbrePuertaSerial.restype = ctypes.c_int
bema.Bematech_FI_AbrePuertaSerial.argtypes = []

bema.Bematech_FI_CierraPuertaSerial.restype = ctypes.c_int
bema.Bematech_FI_CierraPuertaSerial.argtypes = []

# Número de cupón (string de salida)
bema.Bematech_FI_NumeroCupon.restype = ctypes.c_int
bema.Bematech_FI_NumeroCupon.argtypes = [ctypes.c_char_p]

# Número de comprobante fiscal
bema.Bematech_FI_NumeroComprobanteFiscal.restype = ctypes.c_int
bema.Bematech_FI_NumeroComprobanteFiscal.argtypes = [ctypes.c_char_p]

# Abrir comprobante de venta extendido
bema.Bematech_FI_AbreComprobanteDeVentaEx.restype = ctypes.c_int
bema.Bematech_FI_AbreComprobanteDeVentaEx.argtypes = [ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p]

# Abrir N/C
bema.Bematech_FI_AbreComprobanteDeVentaEx.restype = ctypes.c_int
bema.Bematech_FI_AbreComprobanteDeVentaEx.argtypes = [ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p]

# Verifica impresora encendida
bema.Bematech_FI_VerificaImpresoraPrendida.restype = ctypes.c_int
bema.Bematech_FI_VerificaImpresoraPrendida.argtypes = []

# Vende artículo
bema.Bematech_FI_VendeArticulo.restype = ctypes.c_int
bema.Bematech_FI_VendeArticulo.argtypes = [
    ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p,
    ctypes.c_char_p, ctypes.c_int, ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p
]

# Anula artículo anterior
bema.Bematech_FI_AnulaArticuloAnterior.restype = ctypes.c_int
bema.Bematech_FI_AnulaArticuloAnterior.argtypes = []

# Lectura X serial
bema.Bematech_FI_LecturaXSerial.restype = ctypes.c_int
bema.Bematech_FI_LecturaXSerial.argtypes = []

# Inicia cierre cupón
bema.Bematech_FI_IniciaCierreCupon.restype = ctypes.c_int
bema.Bematech_FI_IniciaCierreCupon.argtypes = [ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p]

# Efectúa forma de pago
bema.Bematech_FI_EfectuaFormaPago.restype = ctypes.c_int
bema.Bematech_FI_EfectuaFormaPago.argtypes = [ctypes.c_char_p, ctypes.c_char_p]

# Finalizar cierre cupón
bema.Bematech_FI_FinalizarCierreCupon.restype = ctypes.c_int
bema.Bematech_FI_FinalizarCierreCupon.argtypes = [ctypes.c_char_p]

# Anula cupón
bema.Bematech_FI_AnulaCupon.restype = ctypes.c_int
bema.Bematech_FI_AnulaCupon.argtypes = []

# Reducción Z
bema.Bematech_FI_ReduccionZ.restype = ctypes.c_int
bema.Bematech_FI_ReduccionZ.argtypes = [ctypes.c_char_p, ctypes.c_char_p]

# Reducción Z COO
bema.Bematech_FI_LecturaMemoriaFiscalSerialReduccion.restype = ctypes.c_int
bema.Bematech_FI_LecturaMemoriaFiscalSerialReduccion .argtypes = [ctypes.c_char_p, ctypes.c_char_p]

# Lectura X
bema.Bematech_FI_LecturaX.restype = ctypes.c_int
bema.Bematech_FI_LecturaX.argtypes = []

# Informe gerencial
bema.Bematech_FI_InformeGerencial.restype = ctypes.c_int
bema.Bematech_FI_InformeGerencial.argtypes = [ctypes.c_char_p]

# Cierra informe gerencial
bema.Bematech_FI_CierraInformeGerencial.restype = ctypes.c_int
bema.Bematech_FI_CierraInformeGerencial.argtypes = []

# Número de serie (string de salida)
bema.Bematech_FI_NumeroSerie.restype = ctypes.c_int
bema.Bematech_FI_NumeroSerie.argtypes = [ctypes.c_char_p]

# Abrir comprobante de venta extendido
bema.Bematech_FI_AbreComprobanteDeVentaEx.restype = ctypes.c_int
bema.Bematech_FI_AbreComprobanteDeVentaEx.argtypes = [
    ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p
]

# Efectuar forma de pago
bema.Bematech_FI_EfectuaFormaPago.restype = ctypes.c_int
bema.Bematech_FI_EfectuaFormaPago.argtypes = [ctypes.c_char_p, ctypes.c_char_p]

# Inicia cierre cupón
bema.Bematech_FI_IniciaCierreCupon.restype = ctypes.c_int
bema.Bematech_FI_IniciaCierreCupon.argtypes = [
    ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p
]

# Inicia cierre cupón IGTF
bema.Bematech_FI_IniciaCierreCuponIGTF.restype = ctypes.c_int
bema.Bematech_FI_IniciaCierreCuponIGTF.argtypes = [ctypes.c_char_p]
  
# Finalizar cierre cupón
bema.Bematech_FI_FinalizarCierreCupon.restype = ctypes.c_int
bema.Bematech_FI_FinalizarCierreCupon.argtypes = [ctypes.c_char_p]

# -------------------
# Ejemplos de uso
# -------------------
def GeneraQR():
    """GeneraQR"""
    retorno = bema.Bematech_FI_CodigoBarrasPDF417MFD(4, 3, 2, 0, ctypes.c_char_p("www.posvenezuela.com".encode("latin-1")))

def Finalizar_cierre_cupónQR():
    """CIERRE CUPON QR"""
    retorno = bema.Bematech_FI_FinalizaCierreCuponCodigoBarrasMFD(ctypes.c_char_p("gracias".encode("latin-1")), ("PDF417".encode("latin-1")), ctypes.c_char_p("www.posvenezuela.com".encode("latin-1")), 100, 1, 3, 0, 5, 4, 5) 

def ejemplo_abre_cupon():
    """Abrir comprobante de venta (cliente, dirección, RIF)"""
    retorno = bema.Bematech_FI_AbreComprobanteDeVentaEx(
        b"KARLA EURRESTA",   # Nombre cliente
        b"Caracas",          # Dirección
        b"V-16926747"        # RIF
    )
    print("AbreComprobanteDeVentaEx → Código:", retorno)

def efectuaformapagoDebito():
    "Efecua Forma de Pago"
    retorno = bema.Bematech_FI_EfectuaFormaPago(b"Debito",b"20000")
print("efectuaformapagoDebito → Código:")  

def efectuaformapagodivisa():
    "Efecua Forma de Pago"
    retorno = bema.Bematech_FI_EfectuaFormaPago(b"divisa",b"20000")
print("efectuaformapagoDebito → Código:") 

def efectuaformapagoBinance():
    "Efecua Forma de Pago"
    retorno = bema.Bematech_FI_EfectuaFormaPago(b"Binance",b"20000")
print("efectuaformapagoDebito → Código:")

#def efectuaformapagoZelle():
#    "Efecua Forma de Pago"
#    retorno = bema.Bematech_FI_EfectuaFormaPago(b"Zelle",b"20000")
#print("efectuaformapagoDebito → Código:") 

#def efectuaformapagoAmazon():
#    "Efecua Forma de Pago"
#    retorno = bema.Bematech_FI_EfectuaFormaPago(b"Amazon",b"20000")
#print("efectuaformapagoDebito → Código:") 

def ejemplo_inicia_cierre_igtf():
    """Inicia cierre de cupón IGTF"""
    retorno = bema.Bematech_FI_IniciaCierreCuponIGTF(b"2300,00")
    print("IniciaCierreCuponIgtf → Código:", retorno)

def ejemplo_finaliza_cierre():
    """Finaliza el cierre del cupón"""
    retorno = bema.Bematech_FI_FinalizarCierreCupon(b"Gracias por su compra")
    print("FinalizarCierreCupon → Código:", retorno)


def ejemplo_lectura_x():
    """Ejecuta una lectura X"""
    retorno = bema.Bematech_FI_LecturaX()
    print("LecturaX → Código:", retorno)
    
def ejemplo_lectura_x_serial():
    """Ejecuta una lectura X"""
    retorno = bema.Bematech_FI_LecturaXSerial()
    print("LecturaX Serial → Código:", retorno)

def ejemplo_lectura_z():
    """Ejecuta una lectura X"""
    retorno = bema.Bematech_FI_ReduccionZ(ctypes.c_char_p("".encode("latin-1")),ctypes.c_char_p("".encode("latin-1")))
    print("LecturaZ → Código:", retorno)

def ejemplo_lectura_z_serial():
    """Ejecuta una lectura Z SErial"""
    retorno = bema.Bematech_FI_LecturaMemoriaFiscalSerialReduccion (ctypes.c_char_p("2107".encode("latin-1")),ctypes.c_char_p("2107".encode("latin-1")))
    print("LecturaZSerial → Código:", retorno)

def ejemplo_numero_cupon():
    """Lee el número de cupón actual"""
    buffer = ctypes.create_string_buffer(20)  # espacio para la respuesta
    retorno = bema.Bematech_FI_NumeroCupon(buffer)
    print("NumeroCupon → Código:", retorno, " Valor:", buffer.value.decode("latin-1"))

def ejemplo_vender_item():
    """Ejemplo de venta de un artículo ficticio"""
    retorno = bema.Bematech_FI_VendeArticulo(
        b"001",          # Código
        b"PRODUCTO X",   # Descripción
        b"01",           # Alicuota
        b"I",            # Tipo cantidad
        b"1",            # Cantidad
        2,               # Decimales
        b"9901300",       # Valor unitario
        b"%",            # Tipo descuento
        b"0000"             # Valor descuento
    )
    print("VendeArticulo → Código:", retorno)

def ejemplo_inicia_cierre():
    """Inicia cierre de cupón normal"""
    retorno = bema.Bematech_FI_IniciaCierreCupon(
    b"D",
    b"%",
    b"0000"
    )
    print("IniciaCierreCupon → Código:", retorno)

if __name__ == "__main__":
    ejemplo_lectura_z()
    ejemplo_lectura_z_serial()
    ejemplo_lectura_x_serial()
    ejemplo_lectura_x()
    ejemplo_numero_cupon()
    ejemplo_vender_item()
    ejemplo_abre_cupon()
    ejemplo_inicia_cierre()
    #efectuaformapagoAmazon()
    efectuaformapagoDebito()
    efectuaformapagodivisa()
    #efectuaformapagoZelle()
    ejemplo_inicia_cierre_igtf()
    GeneraQR()
    Finalizar_cierre_cupónQR()
    ejemplo_finaliza_cierre()