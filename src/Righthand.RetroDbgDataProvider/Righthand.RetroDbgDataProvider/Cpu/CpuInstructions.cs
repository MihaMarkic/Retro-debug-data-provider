namespace Righthand.RetroDbgDataProvider;

public static class CpuInstructions
{
	public static Adc Adc { get; } = new Adc();
	public static And And { get; } = new And();
	public static Asl Asl { get; } = new Asl();
	public static Bcc Bcc { get; } = new Bcc();
	public static Bcs Bcs { get; } = new Bcs();
	public static Beq Beq { get; } = new Beq();
	public static Bit Bit { get; } = new Bit();
	public static Bmi Bmi { get; } = new Bmi();
	public static Bne Bne { get; } = new Bne();
	public static Bpl Bpl { get; } = new Bpl();
	public static Brk Brk { get; } = new Brk();
	public static Bvc Bvc { get; } = new Bvc();
	public static Bvs Bvs { get; } = new Bvs();
	public static Clc Clc { get; } = new Clc();
	public static Cld Cld { get; } = new Cld();
	public static Cli Cli { get; } = new Cli();
	public static Clv Clv { get; } = new Clv();
	public static Cmp Cmp { get; } = new Cmp();
	public static Cpx Cpx { get; } = new Cpx();
	public static Cpy Cpy { get; } = new Cpy();
	public static Dec Dec { get; } = new Dec();
	public static Dex Dex { get; } = new Dex();
	public static Dey Dey { get; } = new Dey();
	public static Eor Eor { get; } = new Eor();
	public static Inc Inc { get; } = new Inc();
	public static Inx Inx { get; } = new Inx();
	public static Iny Iny { get; } = new Iny();
	public static Jmp Jmp { get; } = new Jmp();
	public static Jsr Jsr { get; } = new Jsr();
	public static Lda Lda { get; } = new Lda();
	public static Ldx Ldx { get; } = new Ldx();
	public static Ldy Ldy { get; } = new Ldy();
	public static Lsr Lsr { get; } = new Lsr();
	public static Nop Nop { get; } = new Nop();
	public static Ora Ora { get; } = new Ora();
	public static Pha Pha { get; } = new Pha();
	public static Php Php { get; } = new Php();
	public static Pla Pla { get; } = new Pla();
	public static Plp Plp { get; } = new Plp();
	public static Rol Rol { get; } = new Rol();
	public static Ror Ror { get; } = new Ror();
	public static Rti Rti { get; } = new Rti();
	public static Rts Rts { get; } = new Rts();
	public static Sbc Sbc { get; } = new Sbc();
	public static Sec Sec { get; } = new Sec();
	public static Sed Sed { get; } = new Sed();
	public static Sei Sei { get; } = new Sei();
	public static Sta Sta { get; } = new Sta();
	public static Stx Stx { get; } = new Stx();
	public static Sty Sty { get; } = new Sty();
	public static Tax Tax { get; } = new Tax();
	public static Tay Tay { get; } = new Tay();
	public static Tsx Tsx { get; } = new Tsx();
	public static Txa Txa { get; } = new Txa();
	public static Txs Txs { get; } = new Txs();
	public static Tya Tya { get; } = new Tya();
}
public class Adc
{
	public static CpuInstruction Immediate = new CpuInstruction(0x69, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0x65, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x75, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0x6d, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x7d, 3, 4, 1);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0x79, 2, 4, 1);
	public static CpuInstruction IndirectX = new CpuInstruction(0x61, 2, 6);
	public static CpuInstruction IndirectY = new CpuInstruction(0x71, 2, 5, 1);
}
public class And
{
	public static CpuInstruction Immediate = new CpuInstruction(0x29, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0x25, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x35, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0x2d, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x3d, 3, 4, 1);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0x39, 3, 4, 1);
	public static CpuInstruction IndirectX = new CpuInstruction(0x21, 2, 6);
	public static CpuInstruction IndirectY = new CpuInstruction(0x31, 2, 5, 1);
}
public class Asl
{
	public static CpuInstruction Accumulator = new CpuInstruction(0x0a, 1, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0x06, 2, 5);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x16, 2, 6);
	public static CpuInstruction Absolute = new CpuInstruction(0x0e, 3, 6);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x1e, 3, 7);
}
public class Bcc
{
	public static implicit operator byte(Bcc instruction) => 0x90;
	public static CpuInstruction Relative = new CpuInstruction(0x90, 2, 2, 2);
}
public class Bcs
{
	public static implicit operator byte(Bcs instruction) => 0xb0;
	public static CpuInstruction Relative = new CpuInstruction(0xb0, 2, 2, 2);
}
public class Beq
{
	public static implicit operator byte(Beq instruction) => 0xf0;
	public static CpuInstruction Relative = new CpuInstruction(0xf0, 2, 2, 2);
}
public class Bit
{
	public static CpuInstruction ZeroPage = new CpuInstruction(0x24, 2, 3);
	public static CpuInstruction Absolute = new CpuInstruction(0x2c, 3, 4);
}
public class Bmi
{
	public static implicit operator byte(Bmi instruction) => 0x30;
	public static CpuInstruction Relative = new CpuInstruction(0x30, 2, 2, 2);
}
public class Bne
{
	public static implicit operator byte(Bne instruction) => 0xd0;
	public static CpuInstruction Relative = new CpuInstruction(0xd0, 2, 2, 2);
}
public class Bpl
{
	public static implicit operator byte(Bpl instruction) => 0x10;
	public static CpuInstruction Relative = new CpuInstruction(0x10, 2, 2, 2);
}
public class Brk
{
	public static implicit operator byte(Brk instruction) => 0x00;
	public static CpuInstruction Implied = new CpuInstruction(0x00, 1, 7);
}
public class Bvc
{
	public static implicit operator byte(Bvc instruction) => 0x50;
	public static CpuInstruction Relative = new CpuInstruction(0x50, 2, 2, 2);
}
public class Bvs
{
	public static implicit operator byte(Bvs instruction) => 0x70;
	public static CpuInstruction Relative = new CpuInstruction(0x70, 2, 2, 2);
}
public class Clc
{
	public static implicit operator byte(Clc instruction) => 0x18;
	public static CpuInstruction Implied = new CpuInstruction(0x18, 1, 2);
}
public class Cld
{
	public static implicit operator byte(Cld instruction) => 0xd8;
	public static CpuInstruction Implied = new CpuInstruction(0xd8, 1, 2);
}
public class Cli
{
	public static implicit operator byte(Cli instruction) => 0x58;
	public static CpuInstruction Implied = new CpuInstruction(0x58, 1, 2);
}
public class Clv
{
	public static implicit operator byte(Clv instruction) => 0xb8;
	public static CpuInstruction Implied = new CpuInstruction(0xb8, 1, 2);
}
public class Cmp
{
	public static CpuInstruction Immediate = new CpuInstruction(0xc9, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0xc5, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0xd5, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0xcd, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0xdd, 3, 4, 1);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0xd9, 3, 4, 1);
	public static CpuInstruction IndirectX = new CpuInstruction(0xc1, 2, 6);
	public static CpuInstruction IndirectY = new CpuInstruction(0xd1, 2, 5, 1);
}
public class Cpx
{
	public static CpuInstruction Immediate = new CpuInstruction(0xe0, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0xe4, 2, 3);
	public static CpuInstruction Absolute = new CpuInstruction(0xec, 3, 4);
}
public class Cpy
{
	public static CpuInstruction Immediate = new CpuInstruction(0xc0, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0xc4, 2, 3);
	public static CpuInstruction Absolute = new CpuInstruction(0xcc, 3, 4);
}
public class Dec
{
	public static CpuInstruction ZeroPage = new CpuInstruction(0xc6, 2, 5);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0xd6, 2, 6);
	public static CpuInstruction Absolute = new CpuInstruction(0xce, 3, 6);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0xde, 3, 7);
}
public class Dex
{
	public static implicit operator byte(Dex instruction) => 0xac;
	public static CpuInstruction Implied = new CpuInstruction(0xac, 1, 2);
}
public class Dey
{
	public static implicit operator byte(Dey instruction) => 0x88;
	public static CpuInstruction Implied = new CpuInstruction(0x88, 1, 2);
}
public class Eor
{
	public static CpuInstruction Immediate = new CpuInstruction(0x49, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0x45, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x55, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0x4d, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x5d, 3, 4, 1);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0x59, 3, 4, 1);
	public static CpuInstruction IndirectX = new CpuInstruction(0x41, 2, 6);
	public static CpuInstruction IndirectY = new CpuInstruction(0x51, 2, 5, 1);
}
public class Inc
{
	public static CpuInstruction ZeroPage = new CpuInstruction(0xe6, 2, 5);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0xf6, 2, 6);
	public static CpuInstruction Absolute = new CpuInstruction(0xee, 3, 6);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0xfe, 3, 7);
}
public class Inx
{
	public static implicit operator byte(Inx instruction) => 0xe8;
	public static CpuInstruction Implied = new CpuInstruction(0xe8, 1, 2);
}
public class Iny
{
	public static implicit operator byte(Iny instruction) => 0xc8;
	public static CpuInstruction Implied = new CpuInstruction(0xc8, 1, 2);
}
public class Jmp
{
	public static CpuInstruction Absolute = new CpuInstruction(0x4c, 3, 3);
	public static CpuInstruction Indirect = new CpuInstruction(0x6c, 3, 5);
}
public class Jsr
{
	public static implicit operator byte(Jsr instruction) => 0x20;
	public static CpuInstruction Absolute = new CpuInstruction(0x20, 3, 6);
}
public class Lda
{
	public static CpuInstruction Immediate = new CpuInstruction(0xa9, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0xa5, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0xb5, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0xad, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0xbd, 3, 4, 1);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0xb9, 3, 4, 1);
	public static CpuInstruction IndirectX = new CpuInstruction(0xa1, 2, 6);
	public static CpuInstruction IndirectY = new CpuInstruction(0xb1, 2, 5, 1);
}
public class Ldx
{
	public static CpuInstruction Immediate = new CpuInstruction(0xa2, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0xa6, 2, 3);
	public static CpuInstruction ZeroPageY = new CpuInstruction(0xb6, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0xae, 3, 4);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0xbe, 3, 4, 1);
}
public class Ldy
{
	public static CpuInstruction Immediate = new CpuInstruction(0xa0, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0xa4, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0xb4, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0xac, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0xbc, 3, 4, 1);
}
public class Lsr
{
	public static CpuInstruction Accumulator = new CpuInstruction(0x4a, 1, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0x46, 2, 5);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x56, 2, 6);
	public static CpuInstruction Absolute = new CpuInstruction(0x4e, 3, 6);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x5e, 3, 7);
}
public class Nop
{
	public static implicit operator byte(Nop instruction) => 0xea;
	public static CpuInstruction Implied = new CpuInstruction(0xea, 1, 2);
}
public class Ora
{
	public static CpuInstruction Immediate = new CpuInstruction(0x09, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0x05, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x15, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0x0d, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x1d, 3, 4, 1);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0x19, 3, 4, 1);
	public static CpuInstruction IndirectX = new CpuInstruction(0x01, 2, 6);
	public static CpuInstruction IndirectY = new CpuInstruction(0x11, 2, 5, 1);
}
public class Pha
{
	public static implicit operator byte(Pha instruction) => 0x48;
	public static CpuInstruction Implied = new CpuInstruction(0x48, 1, 3);
}
public class Php
{
	public static implicit operator byte(Php instruction) => 0x08;
	public static CpuInstruction Implied = new CpuInstruction(0x08, 1, 3);
}
public class Pla
{
	public static implicit operator byte(Pla instruction) => 0x68;
	public static CpuInstruction Implied = new CpuInstruction(0x68, 1, 4);
}
public class Plp
{
	public static implicit operator byte(Plp instruction) => 0x28;
	public static CpuInstruction Implied = new CpuInstruction(0x28, 1, 4);
}
public class Rol
{
	public static CpuInstruction Accumulator = new CpuInstruction(0xaa, 1, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0x26, 2, 5);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x36, 2, 6);
	public static CpuInstruction Absolute = new CpuInstruction(0x2e, 3, 6);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x3e, 3, 7);
}
public class Ror
{
	public static CpuInstruction Accumulator = new CpuInstruction(0x6a, 1, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0x66, 2, 5);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x76, 2, 6);
	public static CpuInstruction Absolute = new CpuInstruction(0x6e, 3, 6);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x7e, 3, 7);
}
public class Rti
{
	public static implicit operator byte(Rti instruction) => 0x40;
	public static CpuInstruction Implied = new CpuInstruction(0x40, 1, 6);
}
public class Rts
{
	public static implicit operator byte(Rts instruction) => 0x60;
	public static CpuInstruction Implied = new CpuInstruction(0x60, 1, 6);
}
public class Sbc
{
	public static CpuInstruction Immediate = new CpuInstruction(0xe9, 2, 2);
	public static CpuInstruction ZeroPage = new CpuInstruction(0xe5, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0xf5, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0xed, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0xfd, 3, 4, 1);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0xf9, 3, 4, 1);
	public static CpuInstruction IndirectX = new CpuInstruction(0xe1, 2, 6);
	public static CpuInstruction IndirectY = new CpuInstruction(0xf1, 2, 5, 1);
}
public class Sec
{
	public static implicit operator byte(Sec instruction) => 0x38;
	public static CpuInstruction Implied = new CpuInstruction(0x38, 1, 2);
}
public class Sed
{
	public static implicit operator byte(Sed instruction) => 0xf8;
	public static CpuInstruction Implied = new CpuInstruction(0xf8, 1, 2);
}
public class Sei
{
	public static implicit operator byte(Sei instruction) => 0x78;
	public static CpuInstruction Implied = new CpuInstruction(0x78, 1, 2);
}
public class Sta
{
	public static CpuInstruction ZeroPage = new CpuInstruction(0x85, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x95, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0x8d, 3, 4);
	public static CpuInstruction AbsoluteX = new CpuInstruction(0x9d, 3, 5);
	public static CpuInstruction AbsoluteY = new CpuInstruction(0x99, 3, 5);
	public static CpuInstruction IndirectX = new CpuInstruction(0x81, 2, 6);
	public static CpuInstruction IndirectY = new CpuInstruction(0x91, 2, 6);
}
public class Stx
{
	public static CpuInstruction ZeroPage = new CpuInstruction(0x86, 2, 3);
	public static CpuInstruction ZeroPageY = new CpuInstruction(0x96, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0x8e, 3, 4);
}
public class Sty
{
	public static CpuInstruction ZeroPage = new CpuInstruction(0x84, 2, 3);
	public static CpuInstruction ZeroPageX = new CpuInstruction(0x94, 2, 4);
	public static CpuInstruction Absolute = new CpuInstruction(0x8c, 3, 4);
}
public class Tax
{
	public static implicit operator byte(Tax instruction) => 0xaa;
	public static CpuInstruction Implied = new CpuInstruction(0xaa, 1, 2);
}
public class Tay
{
	public static implicit operator byte(Tay instruction) => 0xa8;
	public static CpuInstruction Implied = new CpuInstruction(0xa8, 1, 2);
}
public class Tsx
{
	public static implicit operator byte(Tsx instruction) => 0xba;
	public static CpuInstruction Implied = new CpuInstruction(0xba, 1, 2);
}
public class Txa
{
	public static implicit operator byte(Txa instruction) => 0x8a;
	public static CpuInstruction Implied = new CpuInstruction(0x8a, 1, 2);
}
public class Txs
{
	public static implicit operator byte(Txs instruction) => 0x9a;
	public static CpuInstruction Implied = new CpuInstruction(0x9a, 1, 2);
}
public class Tya
{
	public static implicit operator byte(Tya instruction) => 0x98;
	public static CpuInstruction Implied = new CpuInstruction(0x98, 1, 2);
}
