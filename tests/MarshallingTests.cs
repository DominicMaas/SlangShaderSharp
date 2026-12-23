using Shouldly;
using SlangShaderSharp.Tests.Support;
using System.Runtime.InteropServices;

namespace SlangShaderSharp.Tests;

/// <summary>
///     Covers hand-written marshalling, where a mistake shows up as a failing call or a corrupted heap
///     instead of a compile error.
/// </summary>
[Collection("GlobalSession")]
public class MarshallingTests(GlobalSessionFixture fixture)
{
    private const string GenericShader = """
        interface IValue { int get(); }
        struct Two : IValue { int get() { return 2; } }

        RWStructuredBuffer<int> outputBuffer;

        [shader("compute")]
        [numthreads(1, 1, 1)]
        void computeMain<T : IValue>()
        {
            T value;
            outputBuffer[0] = value.get();
        }
        """;

    private ISession CreateSession()
    {
        fixture.GlobalSession.CreateSession(new SessionDesc
        {
            Targets = [new TargetDesc { Format = SlangCompileTarget.Spirv, Profile = fixture.GlobalSession.FindProfile("spirv_1_4") }]
        }, out var session).Succeeded.ShouldBeTrue();

        return session;
    }

    private static IModule LoadModule(ISession session, string source)
    {
        var module = session.LoadModuleFromSource("MyShader", string.Empty, Slang.CreateBlob(source), out var diagnostics);
        return module.ShouldNotBeNull(diagnostics?.AsString ?? "Unknown Error");
    }

    /// <summary>
    ///     The strings belong to the session. Freeing them corrupts the heap, which takes down the whole test run.
    /// </summary>
    [Fact]
    public void LoadModuleInfoFromIRBlobLeavesTheStringsToTheSession()
    {
        var session = CreateSession();
        LoadModule(session, "int getValue() { return 1; }").Serialize(out var ir).Succeeded.ShouldBeTrue();

        for (var call = 0; call < 10; call++)
        {
            Slang.LoadModuleInfoFromIRBlob(session, ir.Buffer, (nuint)ir.Buffer.Length, out _, out var compilerVersion, out var name).Succeeded.ShouldBeTrue();

            name.ShouldBe("MyShader");
            compilerVersion.ShouldNotBeNullOrEmpty();
        }

        GC.KeepAlive(ir);
    }

    [Fact]
    public void SpecializeWithType()
    {
        var module = LoadModule(CreateSession(), GenericShader);
        var type = module.GetLayout(0, out _).FindTypeByName("Two").ShouldNotBeNull();

        ShouldSpecialize(module, SpecializationArg.FromType(type));
    }

    [Fact]
    public void SpecializeWithExpression() =>
        ShouldSpecialize(LoadModule(CreateSession(), GenericShader), SpecializationArg.FromExpression("Two"));

    private static void ShouldSpecialize(IModule module, SpecializationArg argument)
    {
        module.FindEntryPointByName("computeMain", out var entryPoint).Succeeded.ShouldBeTrue();

        entryPoint.Specialize([argument], out var specialized, out var diagnostics)
            .Succeeded.ShouldBeTrue(diagnostics?.AsString ?? "Unknown Error");

        specialized.GetSpecializationParamCount().ShouldBe(0);
    }

    [Fact]
    public void ParseCommandLineArguments()
    {
        // More than once, as freeing what the auxiliary allocation owns wouldn't always show on the first call
        for (var call = 0; call < 10; call++)
        {
            fixture.GlobalSession.ParseCommandLineArguments(["-target", "spirv", "-I", "Assets/"], out var sessionDesc, out var auxAllocation).Succeeded.ShouldBeTrue();

            try
            {
                sessionDesc.Targets.ShouldNotBeNull().ShouldHaveSingleItem().Format.ShouldBe(SlangCompileTarget.Spirv);
                sessionDesc.CompilerOptionEntries.ShouldNotBeNull()
                    .ShouldContain(entry => entry.Name == CompilerOptionName.Include && entry.Value.StringValue0 == "Assets/");

                // Everything was copied, so the description works as input as well
                fixture.GlobalSession.CreateSession(sessionDesc, out var session).Succeeded.ShouldBeTrue();
                session.LoadModule("MyShader", out var diagnostics).ShouldNotBeNull(diagnostics?.AsString ?? "Unknown Error");
            }
            finally
            {
                auxAllocation.ShouldNotBe(0);
                Marshal.Release(auxAllocation);
            }
        }
    }

    [Fact]
    public void ParseInvalidCommandLineArguments()
    {
        fixture.GlobalSession.ParseCommandLineArguments(["-not-an-option"], out var sessionDesc, out var auxAllocation).Failed.ShouldBeTrue();

        sessionDesc.Targets.ShouldBeNull();
        auxAllocation.ShouldBe(0);
    }
}
