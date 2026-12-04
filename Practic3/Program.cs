using Practic3.Models;

namespace Practic3;

public class Program
{
    private const int AssembleArgumentCount = 3;
    private const int TestArgumentCount = AssembleArgumentCount + 1;
    private const int RunArgumentCount = 5;

    public static int Main(string[] args)
    {
        try
        {
            if ((args.Length == AssembleArgumentCount || args.Length == TestArgumentCount) &&
                args[0] == "assemble")
            {
                Assemble(args);
                return 0;
            }

            if (args.Length == RunArgumentCount && args[0] == "run")
            {
                Run(args);
                return 0;
            }

            Console.Error.WriteLine("assemble <source.csv> <program.bin> [--test]");
            Console.Error.WriteLine("run <program.bin> <dump.csv> <first> <last>");
            return 1;
        }
        catch (Exception error) when (IsCommandError(error))
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }

    private static bool IsCommandError(Exception error)
    {
        return error is IOException or UnauthorizedAccessException or FormatException or ArgumentException;
    }

    private static void Assemble(string[] args)
    {
        bool test = args.Length == TestArgumentCount;
        if (test && args[3] != "--test")
            throw new ArgumentException("Ожидался параметр --test.");

        Assembler assembler = new();
        List<Instruction> program = assembler.Parse(args[1]);
        using MemoryStream output = new();
        foreach (Instruction instruction in program)
        {
            byte[] bytes = InstructionCodec.Encode(instruction);
            output.Write(bytes);
            if (test)
                Console.WriteLine(string.Join(", ", bytes.Select(value => $"0x{value:X2}")));
        }

        File.WriteAllBytes(args[2], output.ToArray());
        Console.WriteLine($"Размер программы в байтах: {output.Length}");
    }

    private static void Run(string[] args)
    {
        if (!int.TryParse(args[3], out int first) || !int.TryParse(args[4], out int last))
            throw new ArgumentException("Границы диапазона должны быть целыми числами.");

        VirtualMachine machine = new();
        machine.Run(File.ReadAllBytes(args[1]));
        machine.WriteDump(args[2], first, last);
    }
}
