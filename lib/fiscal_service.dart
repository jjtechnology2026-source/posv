import 'bemafi_client.dart';
import 'bemafi_ini.dart';
import 'z_report.dart';

class FiscalDocumentResult {
  const FiscalDocumentResult({
    required this.codigoRetorno,
    this.numeroDocumento,
    this.codigoConsultaNumero,
    this.rawNumeroDocumento,
  });

  final int codigoRetorno;
  final String? numeroDocumento;
  final int? codigoConsultaNumero;
  final String? rawNumeroDocumento;

  bool get ok => codigoRetorno == 1;
  bool get tieneNumeroDocumento =>
      numeroDocumento != null && numeroDocumento!.isNotEmpty;
}

class FiscalService {
  FiscalService({
    required BemaFiClient client,
    required BemaFiIni ini,
    ZReportParser? parser,
  })  : _client = client,
        _ini = ini,
        _parser = parser ?? ZReportParser();

  final BemaFiClient _client;
  final BemaFiIni _ini;
  final ZReportParser _parser;

  String? puertoActual() => _ini.getPuerto();

  void cambiarPuerto(String puerto) {
    _ini.setPuerto(puerto);
  }

  int validarConexion() {
    final open = _client.abrePuertaSerial();
    if (open != 1) {
      return open;
    }
    try {
      return _client.verificaImpresoraPrendida();
    } finally {
      _client.cierraPuertaSerial();
    }
  }

  int ventaSimple({
    required String rif,
    required String nombre,
    required String direccion,
    required String codigo,
    required String descripcion,
    required String alicuota,
    required String tipoCantidad,
    required String cantidad,
    required int casasDecimales,
    required String valorUnitario,
    required String formaPago,
    required String valorPago,
    String mensajeFinal = 'Gracias por su compra',
  }) {
    return facturarSimple(
      rif: rif,
      nombre: nombre,
      direccion: direccion,
      codigo: codigo,
      descripcion: descripcion,
      alicuota: alicuota,
      tipoCantidad: tipoCantidad,
      cantidad: cantidad,
      casasDecimales: casasDecimales,
      valorUnitario: valorUnitario,
      formaPago: formaPago,
      valorPago: valorPago,
      mensajeFinal: mensajeFinal,
    ).codigoRetorno;
  }

  FiscalDocumentResult facturarSimple({
    required String rif,
    required String nombre,
    required String direccion,
    required String codigo,
    required String descripcion,
    required String alicuota,
    required String tipoCantidad,
    required String cantidad,
    required int casasDecimales,
    required String valorUnitario,
    required String formaPago,
    required String valorPago,
    String mensajeFinal = 'Gracias por su compra',
  }) {
    final open = _client.abrePuertaSerial();
    if (open != 1) {
      return FiscalDocumentResult(codigoRetorno: open);
    }

    try {
      _client.anulaCupon();

      var ret = _client.abreComprobanteDeVentaEx(
        rif: rif,
        nombre: nombre,
        direccion: direccion,
      );
      if (ret != 1) {
        return FiscalDocumentResult(codigoRetorno: ret);
      }

      ret = _client.vendeArticulo(
        codigo: codigo,
        descripcion: descripcion,
        alicuota: alicuota,
        tipoCantidad: tipoCantidad,
        cantidad: cantidad,
        casasDecimales: casasDecimales,
        valorUnitario: valorUnitario,
        tipoDescuento: '%',
        descuento: '0000',
      );
      if (ret != 1) {
        return FiscalDocumentResult(codigoRetorno: ret);
      }

      ret = _client.iniciaCierreCupon(
        incrementoDescuento: 'A',
        tipoIncrementoDescuento: '%',
        valorIncrementoDescuento: '0',
      );
      if (ret != 1) {
        return FiscalDocumentResult(codigoRetorno: ret);
      }

      ret = _client.efectuaFormaPago(
        formaPago: formaPago,
        valorFormaPago: valorPago,
      );
      if (ret != 1) {
        return FiscalDocumentResult(codigoRetorno: ret);
      }

      ret = _client.finalizarCierreCupon(mensajeFinal);
      return _resultadoConNumero(ret);
    } finally {
      _client.cierraPuertaSerial();
    }
  }

