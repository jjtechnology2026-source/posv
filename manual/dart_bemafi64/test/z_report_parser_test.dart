import 'package:dart_bemafi64/z_report.dart';
import 'package:test/test.dart';

void main() {
  test('parsea claves con separador dos puntos', () {
    final parser = ZReportParser();

    const raw = '''
COO Inicial: 12345
Gran Total: 450,70
Caja  003
''';

    final report = parser.parse(codigoRetorno: 1, raw: raw);

    expect(report.codigoRetorno, 1);
    expect(report.fields['coo_inicial'], '12345');
    expect(report.fields['gran_total'], '450,70');
    expect(report.fields['caja'], '003');
  });

  test('ignora lineas vacias y caracteres nulos', () {
    final parser = ZReportParser();
    const raw = '\u0000\u0000\n\nFecha: 15/04/2026\n';

    final report = parser.parse(codigoRetorno: 1, raw: raw);

    expect(report.fields['fecha'], '15/04/2026');
  });
}
