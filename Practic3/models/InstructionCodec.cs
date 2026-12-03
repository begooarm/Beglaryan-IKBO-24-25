namespace Practic3.Models;

public static class InstructionCodec
{
    public static int GetSize(Operation operation)
    {
        switch (operation)
        {
            case Operation.Load:
                return 4;
            case Operation.Read:
                return 2;
            case Operation.Store:
            case Operation.Bswap:
                return 3;
            default:
                throw new FormatException($"Неизвестный код операции {(int)operation}.");
        }
    }

    public static Instruction Decode(byte[] program, ref int position)
    {
        Operation operation = (Operation)(program[position] & 63);
        int size = GetSize(operation);
        if (program.Length - position < size)
            throw new FormatException($"Неполная команда на позиции {position}.");

        uint bits = 0;
        for (int i = 0; i < size; i++)
            bits |= (uint)program[position++] << (8 * i);

        int b = (int)(bits >> 6) & 7;
        int c = (int)(bits >> 9);
        switch (operation)
        {
            case Operation.Load:
                return new Instruction(operation, b, c & 4194303);
            case Operation.Read:
                return new Instruction(operation, b, c & 7);
            case Operation.Store:
                return new Instruction(operation, b, c & 255, (int)(bits >> 17) & 7);
            default:
                return new Instruction(operation, b, c & 4095);
        }
    }

    public static byte[] Encode(Instruction instruction)
    {
        int bits = (int)instruction.A | (instruction.B << 6) | (instruction.C << 9);
        if (instruction.A == Operation.Store)
            bits |= instruction.D << 17;

        byte[] bytes = new byte[GetSize(instruction.A)];
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = (byte)(bits >> (8 * i));

        return bytes;
    }
}
