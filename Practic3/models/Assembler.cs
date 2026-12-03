namespace Practic3.Models;

public class Assembler
{
    public List<Instruction> Parse(string path)
    {
        List<Instruction> program = new();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            try
            {
                program.Add(ParseLine(line));
            }
            catch (FormatException error)
            {
                throw new FormatException($"Строка {lineNumber}. {error.Message}");
            }
        }
        return program;
    }

    private Instruction ParseLine(string line)
    {
        string[] fields = line.Split(',', StringSplitOptions.TrimEntries);
        if (!Enum.TryParse(fields[0], true, out Operation operation) ||
            !operation.ToString().Equals(fields[0], StringComparison.OrdinalIgnoreCase))
            throw new FormatException($"Неизвестная команда {fields[0]}.");
        if (!Enum.IsDefined(operation))
            throw new FormatException($"Неизвестная команда {fields[0]}.");

        int count = 3;
        if (operation == Operation.Store)
            count = 4;
        if (fields.Length != count)
            throw new FormatException($"Для {operation} требуется {count - 1} операнда.");

        int b = ReadRegister(fields[1]);
        switch (operation)
        {
            case Operation.Load:
                return new Instruction(operation, b, ReadNumber(fields[2], 4194303));
            case Operation.Read:
                return new Instruction(operation, b, ReadRegister(fields[2]));
            case Operation.Store:
                return new Instruction(operation, b, ReadNumber(fields[2], 255), ReadRegister(fields[3]));
            default:
                return new Instruction(operation, b, ReadNumber(fields[2], 4095));
        }
    }

    private int ReadRegister(string field)
    {
        if (!field.StartsWith("R", StringComparison.OrdinalIgnoreCase))
            throw new FormatException($"Ожидался регистр R0–R7, получено {field}.");

        return ReadNumber(field.Substring(1), 7);
    }

    private int ReadNumber(string field, int maximum)
    {
        if (!int.TryParse(field, System.Globalization.NumberStyles.None,
            System.Globalization.CultureInfo.InvariantCulture, out int value) || value > maximum)
            throw new FormatException($"Ожидалось число от 0 до {maximum}, получено {field}.");

        return value;
    }
}
