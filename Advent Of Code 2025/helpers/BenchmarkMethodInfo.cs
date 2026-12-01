using BenchmarkDotNet.Attributes;
using System.Reflection;

public delegate T SpanFunc<T>(ReadOnlySpan<char> arg);
public delegate void SpanAction(ReadOnlySpan<char> arg);

public class MethodInfoBenchmark
{
    public static MethodInfo? Method;
    public static object? Instance;
    public static string? Arg;

    private static Func<string?, object?>? _invoker;

    public static void Prepare()
    {
        var method = Method ?? throw new ArgumentNullException(nameof(Method));
        var inst = Instance;
        bool isSpan = method.GetParameters()[0].ParameterType == typeof(ReadOnlySpan<char>);
        Type ret = method.ReturnType;

        if (ret == typeof(void))
        {
            _invoker = isSpan ? BindSpanVoid(method, inst) : BindStringVoid(method, inst);
        }
        else
        {
            string helper = isSpan ? nameof(BindSpan) : nameof(BindString);
            _invoker = (Func<string?, object?>)typeof(MethodInfoBenchmark)
                .GetMethod(helper, BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(ret)
                .Invoke(null, new object?[] { method, inst })!;
        }
    }

    [Benchmark]
    public object? Run()
    {
        ArgumentNullException.ThrowIfNull(_invoker);
        return _invoker(Arg);
    }

    private static Func<string?, object?> BindString<T>(MethodInfo m, object? inst)
    {
        var f = (Func<string?, T>)Create(typeof(Func<string?, T>), m, inst);
        return s => f(s);
    }

    private static Func<string?, object?> BindSpan<T>(MethodInfo m, object? inst)
    {
        var f = (SpanFunc<T>)Create(typeof(SpanFunc<T>), m, inst);
        return s => f(s.AsSpan());
    }

    private static Func<string?, object?> BindStringVoid(MethodInfo m, object? inst)
    {
        var f = (Action<string?>)Create(typeof(Action<string?>), m, inst);
        return s => { f(s); return null; };
    }

    private static Func<string?, object?> BindSpanVoid(MethodInfo m, object? inst)
    {
        var f = (SpanAction)Create(typeof(SpanAction), m, inst);
        return s => { f(s.AsSpan()); return null; };
    }

    private static Delegate Create(Type delegateType, MethodInfo m, object? inst) =>
        m.IsStatic
            ? Delegate.CreateDelegate(delegateType, m)
            : Delegate.CreateDelegate(delegateType, inst!, m);
}