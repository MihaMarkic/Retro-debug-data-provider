namespace Righthand.RetroDbgDataProvider;

public enum CpuAddressingMode
{
	Immediate,
	Implied,
	Relative,
	Absolute,
	AbsoluteX,
	AbsoluteY,
	ZeroPage,
	ZeroPageX,
	ZeroPageY,
	IndirectX,
	IndirectY,
	Accumulator,
}