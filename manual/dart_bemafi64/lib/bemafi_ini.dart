import 'dart:io';

class BemaFiIni {
  BemaFiIni(this.iniPath);

  final String iniPath;

  void ensureInstalled({String defaultPuerto = 'COM4'}) {
    final file = File(iniPath);
    if (file.existsSync()) {
      return;
    }

    final parent = file.parent;
    if (!parent.existsSync()) {
      parent.createSync(recursive: true);
    }

    final template = _defaultTemplate(defaultPuerto);
    file.writeAsStringSync(template);
  }

  String? getPuerto() {
    final file = File(iniPath);
    if (!file.existsSync()) {
      return null;
    }

    var inSistema = false;
    for (final line in file.readAsLinesSync()) {
      final trimmed = line.trim();
      if (trimmed.startsWith('[') && trimmed.endsWith(']')) {
        inSistema = trimmed.toLowerCase() == '[sistema]';
        continue;
      }
      if (!inSistema || trimmed.startsWith(';')) {
        continue;
      }

      final idx = trimmed.indexOf('=');
      if (idx <= 0) {
        continue;
      }
      final key = trimmed.substring(0, idx).trim().toLowerCase();
      final value = trimmed.substring(idx + 1).trim();
      if (key == 'puerta') {
        return value;
      }
    }
    return null;
  }

  void setPuerto(String puerto) {
    final file = File(iniPath);
    if (!file.existsSync()) {
      ensureInstalled(defaultPuerto: puerto);
    }

    final lines = file.readAsLinesSync();
    var inSistema = false;
    var reemplazado = false;

    for (var i = 0; i < lines.length; i++) {
      final trimmed = lines[i].trim();
      if (trimmed.startsWith('[') && trimmed.endsWith(']')) {
        if (inSistema && !reemplazado) {
          lines.insert(i, 'Puerta=$puerto');
          reemplazado = true;
          break;
        }
        inSistema = trimmed.toLowerCase() == '[sistema]';
        continue;
      }

      if (!inSistema || trimmed.startsWith(';')) {
        continue;
      }

      final idx = trimmed.indexOf('=');
      if (idx <= 0) {
        continue;
      }

      final key = trimmed.substring(0, idx).trim().toLowerCase();
      if (key == 'puerta') {
        final prefix = lines[i].substring(0, lines[i].indexOf('='));
        lines[i] = '$prefix=$puerto';
        reemplazado = true;
        break;
      }
    }

    if (!reemplazado) {
      if (!inSistema) {
        lines.add('[Sistema]');
      }
      lines.add('Puerta=$puerto');
    }

    file.writeAsStringSync(lines.join('\r\n'));
  }

  String _defaultTemplate(String puerto) {
    return [
      '; BemaFI32.ini generado automaticamente por dart_bemafi64',
      '[Sistema]',
      'Puerta=$puerto',
      'Path=C:\\Log',
      'Status=0',
      'Retorno=0',
      'StatusFuncion=0',
      'ControlPuerta=1',
      'ModeloImp=BEMATECH',
      'ConfigRed=0',
      'ModoGaveta=0',
      'Log=1',
      'EmulMFD=1',
      'PAIS=VENEZUELA',
      'BaudRate=9600',
      'Tentativas=200',
      'WakMilisegundos=40',
      'TimeoutSegundos=20',
      'VersaoAtoCotepe=1',
      'CleanValidation=0',
      'ProtocoloUnico=0',
      'CupomAdicional=0',
      'ControlePorta=1',
      '',
      '[MFD]',
      'Impresora=1',
      'StatusError=1',
      'TimeOutZ=3',
    ].join('\r\n');
  }
}
