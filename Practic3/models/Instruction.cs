namespace Practic3.Models;

public record Instruction(Operation A, int B, int C, int D = 0)
{
    public override string ToString()
    {
        string fields = $"A={(int)A}, B={B}, C={C}";
        if (A == Operation.Store)
            fields += $", D={D}";

        return fields;
    }
}
