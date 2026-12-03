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
