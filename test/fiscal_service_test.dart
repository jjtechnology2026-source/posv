import 'package:posv/bemafi_client.dart';
import 'package:posv/bemafi_ini.dart';
import 'package:posv/fiscal_service.dart';
import 'package:test/test.dart';

class FakeBemaFiClient implements BemaFiClient {
  @override
  int abreComprobanteNoFiscalVinculado({
    required String formaPago,
    required String valor,
    required String numeroCuponVinculado,
  }) =>
      1;

  @override
  int abreNotaDeCredito({
    required String nombre,
    required String rif,
    required String direccion,
    required String serialImpresoraOriginal,
    required String nroFacturaOriginal,
    required String fechaOriginal,
    required String horaOriginal,
    required String textoAdicional,
  }) =>
      1;

  @override
  int cierraComprobanteNoFiscalVinculado() => 1;

  @override
  int imprimeComprobanteNoFiscalVinculado(String linea) => 1;
  int openResult = 1;
  int verifyResult = 1;
  int ventaResult = 1;
  int zResult = 1;
  int datosResult = 1;
  String datosRaw = 'COO Inicial: 100\nGran Total: 250,00';

  int closeCalls = 0;

  @override
  int abrePuertaSerial() => openResult;

  @override
  int anulaCupon() => 1;

  @override
  int cierraPuertaSerial() {
    closeCalls++;
    return 1;
  }

  @override
  ({int codigo, String valor}) datosUltimaReduccion({int bufferSize = 631}) {
    return (codigo: datosResult, valor: datosRaw);
  }

  @override
  int efectuaFormaPago(
          {required String formaPago, required String valorFormaPago}) =>
      ventaResult;

  @override
  int finalizarCierreCupon(String mensaje) => ventaResult;

  @override
  int iniciaCierreCupon({
    required String incrementoDescuento,
    required String tipoIncrementoDescuento,
    required String valorIncrementoDescuento,
  }) =>
      ventaResult;

  @override
  int iniciaCierreCuponIGTF(String valorIgtf) => ventaResult;

  @override
  int lecturaX() => 1;

  @override
  ({int codigo, String valor}) numeroCupon({int bufferSize = 32}) =>
      (codigo: 1, valor: '000001');

  @override
  ({int codigo, String valor}) numeroSerie({int bufferSize = 64}) =>
      (codigo: 1, valor: 'ABC123');

  @override
  int reduccionZ({String fecha = '', String hora = ''}) => zResult;

  @override
  int verificaImpresoraPrendida() => verifyResult;

  @override
  int abreComprobanteDeVentaEx({
    required String rif,
    required String nombre,
    required String direccion,
  }) =>
      ventaResult;

  @override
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
  }) =>
      ventaResult;
}

class FakeIni extends BemaFiIni {
  FakeIni() : super('fake');

  String _port = 'COM4';

  @override
  String? getPuerto() => _port;

  @override
  void setPuerto(String puerto) {
    _port = puerto;
  }
}

void main() {
  test('cambiarPuerto actualiza INI', () {
    final client = FakeBemaFiClient();
    final ini = FakeIni();
    final service = FiscalService(client: client, ini: ini);

    service.cambiarPuerto('COM8');

    expect(service.puertoActual(), 'COM8');
  });

  test('ejecutarReporteZEstructurado devuelve campos parseados', () {
    final client = FakeBemaFiClient();
    final ini = FakeIni();
    final service = FiscalService(client: client, ini: ini);

    final report = service.ejecutarReporteZEstructurado();

    expect(report.codigoRetorno, 1);
    expect(report.fields['coo_inicial'], '100');
    expect(report.fields['gran_total'], '250,00');
    expect(client.closeCalls, 1);
  });

  test('validarConexion retorna error de apertura sin cerrar puerto', () {
    final client = FakeBemaFiClient()..openResult = -5;
    final ini = FakeIni();
    final service = FiscalService(client: client, ini: ini);

    final ret = service.validarConexion();

    expect(ret, -5);
    expect(client.closeCalls, 0);
  });
}
