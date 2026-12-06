namespace Righthand.RetroDbgDataProvider;

public record CpuInstruction(byte OpCode, byte Length, byte Cycles, byte MaxCyclesDelta = 0)
{
	public static implicit operator byte(CpuInstruction instruction) => instruction.OpCode;
}