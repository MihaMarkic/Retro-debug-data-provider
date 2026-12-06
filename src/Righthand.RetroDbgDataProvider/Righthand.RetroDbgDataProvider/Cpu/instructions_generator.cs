#!/usr/bin/env dotnet

using System.Xml.Linq;
using System.Text;
using System.Collections.Immutable;

const string sourcePath = "cpu_instructions.xml";

var root = XElement.Load(sourcePath);

var instructions = root.Elements("Instruction");

var sb = new StringBuilder();

sb.AppendLine("namespace Righthand.RetroDbgDataProvider;");
sb.AppendLine();
sb.AppendLine("public static class CpuInstructions");
sb.AppendLine("{");
foreach (var ins in instructions)
{
	var instruction = ToCapitalCase((string)ins.Attribute("Name")!);
	sb.AppendLine($"\tpublic static {instruction} {instruction} {{ get; }} = new {instruction}();");
}
sb.AppendLine("}");


foreach (var ins in instructions)
{
	var instruction = ToCapitalCase((string)ins.Attribute("Name")!);
	sb.AppendLine($"public class {instruction}");
	sb.AppendLine("{");
	var addressModes = ins.Elements("AddressingMode").ToImmutableArray();
	if (addressModes.Length == 1)
	{
		var mode = addressModes[0];
		sb.AppendLine(
			$"\tpublic static implicit operator byte({instruction} instruction) => 0x{(string)mode.Attribute("OpCode")};");
	}
	foreach (var mode in addressModes)
	{
		int maxDeltaCyles = 0;
		var additionalCycles = mode.Elements("AdditionalCycles").ToImmutableArray();
		foreach (var additionalCycle in additionalCycles)
		{
			var value = int.Parse((string)additionalCycle.Attribute("Number"));
			maxDeltaCyles = Math.Max(maxDeltaCyles, value);
		}

		string? maxDeltaCylesText = maxDeltaCyles > 0 ? $", {maxDeltaCyles}" : null; 
		sb.AppendLine($"\tpublic static CpuInstruction {(string)mode.Attribute("Name")} = new CpuInstruction(0x{(string)mode.Attribute("OpCode")}, {(string)mode.Attribute("Bytes")}, {(string)mode.Attribute("Cycles")}{maxDeltaCylesText});");
	}

	sb.AppendLine("}");
}

var code = sb.ToString();
Console.WriteLine(code);
await File.WriteAllTextAsync("./CpuInstructions.cs", code, Encoding.UTF8);

string ToCapitalCase(string instruction) => $"{instruction[0]}{instruction[1..].ToLowerInvariant()}";