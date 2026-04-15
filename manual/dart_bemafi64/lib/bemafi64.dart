import 'dart:convert';
import 'dart:ffi';

import 'package:ffi/ffi.dart';

import 'bemafi_client.dart';

typedef _FnVoidNative = Int32 Function();
typedef _FnVoidDart = int Function();

typedef _Fn1StrNative = Int32 Function(Pointer<Uint8>);
typedef _Fn1StrDart = int Function(Pointer<Uint8>);

typedef _Fn2StrNative = Int32 Function(Pointer<Uint8>, Pointer<Uint8>);
typedef _Fn2StrDart = int Function(Pointer<Uint8>, Pointer<Uint8>);

typedef _Fn3StrNative = Int32 Function(
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
);
typedef _Fn3StrDart = int Function(
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
);

typedef _FnVendeArticuloNative = Int32 Function(
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
  Int32,
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
);
typedef _FnVendeArticuloDart = int Function(
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
  int,
  Pointer<Uint8>,
  Pointer<Uint8>,
  Pointer<Uint8>,
);

class BemaFi64 implements BemaFiClient {
  BemaFi64({String dllPath = 'BemaFI64.dll'})
      : _dll = DynamicLibrary.open(dllPath) {
    _abrePuertaSerial = _dll.lookupFunction<_FnVoidNative, _FnVoidDart>(
      'Bematech_FI_AbrePuertaSerial',
    );
    _cierraPuertaSerial = _dll.lookupFunction<_FnVoidNative, _FnVoidDart>(
      'Bematech_FI_CierraPuertaSerial',
    );
    _verificaImpresoraPrendida =
        _dll.lookupFunction<_FnVoidNative, _FnVoidDart>(
      'Bematech_FI_VerificaImpresoraPrendida',
    );

    _abreComprobanteDeVentaEx = _dll.lookupFunction<_Fn3StrNative, _Fn3StrDart>(
      'Bematech_FI_AbreComprobanteDeVentaEx',
    );
    _vendeArticulo =
        _dll.lookupFunction<_FnVendeArticuloNative, _FnVendeArticuloDart>(
      'Bematech_FI_VendeArticulo',
    );
    _iniciaCierreCupon = _dll.lookupFunction<_Fn3StrNative, _Fn3StrDart>(
      'Bematech_FI_IniciaCierreCupon',
    );
    _iniciaCierreCuponIGTF = _dll.lookupFunction<_Fn1StrNative, _Fn1StrDart>(
      'Bematech_FI_IniciaCierreCuponIGTF',
    );
    _efectuaFormaPago = _dll.lookupFunction<_Fn2StrNative, _Fn2StrDart>(
      'Bematech_FI_EfectuaFormaPago',
    );
    _finalizarCierreCupon = _dll.lookupFunction<_Fn1StrNative, _Fn1StrDart>(
      'Bematech_FI_FinalizarCierreCupon',
    );
    _anulaCupon = _dll.lookupFunction<_FnVoidNative, _FnVoidDart>(
      'Bematech_FI_AnulaCupon',
    );

    _lecturaX = _dll.lookupFunction<_FnVoidNative, _FnVoidDart>(
      'Bematech_FI_LecturaX',
    );
    _reduccionZ = _dll.lookupFunction<_Fn2StrNative, _Fn2StrDart>(
      'Bematech_FI_ReduccionZ',
    );

    _numeroSerie = _dll.lookupFunction<_Fn1StrNative, _Fn1StrDart>(
      'Bematech_FI_NumeroSerie',
    );
    _numeroCupon = _dll.lookupFunction<_Fn1StrNative, _Fn1StrDart>(
      'Bematech_FI_NumeroCupon',
    );
    _datosUltimaReduccion = _dll.lookupFunction<_Fn1StrNative, _Fn1StrDart>(
      'Bematech_FI_DatosUltimaReduccion',
    );
  }

  final DynamicLibrary _dll;

  late final _FnVoidDart _abrePuertaSerial;
  late final _FnVoidDart _cierraPuertaSerial;
  late final _FnVoidDart _verificaImpresoraPrendida;
  late final _Fn3StrDart _abreComprobanteDeVentaEx;
  late final _FnVendeArticuloDart _vendeArticulo;
  late final _Fn3StrDart _iniciaCierreCupon;
  late final _Fn1StrDart _iniciaCierreCuponIGTF;
  late final _Fn2StrDart _efectuaFormaPago;
  late final _Fn1StrDart _finalizarCierreCupon;
  late final _FnVoidDart _anulaCupon;
  late final _FnVoidDart _lecturaX;
  late final _Fn2StrDart _reduccionZ;
  late final _Fn1StrDart _numeroSerie;
  late final _Fn1StrDart _numeroCupon;
  late final _Fn1StrDart _datosUltimaReduccion;

  @override
  int abrePuertaSerial() => _abrePuertaSerial();

  @override
  int cierraPuertaSerial() => _cierraPuertaSerial();

  @override
  int verificaImpresoraPrendida() => _verificaImpresoraPrendida();

