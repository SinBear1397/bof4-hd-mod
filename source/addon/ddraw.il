.assembly extern mscorlib { .publickeytoken = (B7 7A 5C 56 19 34 E0 89) .ver 4:0:0:0 }
.assembly extern bof4hd { }
.assembly ddraw { .ver 1:0:0:0 }
.module ddraw.dll
.imagebase 0x10000000
.subsystem 2
.corflags 2
.vtfixup [14] int32 fromunmanaged at VT
.data VT = int32[14]
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DirectDrawCreateEx(native int g, native int o, native int iid, native int u) cil managed
{ .vtentry 1 : 1
  .export [10] as DirectDrawCreateEx
  .maxstack 4
  ldarg.0
  ldarg.1
  ldarg.2
  ldarg.3
  call int32 [bof4hd]Hd::CreateEx(native int, native int, native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DirectDrawEnumerateA(native int cb, native int ctx) cil managed
{ .vtentry 1 : 2
  .export [11] as DirectDrawEnumerateA
  .maxstack 2
  ldarg.0
  ldarg.1
  call int32 [bof4hd]Hd::EnumA(native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) AcquireDDThreadLock() cil managed
{ .vtentry 1 : 3
  .export [1] as AcquireDDThreadLock
  .maxstack 4
  call int32 [bof4hd]Hd::AcquireDDThreadLock()
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) CompleteCreateSysmemSurface(native int a) cil managed
{ .vtentry 1 : 4
  .export [2] as CompleteCreateSysmemSurface
  .maxstack 4
  ldarg.0
  call int32 [bof4hd]Hd::CompleteCreateSysmemSurface(native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) D3DParseUnknownCommand(native int a, native int b) cil managed
{ .vtentry 1 : 5
  .export [3] as D3DParseUnknownCommand
  .maxstack 4
  ldarg.0
  ldarg.1
  call int32 [bof4hd]Hd::D3DParseUnknownCommand(native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DDInternalLock(native int a, native int b) cil managed
{ .vtentry 1 : 6
  .export [5] as DDInternalLock
  .maxstack 4
  ldarg.0
  ldarg.1
  call int32 [bof4hd]Hd::DDInternalLock(native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DDInternalUnlock(native int a) cil managed
{ .vtentry 1 : 7
  .export [6] as DDInternalUnlock
  .maxstack 4
  ldarg.0
  call int32 [bof4hd]Hd::DDInternalUnlock(native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DirectDrawCreate(native int a, native int b, native int c) cil managed
{ .vtentry 1 : 8
  .export [8] as DirectDrawCreate
  .maxstack 4
  ldarg.0
  ldarg.1
  ldarg.2
  call int32 [bof4hd]Hd::DirectDrawCreate(native int, native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DirectDrawCreateClipper(native int a, native int b, native int c) cil managed
{ .vtentry 1 : 9
  .export [9] as DirectDrawCreateClipper
  .maxstack 4
  ldarg.0
  ldarg.1
  ldarg.2
  call int32 [bof4hd]Hd::DirectDrawCreateClipper(native int, native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DirectDrawEnumerateExA(native int a, native int b, native int c) cil managed
{ .vtentry 1 : 10
  .export [12] as DirectDrawEnumerateExA
  .maxstack 4
  ldarg.0
  ldarg.1
  ldarg.2
  call int32 [bof4hd]Hd::DirectDrawEnumerateExA(native int, native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DirectDrawEnumerateExW(native int a, native int b, native int c) cil managed
{ .vtentry 1 : 11
  .export [13] as DirectDrawEnumerateExW
  .maxstack 4
  ldarg.0
  ldarg.1
  ldarg.2
  call int32 [bof4hd]Hd::DirectDrawEnumerateExW(native int, native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DirectDrawEnumerateW(native int a, native int b) cil managed
{ .vtentry 1 : 12
  .export [14] as DirectDrawEnumerateW
  .maxstack 4
  ldarg.0
  ldarg.1
  call int32 [bof4hd]Hd::DirectDrawEnumerateW(native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) DllGetClassObject(native int a, native int b, native int c) cil managed
{ .vtentry 1 : 13
  .export [16] as DllGetClassObject
  .maxstack 4
  ldarg.0
  ldarg.1
  ldarg.2
  call int32 [bof4hd]Hd::DllGetClassObject(native int, native int, native int)
  ret }
.method public static int32 modopt([mscorlib]System.Runtime.CompilerServices.CallConvStdcall) ReleaseDDThreadLock() cil managed
{ .vtentry 1 : 14
  .export [21] as ReleaseDDThreadLock
  .maxstack 4
  call int32 [bof4hd]Hd::ReleaseDDThreadLock()
  ret }
