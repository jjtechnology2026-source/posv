class ZReport {
  ZReport({
    required this.codigoRetorno,
    required this.raw,
    required this.fields,
  });

  final int codigoRetorno;
  final String raw;
  final Map<String, String> fields;

  String? value(String key) => fields[key];
}

class ZReportParser {
  ZReport parse({required int codigoRetorno, required String raw}) {
    final fields = <String, String>{};

    final normalized = raw
        .replaceAll('\u0000', '')
        .replaceAll('\r', '\n')
        .replaceAll('\n\n', '\n')
        .trim();

    for (final line in normalized.split('\n')) {
      final trimmed = line.trim();
      if (trimmed.isEmpty) {
        continue;
      }

      final kv = _extractKeyValue(trimmed);
      if (kv != null) {
        fields[kv.$1] = kv.$2;
      }
    }

    return ZReport(
        codigoRetorno: codigoRetorno, raw: normalized, fields: fields);
  }

  (String, String)? _extractKeyValue(String line) {
    final idxColon = line.indexOf(':');
    if (idxColon > 0 && idxColon < line.length - 1) {
      final k = _normalizeKey(line.substring(0, idxColon));
      final v = line.substring(idxColon + 1).trim();
      if (k.isNotEmpty && v.isNotEmpty) {
        return (k, v);
      }
    }

    final idxEq = line.indexOf('=');
    if (idxEq > 0 && idxEq < line.length - 1) {
      final k = _normalizeKey(line.substring(0, idxEq));
      final v = line.substring(idxEq + 1).trim();
      if (k.isNotEmpty && v.isNotEmpty) {
        return (k, v);
      }
    }

    final match = RegExp(r'^(.+?)\s{2,}(.+)$').firstMatch(line);
    if (match != null) {
      final k = _normalizeKey(match.group(1)!);
      final v = match.group(2)!.trim();
      if (k.isNotEmpty && v.isNotEmpty) {
        return (k, v);
      }
    }

    return null;
  }

  String _normalizeKey(String key) {
    final lower = key.toLowerCase().trim();
    final cleaned = lower
        .replaceAll(RegExp(r'[^a-z0-9]+'), '_')
        .replaceAll(RegExp(r'_+'), '_')
        .replaceAll(RegExp(r'^_|_$'), '');
    return cleaned;
  }
}