  FiscalDocumentResult emitirNotaDeCredito({
    required String nombre,
    required String rif,
    required String direccion,
    required String serialImpresoraOriginal,
    required String nroFacturaOriginal,
    required String fechaOriginal,
    required String horaOriginal,
    required String textoAdicional,
    required String codigo,
    required String descripcion,
    required String alicuota,
    required String tipoCantidad,
    required String cantidad,
    required int casasDecimales,
    required String valorUnitario,
    required String formaPago,
    required String valorPago,
    String mensajeFinal = 'Gracias por su compra',
  }) {
    final open = _client.abrePuertaSerial();
    if (open != 1) {
      return FiscalDocumentResult(codigoRetorno: open);
    }

    try {
      _client.anulaCupon();

      var ret = _client.abreNotaDeCredito(
        nombre: nombre,
        rif: rif,
        direccion: direccion,
        serialImpresoraOriginal: serialImpresoraOriginal,
        nroFacturaOriginal: nroFacturaOriginal,
        fechaOriginal: fechaOriginal,
        horaOriginal: horaOriginal,
        textoAdicional: textoAdicional,
      );
      if (ret != 1) {
        return FiscalDocumentResult(codigoRetorno: ret);
      }

      ret = _client.vendeArticulo(
        codigo: codigo,
        descripcion: descripcion,
        alicuota: alicuota,
        tipoCantidad: tipoCantidad,
        cantidad: cantidad,
        casasDecimales: casasDecimales,
        valorUnitario: valorUnitario,
        tipoDescuento: '%',
        descuento: '0000',
      );
      if (ret != 1) {
        return FiscalDocumentResult(codigoRetorno: ret);
      }

      ret = _client.iniciaCierreCupon(
        incrementoDescuento: 'A',
        tipoIncrementoDescuento: '%',
        valorIncrementoDescuento: '0',
      );
      if (ret != 1) {
        return FiscalDocumentResult(codigoRetorno: ret);
      }

      ret = _client.efectuaFormaPago(
        formaPago: formaPago,
        valorFormaPago: valorPago,
      );
      if (ret != 1) {
        return FiscalDocumentResult(codigoRetorno: ret);
      }

      ret = _client.finalizarCierreCupon(mensajeFinal);
      return _resultadoConNumero(ret);
    } finally {
      _client.cierraPuertaSerial();
    }
  }

  ZReport ejecutarReporteZEstructurado() {
    final open = _client.abrePuertaSerial();
    if (open != 1) {
      return _parser.parse(codigoRetorno: open, raw: '');
    }

    try {
      final z = _client.reduccionZ();
      if (z != 1) {
        return _parser.parse(codigoRetorno: z, raw: '');
      }

      final data = _client.datosUltimaReduccion();
      return _parser.parse(codigoRetorno: data.codigo, raw: data.valor);
    } finally {
      _client.cierraPuertaSerial();
    }
  }

  FiscalDocumentResult _resultadoConNumero(int codigoRetorno) {
    if (codigoRetorno != 1) {
      return FiscalDocumentResult(codigoRetorno: codigoRetorno);
    }

    final numeroCupon = _client.numeroCupon();
    return FiscalDocumentResult(
      codigoRetorno: codigoRetorno,
      numeroDocumento: _normalizarNumeroDocumento(numeroCupon.valor),
      codigoConsultaNumero: numeroCupon.codigo,
      rawNumeroDocumento: numeroCupon.valor,
    );
  }

  String? _normalizarNumeroDocumento(String raw) {
    final trimmed = raw.trim();
    if (trimmed.isEmpty) {
      return null;
    }

    final match = RegExp(r'\d+').firstMatch(trimmed);
    if (match == null) {
      return trimmed;
    }

    final digits = match.group(0)!;
    return digits.replaceFirst(RegExp(r'^0+(?=\d)'), '');
  }
}
