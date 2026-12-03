namespace Practic3.Models;

public class VirtualMachine
{
    private readonly uint[] registers = new uint[8];
    private readonly uint[] memory = new uint[4096];

    public void Run(byte[] program)
    {
        int position = 0;
        while (position < program.Length)
        {
            Instruction command = InstructionCodec.Decode(program, ref position);
            switch (command.A)
            {
                case Operation.Load:
                    registers[command.B] = (uint)command.C;
                    break;
                case Operation.Read:
                    registers[command.C] = memory[GetAddress(registers[command.B])];
                    break;
                case Operation.Store:
                    ulong address = (ulong)registers[command.B] + (uint)command.C;
                    memory[GetAddress(address)] = registers[command.D];
                    break;
                case Operation.Bswap:
                    registers[command.B] = System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(memory[command.C]);
                    break;
                default:
                    throw new FormatException($"Операция {command.A} не поддерживается.");
            }
        }
    }

    private int GetAddress(ulong address)
    {
        if (address >= (ulong)memory.Length)
            throw new FormatException($"Адрес {address} выходит за границы памяти.");

        return (int)address;
    }

    public void WriteDump(string path, int first, int last)
    {
        if (first < 0 || last >= memory.Length || first > last)
            throw new ArgumentException("Ожидался диапазон адресов от 0 до 4095 включительно.");

        using StreamWriter writer = new(path);
        writer.WriteLine("address,value");
        for (int address = first; address <= last; address++)
            writer.WriteLine($"{address},{memory[address]}");
    }
}