  @override
  int abreComprobanteDeVentaEx({
    required String rif,
    required String nombre,
    required String direccion,
  }) {
    final pRif = _toLatin1(rif);
    final pNombre = _toLatin1(nombre);
    final pDireccion = _toLatin1(direccion);
    try {
      return _abreComprobanteDeVentaEx(pRif, pNombre, pDireccion);
    } finally {
      calloc.free(pRif);
      calloc.free(pNombre);
      calloc.free(pDireccion);
    }
  }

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
  }) {
    final pCodigo = _toLatin1(codigo);
    final pDescripcion = _toLatin1(descripcion);
    final pAlicuota = _toLatin1(alicuota);
    final pTipoCantidad = _toLatin1(tipoCantidad);
    final pCantidad = _toLatin1(cantidad);
    final pValorUnitario = _toLatin1(valorUnitario);
    final pTipoDescuento = _toLatin1(tipoDescuento);
    final pDescuento = _toLatin1(descuento);

    try {
      return _vendeArticulo(
        pCodigo,
        pDescripcion,
        pAlicuota,
        pTipoCantidad,
        pCantidad,
        casasDecimales,
        pValorUnitario,
        pTipoDescuento,
        pDescuento,
      );
    } finally {
      calloc.free(pCodigo);
      calloc.free(pDescripcion);
      calloc.free(pAlicuota);
      calloc.free(pTipoCantidad);
      calloc.free(pCantidad);
      calloc.free(pValorUnitario);
      calloc.free(pTipoDescuento);
      calloc.free(pDescuento);
    }
  }

  @override
  int iniciaCierreCupon({
    required String incrementoDescuento,
    required String tipoIncrementoDescuento,
    required String valorIncrementoDescuento,
  }) {
    final pInc = _toLatin1(incrementoDescuento);
    final pTipo = _toLatin1(tipoIncrementoDescuento);
    final pValor = _toLatin1(valorIncrementoDescuento);
    try {
      return _iniciaCierreCupon(pInc, pTipo, pValor);
    } finally {
      calloc.free(pInc);
      calloc.free(pTipo);
      calloc.free(pValor);
    }
  }

  @override
  int iniciaCierreCuponIGTF(String valorIgtf) {
    final pValor = _toLatin1(valorIgtf);
    try {
      return _iniciaCierreCuponIGTF(pValor);
    } finally {
      calloc.free(pValor);
    }
  }

  @override
  int efectuaFormaPago({
    required String formaPago,
    required String valorFormaPago,
  }) {
    final pForma = _toLatin1(formaPago);
    final pValor = _toLatin1(valorFormaPago);
    try {
      return _efectuaFormaPago(pForma, pValor);
    } finally {
      calloc.free(pForma);
      calloc.free(pValor);
    }
  }

  @override
  int finalizarCierreCupon(String mensaje) {
    final pMensaje = _toLatin1(mensaje);
    try {
      return _finalizarCierreCupon(pMensaje);
    } finally {
      calloc.free(pMensaje);
    }
  }

  @override
  int anulaCupon() => _anulaCupon();

  @override
  int lecturaX() => _lecturaX();

  @override
  int reduccionZ({String fecha = '', String hora = ''}) {
    final pFecha = _toLatin1(fecha);
    final pHora = _toLatin1(hora);
    try {
      return _reduccionZ(pFecha, pHora);
    } finally {
      calloc.free(pFecha);
      calloc.free(pHora);
    }
  }

  @override
  ({int codigo, String valor}) numeroSerie({int bufferSize = 64}) {
    final buffer = calloc<Uint8>(bufferSize);
    try {
      final codigo = _numeroSerie(buffer);
      final valor = _fromLatin1(buffer, bufferSize);
      return (codigo: codigo, valor: valor);
    } finally {
      calloc.free(buffer);
    }
  }

  @override
  ({int codigo, String valor}) numeroCupon({int bufferSize = 32}) {
    final buffer = calloc<Uint8>(bufferSize);
    try {
      final codigo = _numeroCupon(buffer);
      final valor = _fromLatin1(buffer, bufferSize);
      return (codigo: codigo, valor: valor);
    } finally {
      calloc.free(buffer);
    }
  }

  @override
  ({int codigo, String valor}) datosUltimaReduccion({int bufferSize = 631}) {
    final buffer = calloc<Uint8>(bufferSize);
    try {
      final codigo = _datosUltimaReduccion(buffer);
      final valor = _fromLatin1(buffer, bufferSize).trimRight();
      return (codigo: codigo, valor: valor);
    } finally {
      calloc.free(buffer);
    }
  }

  Pointer<Uint8> _toLatin1(String value) {
    final bytes = latin1.encode(value);
    final pointer = calloc<Uint8>(bytes.length + 1);
    final view = pointer.asTypedList(bytes.length + 1);
    view.setRange(0, bytes.length, bytes);
    view[bytes.length] = 0;
    return pointer;
  }

  String _fromLatin1(Pointer<Uint8> pointer, int maxLen) {
    final data = pointer.asTypedList(maxLen);
    var end = data.indexOf(0);
    if (end == -1) {
      end = maxLen;
    }
    return latin1.decode(data.sublist(0, end), allowInvalid: true);
  }
}
