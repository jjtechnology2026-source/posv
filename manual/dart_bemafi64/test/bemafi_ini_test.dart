import 'dart:io';

import 'package:dart_bemafi64/bemafi_ini.dart';
import 'package:test/test.dart';

void main() {
  test('lee y actualiza puerto COM en seccion Sistema', () {
    final dir = Directory.systemTemp.createTempSync('bemafi_ini_test_');
    addTearDown(() => dir.deleteSync(recursive: true));

    final iniFile = File('${dir.path}\\BemaFI32.ini');
    iniFile.writeAsStringSync('''
[Sistema]
Puerta=COM4
BaudRate=9600
''');

    final ini = BemaFiIni(iniFile.path);
    expect(ini.getPuerto(), 'COM4');

    ini.setPuerto('COM7');

    expect(ini.getPuerto(), 'COM7');
    final content = iniFile.readAsStringSync();
    expect(content.contains('Puerta=COM7'), isTrue);
  });

  test('instala BemaFI32.ini automaticamente cuando no existe', () {
    final dir = Directory.systemTemp.createTempSync('bemafi_ini_create_');
    addTearDown(() => dir.deleteSync(recursive: true));

    final iniFile = File('${dir.path}\\BemaFI32.ini');
    final ini = BemaFiIni(iniFile.path);

    ini.ensureInstalled(defaultPuerto: 'COM9');

    expect(iniFile.existsSync(), isTrue);
    expect(ini.getPuerto(), 'COM9');
    final content = iniFile.readAsStringSync();
    expect(content.contains('[Sistema]'), isTrue);
    expect(content.contains('BaudRate=9600'), isTrue);
  });

  test('setPuerto crea INI si no existe', () {
    final dir = Directory.systemTemp.createTempSync('bemafi_ini_set_');
    addTearDown(() => dir.deleteSync(recursive: true));

    final iniFile = File('${dir.path}\\BemaFI32.ini');
    final ini = BemaFiIni(iniFile.path);

    ini.setPuerto('COM3');

    expect(iniFile.existsSync(), isTrue);
    expect(ini.getPuerto(), 'COM3');
  });
}
