using System.Reflection;
using System.Reflection.Emit;

namespace osuring.Hook.Utils.IL;

public static class OpCodeMatcher
{
    public static MethodInfo? FindMethodBySignature(Type? searchType, IReadOnlyList<OpCode> signature, bool entireMethod = false)
    {
        if (signature.Count <= 0) return null;

        var assembly = AppDomain.CurrentDomain.GetAssemblies().SingleOrDefault(assembly => assembly.GetName().Name == "osu!");
        if (assembly == null) return null;

        var searchTypes = searchType == null ? assembly.GetTypes() : [searchType];
        
        foreach (var type in searchTypes)
            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                var instructions = method.GetMethodBody()?.GetILAsByteArray();
                if (instructions == null)
                    continue;

                if (InstructionsMatchesSignature(instructions, signature, entireMethod))
                    return method;
            }

        Console.WriteLine("[ ! ] method search by signature failed");
        return null;
    }

    private static bool InstructionsMatchesSignature(IReadOnlyList<byte> ilInstructions, IReadOnlyList<OpCode> signature, bool entireMethod)
    {
        var sequentialMatching = 0;
        foreach (var instruction in new OpCodeReader(ilInstructions).GetOpCodes())
        {
            if (instruction == signature[sequentialMatching])
                sequentialMatching++;
            else if (!entireMethod)
                sequentialMatching = 0;
            else return false;

            if (sequentialMatching == signature.Count)
                return true;
        }

        return false;
    }
}
