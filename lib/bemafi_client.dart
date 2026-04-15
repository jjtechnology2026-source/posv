abstract class BemaFiClient {
  int abrePuertaSerial();
  int cierraPuertaSerial();
  int verificaImpresoraPrendida();
  int anulaCupon();

  int abreComprobanteDeVentaEx({
    required String rif,
    required String nombre,
    required String direccion,
  });

  int vendeArticulo({
    required String codigo,
    required String descripcion,
    required String alicuota,
    required String tipoCantidad,
    required String cantidad,
    required int casasDecimales,
    required String valorUnitario,
    required String tipoDescuento,
    required String descuento,
  });

  int iniciaCierreCupon({
    required String incrementoDescuento,
    required String tipoIncrementoDescuento,
    required String valorIncrementoDescuento,
  });

  int iniciaCierreCuponIGTF(String valorIgtf);

  int efectuaFormaPago({
    required String formaPago,
    required String valorFormaPago,
  });

  int finalizarCierreCupon(String mensaje);

  int abreNotaDeCredito({
    required String nombre,
    required String rif,
    required String direccion,
    required String serialImpresoraOriginal,
    required String nroFacturaOriginal,
    required String fechaOriginal,
    required String horaOriginal,
    required String textoAdicional,
  });

  int abreComprobanteNoFiscalVinculado({
    required String formaPago,
    required String valor,
    required String numeroCuponVinculado,
  });

  int imprimeComprobanteNoFiscalVinculado(String linea);

  int cierraComprobanteNoFiscalVinculado();

  int lecturaX();

  int reduccionZ({String fecha, String hora});

  ({int codigo, String valor}) numeroSerie({int bufferSize});

  ({int codigo, String valor}) numeroCupon({int bufferSize});

  ({int codigo, String valor}) datosUltimaReduccion({int bufferSize});
}
