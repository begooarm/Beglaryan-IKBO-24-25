using Practic3.Models;

namespace Practic3;

public class Program
{
    public static int Main(string[] args)
    {
        try
        {
            if ((args.Length == 3 || args.Length == 4) && args[0] == "assemble")
            {
                bool test = args.Length == 4;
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

                return 0;
            }

            if (args.Length == 5 && args[0] == "run")
            {
                if (!int.TryParse(args[3], out int first) || !int.TryParse(args[4], out int last))
                    throw new ArgumentException("Границы диапазона должны быть целыми числами.");

                VirtualMachine machine = new();
                machine.Run(File.ReadAllBytes(args[1]));
                machine.WriteDump(args[2], first, last);
                return 0;
            }

            Console.Error.WriteLine("assemble <source.csv> <program.bin> [--test]");
            Console.Error.WriteLine("run <program.bin> <dump.csv> <first> <last>");
            return 1;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or ArgumentException)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }
}
