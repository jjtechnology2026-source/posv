import 'package:posv/bemafi_ini.dart';
import 'package:posv/bemafi64.dart';
import 'package:posv/fiscal_service.dart';

void main(List<String> args) {
  final defaultPort = args.isNotEmpty ? args.first.toUpperCase() : 'COM4';
  final mode = args.length > 1 ? args[1].toLowerCase() : 'sale';
  final ini = BemaFiIni('../BemaFI32.ini');
  ini.ensureInstalled(defaultPuerto: defaultPort);

  final fi = BemaFi64(dllPath: '../BemaFI64.dll');
  final service = FiscalService(client: fi, ini: ini);

  if (args.isNotEmpty) {
    final nuevoPuerto = defaultPort;
    service.cambiarPuerto(nuevoPuerto);
    print('Puerto actualizado en INI: $nuevoPuerto');
  }

  print('Puerto actual INI: ${service.puertoActual()}');

  final conexion = service.validarConexion();
  print('ValidarConexion: $conexion');
  if (conexion != 1) {
    print('No se pudo validar conexion con la impresora fiscal.');
    print('Revisa COM en BemaFI32.ini (ej: Puerta=COM4) y acceso al puerto.');
    return;
  }

  final serie = fi.numeroSerie();
  print('NumeroSerie => codigo=${serie.codigo}, valor=${serie.valor}');

  final cupon = fi.numeroCupon();
  print('NumeroCupon => codigo=${cupon.codigo}, valor=${cupon.valor}');

  if (mode == 'nonfiscal') {
    final result = service.imprimirDocumentoNoFiscalDePrueba(
      formaPago: '01',
      valor: '000000001000',
      numeroCuponVinculado: '00000123',
      lineas: const <String>[
        'DOCUMENTO NO FISCAL DE PRUEBA',
        'SEGUNDA LINEA DE PRUEBA',
      ],
    );
    print('DocumentoNoFiscal codigo: ${result.codigoRetorno}');
    print('DocumentoNoFiscal lineas: ${result.lineasProcesadas}');
    return;
  }

  final retVenta = service.ventaSimple(
    rif: 'V-12345678',
    nombre: 'CLIENTE DE PRUEBA',
    direccion: 'CARACAS',
    codigo: '001',
    descripcion: 'PRODUCTO DEMO',
    alicuota: '01',
    tipoCantidad: 'I',
    cantidad: '1',
    casasDecimales: 2,
    valorUnitario: '10000',
    formaPago: 'EFECTIVO',
    valorPago: '10000',
  );
  print('VentaSimple: $retVenta');

  final z = service.ejecutarReporteZEstructurado();
  print('Reporte Z codigo: ${z.codigoRetorno}');
  print('Reporte Z raw: ${z.raw}');
  print('Reporte Z campos:');
  z.fields.forEach((k, v) => print('  $k = $v'));
}
