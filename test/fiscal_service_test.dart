import 'package:posv/bemafi_client.dart';
import 'package:posv/bemafi_ini.dart';
import 'package:posv/fiscal_service.dart';
import 'package:test/test.dart';

class FakeBemaFiClient implements BemaFiClient {
  int nonFiscalOpenResult = 1;
  int nonFiscalPrintResult = 1;
  int nonFiscalCloseResult = 1;
  final List<String> nonFiscalLines = <String>[];

  @override
  int abreComprobanteNoFiscalVinculado({
    required String formaPago,
    required String valor,
    required String numeroCuponVinculado,
  }) =>
      nonFiscalOpenResult;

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
  int cierraComprobanteNoFiscalVinculado() => nonFiscalCloseResult;

  @override
  int imprimeComprobanteNoFiscalVinculado(String linea) {
    nonFiscalLines.add(linea);
    return nonFiscalPrintResult;
  }

  int openResult = 1;
  int verifyResult = 1;
  int ventaResult = 1;
  int zResult = 1;
  int datosResult = 1;
  String datosRaw = 'COO Inicial: 100\nGran Total: 250,00';
  int cuponResult = 1;
  String cuponRaw = '00000123';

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
      (codigo: cuponResult, valor: cuponRaw);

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

  test('facturarSimple devuelve numero de factura', () {
    final client = FakeBemaFiClient()..cuponRaw = '00000987';
    final ini = FakeIni();
    final service = FiscalService(client: client, ini: ini);

    final result = service.facturarSimple(
      rif: 'J123456789',
      nombre: 'Cliente Demo',
      direccion: 'Direccion Demo',
      codigo: 'A1',
      descripcion: 'Producto',
      alicuota: '16,00',
      tipoCantidad: 'I',
      cantidad: '1,000',
      casasDecimales: 3,
      valorUnitario: '100,00',
      formaPago: '01',
      valorPago: '100,00',
    );

    expect(result.codigoRetorno, 1);
    expect(result.numeroDocumento, '987');
    expect(result.codigoConsultaNumero, 1);
    expect(result.rawNumeroDocumento, '00000987');
    expect(client.closeCalls, 1);
  });

  test('emitirNotaDeCredito devuelve numero del documento', () {
    final client = FakeBemaFiClient()..cuponRaw = '00000456';
    final ini = FakeIni();
    final service = FiscalService(client: client, ini: ini);

    final result = service.emitirNotaDeCredito(
      nombre: 'Cliente Demo',
      rif: 'J123456789',
      direccion: 'Direccion Demo',
      serialImpresoraOriginal: 'Z1F1234567',
      nroFacturaOriginal: '00000123',
      fechaOriginal: '140426',
      horaOriginal: '093500',
      textoAdicional: 'REFERENCIA',
      codigo: 'NC1',
      descripcion: 'Devolucion',
      alicuota: '16,00',
      tipoCantidad: 'I',
      cantidad: '1,000',
      casasDecimales: 3,
      valorUnitario: '100,00',
      formaPago: '01',
      valorPago: '100,00',
    );

    expect(result.codigoRetorno, 1);
    expect(result.numeroDocumento, '456');
    expect(result.codigoConsultaNumero, 1);
    expect(client.closeCalls, 1);
  });

  test('imprimirDocumentoNoFiscalDePrueba procesa todas las lineas', () {
    final client = FakeBemaFiClient();
    final ini = FakeIni();
    final service = FiscalService(client: client, ini: ini);

    final result = service.imprimirDocumentoNoFiscalDePrueba(
      formaPago: '01',
      valor: '000000001000',
      numeroCuponVinculado: '00000123',
      lineas: const <String>[
        'DOCUMENTO NO FISCAL DE PRUEBA',
        'SEGUNDA LINEA',
      ],
    );

    expect(result.ok, isTrue);
    expect(result.lineasProcesadas, 2);
    expect(client.nonFiscalLines, hasLength(2));
    expect(client.closeCalls, 1);
  });

  test('emitirDocumentoNoFiscal usa request homologado', () {
    final client = FakeBemaFiClient();
    final ini = FakeIni();
    final service = FiscalService(client: client, ini: ini);

    final result = service.emitirDocumentoNoFiscal(
      const NonFiscalDocumentRequest(
        formaPago: '01',
        valor: '000000001000',
        numeroCuponVinculado: '00000123',
        lines: <NonFiscalLine>[
          NonFiscalLine(description: 'DOCUMENTO NO FISCAL'),
        ],
      ),
    );

    expect(result.ok, isTrue);
    expect(result.processedLines, 1);
    expect(client.nonFiscalLines, <String>['DOCUMENTO NO FISCAL']);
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
