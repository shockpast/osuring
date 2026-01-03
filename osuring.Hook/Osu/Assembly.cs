using System.Reflection;

namespace osuring.Hook.Osu;

public static class Assembly
{
    private static readonly System.Reflection.Assembly _assembly;
    private static readonly System.Reflection.Module _module;

    static Assembly()
    {
        _assembly = AppDomain.CurrentDomain.GetAssemblies()
            .SingleOrDefault(assembly => assembly.GetName().Name == "osu!");
        _module = _assembly.GetModules().SingleOrDefault();

        if (_assembly == null || _module == null)
            throw new Exception("unable to find osu! executable");
    }

    public static System.Reflection.Assembly assembly { get; private set; }

    public static Type GetType(string className) => _module.GetType(className, ignoreCase: false, throwOnError: true);
}