using SlangShaderSharp.Internal;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace SlangShaderSharp;

/// <summary>
///     A global session for interaction with the Slang library.
///
///     An application may create and re-use a single global session across
///     multiple sessions, in order to amortize startups costs (in current
///     Slang this is mostly the cost of loading the Slang standard library).
///
///     A single global session object is currently *not* thread-safe. Unless
///     documented otherwise, a global session and the objects created from it
///     should be externally synchronized when shared across threads. Distinct
///     global sessions may be used from different threads in parallel.
/// </summary>
[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf8)]
[Guid("c140b5fd-0c78-452e-ba7c-1a1e70c7f71c")]
public partial interface IGlobalSession
{
    /// <summary>
    ///     Create a new session for loading and compiling code.
    /// </summary>
    [PreserveSig]
    SlangResult CreateSession(
        in SessionDesc description,
        out ISession session);

    /// <summary>
    ///     Look up the internal ID of a profile by its `name`.
    ///
    ///     Profile IDs are *not* guaranteed to be stable across versions
    ///     of the Slang library, so clients are expected to look up
    ///     profiles by name at runtime.
    /// </summary>
    [PreserveSig]
    SlangProfileID FindProfile(string name);

    /// <summary>
    ///     Set the path that downstream compilers (aka back end compilers) will be looked from.
    /// </summary>
    /// <param name="passThrough">Identifies the downstream compiler</param>
    /// <param name="path">The path to find the downstream compiler (shared library/dll/executable)</param>
    /// <remarks>
    ///     For back ends that are dlls/shared libraries, it will mean the path will
    ///     be prefixed with the path when calls are made out to ISlangSharedLibraryLoader.
    ///     For executables - it will look for executables along the path */
    /// </remarks>
    [PreserveSig]
    void SetDownstreamCompilerPath(
        SlangPassThrough passThrough,
        string path);

    /// <summary>
    ///     Set the 'prelude' for generated code for a 'downstream compiler'.
    /// </summary>
    /// <param name="passThrough">The downstream compiler for generated code that will have the prelude applied to it.</param>
    /// <param name="preludeText">The text added pre-pended verbatim before the generated source</param>
    /// <remarks>
    ///     That for pass-through usage, prelude is not pre-pended, preludes are for code generation only.
    /// </remarks>
    [PreserveSig]
    [Obsolete("Use SetLanguagePrelude instead")]
    void SetDownstreamCompilerPrelude(
        SlangPassThrough passThrough,
        string preludeText);

    /// <summary>
    ///     Get the 'prelude' for generated code for a 'downstream compiler'.
    /// </summary>
    /// <param name="passThrough">The downstream compiler for generated code that will have the prelude applied to it.</param>
    /// <param name="prelude">Blob that holds the string of the prelude.</param>
    [PreserveSig]
    [Obsolete("Use GetLanguagePrelude instead")]
    void GetDownstreamCompilerPrelude(
      SlangPassThrough passThrough,
      out ISlangBlob prelude);

    /// <summary>
    ///     Get the build version 'tag' string. The string is the same as produced via `git describe
    ///     --tags` for the project. If Slang is built separately from the automated build scripts the
    ///     contents will by default be 'unknown'. Any string can be set by changing the contents of
    ///     'slang-tag-version.h' file and recompiling the project.
    ///
    ///     This method will return exactly the same result as the free function spGetBuildTagString.
    /// </summary>
    /// <returns>The build tag string</returns>
    [PreserveSig]
    [return: MarshalUsing(typeof(NoFreeUtf8StringMarshaller))]
    string GetBuildTagString();

    /// <summary>
    ///     For a given source language set the default compiler.
    ///     If a default cannot be chosen (for example the target cannot be achieved by the default),
    ///     the default will not be used.
    /// </summary>
    /// <param name="sourceLanguage">the source language</param>
    /// <param name="defaultCompiler">the default compiler for that language</param>
    [PreserveSig]
    SlangResult SetDefaultDownstreamCompiler(
        SlangSourceLanguage sourceLanguage,
        SlangPassThrough defaultCompiler);

    /// <summary>
    ///     For a source type get the default compiler
    /// </summary>
    /// <param name="sourceLanguage">the source language</param>
    /// <returns>The downstream compiler for that source language</returns>
    [PreserveSig]
    SlangPassThrough GetDefaultDownstreamCompiler(SlangSourceLanguage sourceLanguage);

    /// <summary>
    ///     Set the 'prelude' placed before generated code for a specific language type.
    /// </summary>
    /// <param name="sourceLanguage">The language the prelude should be inserted on.</param>
    /// <param name="preludeText">The text added pre-pended verbatim before the generated source</param>
    [PreserveSig]
    void SetLanguagePrelude(
        SlangSourceLanguage sourceLanguage,
        string preludeText);

    /// <summary>
    ///     Get the 'prelude' associated with a specific source language.
    /// </summary>
    /// <param name="sourceLanguage"> The language the prelude should be inserted on.</param>
    /// <param name="prelude"> The language the prelude should be inserted on.</param>
    [PreserveSig]
    void GetLanguagePrelude(
        SlangSourceLanguage sourceLanguage,
        out ISlangBlob prelude);

    /// <summary>
    ///     Create a compile request.
    /// </summary>
    [PreserveSig]
    [Obsolete("No Reason Specified")]
    SlangResult CreateCompileRequest(out ICompileRequest compileRequest);

    /// <summary>
    ///  Add new builtin declarations to be used in subsequent compiles.
    /// </summary>
    [PreserveSig]
    [Obsolete("No Reason Specified")]
    void AddBuiltins(
        string sourcePath,
        string sourceString);

    /// <summary>
    ///     Set the session shared library loader. If this changes the loader, it may cause shared
    ///     libraries to be unloaded
    /// </summary>
    /// <param name="loader">The loader to set. Setting nullptr sets the default loader.</param>
    [PreserveSig]
    void SetSharedLibraryLoader(ISlangSharedLibraryLoader loader);

    /// <summary>
    ///     Gets the currently set shared library loader
    /// </summary>
    /// <returns>Gets the currently set loader. If returns nullptr, it's the default loader</returns>
    [PreserveSig]
    [return: MarshalUsing(typeof(NoFreeComInterfaceMarshaller<ISlangSharedLibraryLoader>))]
    ISlangSharedLibraryLoader GetSharedLibraryLoader();

    /// <summary>
    ///     Returns SLANG_OK if the compilation target is supported for this session
    /// </summary>
    /// <param name="target">The compilation target to test</param>
    /// <returns>
    ///     SLANG_OK if the target is available
    ///     SLANG_E_NOT_IMPLEMENTED if not implemented in this build
    ///     SLANG_E_NOT_FOUND if other resources (such as shared libraries) required to make target work
    ///     could not be found SLANG_FAIL other kinds of failures
    /// </returns>
    [PreserveSig]
    SlangResult CheckCompileTargetSupport(SlangCompileTarget target);

    [PreserveSig]
    SlangResult CheckPassThroughSupport(SlangPassThrough passThrough);

    /// <summary>
    ///     Compile from (embedded source) the core module on the session.
    ///      Will return a failure if there is already a core module available
    /// </summary>
    /// <param name="flags">flags to control compilation</param>
    /// <remarks>
    ///      NOTE! API is experimental and not ready for production code
    /// </remarks>
    [PreserveSig]
    SlangResult CompileCoreModule(CompileCoreModuleFlags flags);

    /// <summary>
    ///     Load the core module. Currently loads modules from the file system.
    /// </summary>
    /// <param name="coreModule">Start address of the serialized core module</param>
    /// <param name="coreModuleSizeInBytes">The size in bytes of the serialized core module</param>
    /// <remarks>
    ///      NOTE! API is experimental and not ready for production code
    /// </remarks>
    [PreserveSig]
    SlangResult LoadCoreModule(
        nint coreModule,
        nuint coreModuleSizeInBytes);

    /// <summary>
    ///     Save the core module to the file system
    /// </summary>
    /// <param name="archiveType">The type of archive used to hold the core module</param>
    /// <param name="outBlob">he serialized blob containing the core module</param>
    /// <remarks>
    ///     NOTE! API is experimental and not ready for production code
    /// </remarks>
    [PreserveSig]
    SlangResult SaveCoreModule(
        SlangArchiveType archiveType,
        out ISlangBlob outBlob);

    /// <summary>
    ///     Look up the internal ID of a capability by its `name`.
    ///
    ///     Capability IDs are *not* guaranteed to be stable across versions
    ///     of the Slang library, so clients are expected to look up
    ///     capabilities by name at runtime.
    /// </summary>
    [PreserveSig]
    SlangCapabilityID FindCapability(string name);

    /// <summary>
    ///     Set the downstream/pass through compiler to be used for a transition from the source type to
    ///     the target type
    /// </summary>
    /// <param name="source">he source 'code gen target'</param>
    /// <param name="target">The target 'code gen target'</param>
    /// <param name="compiler">The compiler/pass through to use for the transition from source to target</param>
    [PreserveSig]
    void SetDownstreamCompilerForTransition(
       SlangCompileTarget source,
       SlangCompileTarget target,
       SlangPassThrough compiler);

    /// <summary>
    ///     Get the downstream/pass through compiler for a transition specified by source and target
    /// </summary>
    /// <param name="source">The source 'code gen target'</param>
    /// <param name="target">The target 'code gen target'</param>
    /// <returns>The compiler that is used for the transition. Returns SLANG_PASS_THROUGH_NONE it is not defined</returns>
    [PreserveSig]
    SlangPassThrough GetDownstreamCompilerForTransition(
        SlangCompileTarget source,
        SlangCompileTarget target);

    /// <summary>
    ///     Get the time in seconds spent in the slang and downstream compiler.
    /// </summary>
    [PreserveSig]
    void GetCompilerElapsedTime(
        out double totalTime,
        out double downstreamTime);

    /// <summary>
    ///     Specify a spirv.core.grammar.json file to load and use when
    ///     parsing and checking any SPIR-V code
    /// </summary>
    [PreserveSig]
    SlangResult SetSPIRVCoreGrammar(string jsonPath);

    /// <summary>
    ///     Parse slangc command line options into a SessionDesc that can be used to create a session
    ///     with the targets and compiler options specified in the command line.
    /// </summary>
    /// <remarks>
    ///     <para>The session description receives:</para>
    ///     <list type="bullet">
    ///         <item>
    ///             One target per <c>-target</c>. With no <c>-target</c>, targets are inferred from the extensions of
    ///             <c>-o</c> paths, or else from a <c>-profile</c> that implies a target.
    ///         </item>
    ///         <item>
    ///             The target options given after a <c>-target</c>, in that target's <c>CompilerOptionEntries</c>.
    ///             Target options are <c>-profile</c>, <c>-capability</c>, <c>-fp-mode</c>, <c>-whole-program</c>,
    ///             <c>-embed-downstream-ir</c>, the layout options <c>-fvk-use-scalar-layout</c>, <c>-fvk-use-dx-layout</c>
    ///             and <c>-fvk-use-c-layout</c>, and the <c>-emit-spirv-*</c> and <c>-emit-cpu-*</c> options. The
    ///             profile's version is also stored in <see cref="TargetDesc.Profile"/>. A stage that the profile
    ///             names (for example the compute stage of <c>cs_6_0</c>) is not kept, because entry points
    ///             supply their own stages. Each target's <c>CompilerOptionEntries</c> also repeat the session
    ///             options other than <c>-X...</c>.
    ///         </item>
    ///         <item>
    ///             Target options given before the first <c>-target</c>. With a single target, declared or
    ///             inferred, they apply to it. With no target, they become session options for the targets
    ///             added to the session, except that a <c>-profile</c> fails the call. With several targets
    ///             they are rejected.
    ///         </item>
    ///         <item>
    ///             All other options, wherever they appear (for example <c>-I</c>, <c>-D</c>, <c>-O</c>, <c>-g</c>,
    ///             <c>-matrix-layout-row-major</c>, <c>-r</c>, <c>-X...</c>), as session options.
    ///         </item>
    ///     </list>
    ///     <para>
    ///         Options that configure a compilation rather than a session are accepted and ignored, for
    ///         example positional input paths (source files, <c>.slang-module</c> and <c>.slang-lib</c> files, and
    ///         the stdin path <c>-</c> after <c>--</c>, none of which are read), <c>-entry</c>, <c>-stage</c>, <c>-specialize</c>,
    ///         <c>-module-name</c> and <c>-depfile</c>. A module given with <c>-r</c> is instead loaded during the call
    ///         and kept as a session option. Output paths are used only to infer a target from their
    ///         extension when no <c>-target</c> is given, and are not retained, so <c>-target hlsl -o foo.spv</c>
    ///         yields only the HLSL target. Only an explicit <c>-whole-program</c> selects whole-program code
    ///         generation for a target. Neither an output path nor the implicit output that slangc gives
    ///         a single target with no <c>-o</c> (for example <c>-target spirv</c>, <c>-target metal</c> or
    ///         <c>-target cuda</c>) selects it. Because the session receives no entry points or output paths,
    ///         the slangc checks on them, such as the error for a <c>-stage</c> with no <c>-entry</c>, are not
    ///         made.
    ///     </para>
    ///     <para>
    ///         Some options act on this global session during the call, for example
    ///         <c>-load-core-module</c>, <c>-compile-core-module</c>, <c>-save-core-module</c>, <c>-spirv-core-grammar</c>,
    ///         <c>-default-downstream-compiler</c> and the <c>-&lt;compiler&gt;-path</c> options. Their effects are not
    ///         undone when the call fails.
    ///     </para>
    /// </remarks>
    /// <param name="argc">The number of command line arguments.</param>
    /// <param name="argv">An input array of command line arguments to parse.</param>
    /// <param name="sessionDesc">Receives the parsed session desc. Anything already in it is ignored.</param>
    /// <param name="auxAllocation">
    ///     Auxiliary memory allocated to hold data used in the session desc. <paramref name="sessionDesc"/> is a copy, so
    ///     this can be released with <see cref="Marshal.Release"/> right away. It leaks if it isn't.
    /// </param>
    /// <returns>
    ///     <c>SLANG_OK</c> on success. A failure result if the session desc's <c>structureSize</c> is too
    ///     small, or if the parser reports an error, for example:
    ///     <list type="bullet">
    ///         <item>
    ///             a malformed argument: an unknown option, a missing option value, an unknown target,
    ///             profile, capability, stage or option value, or a <c>-r</c> module that cannot be loaded;
    ///         </item>
    ///         <item>
    ///             conflicting settings: a target repeated after a different <c>-target</c>, conflicting
    ///             profiles for a target, a <c>-profile</c> with no <c>-target</c> that implies no target, a profile
    ///             or target option given before several targets, a capability that the profile cannot
    ///             provide, or options that require or exclude each other.
    ///         </item>
    ///     </list>
    ///     On any failure <paramref name="sessionDesc"/> is left unchanged and <paramref name="auxAllocation"/> is
    ///     set to null. No diagnostic text is returned.
    /// </returns>
    [PreserveSig]
    SlangResult ParseCommandLineArguments(
        int argc,
        [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)][In] string[] argv,
        [MarshalUsing(typeof(FilledSessionDescMarshaller))] ref SessionDesc sessionDesc,
        out nint auxAllocation);

    /// <summary>
    ///     Computes a digest that uniquely identifies the session description.
    /// </summary>
    [PreserveSig]
    SlangResult GetSessionDescDigest(
        ref SessionDesc sessionDesc,
        out ISlangBlob blob);

    /// <summary>
    ///     Compile from (embedded source) the builtin module on the session.
    ///      Will return a failure if there is already a builtin module available.
    /// </summary>
    /// <param name="module">The builtin module name.</param>
    /// <param name="flags">flags to control compilation</param>
    /// <remarks>
    ///      NOTE! API is experimental and not ready for production code.
    /// </remarks>
    [PreserveSig]
    SlangResult CompileBuiltinModule(
        BuiltinModuleName module,
        CompileCoreModuleFlags flags);

    /// <summary>
    ///     Load a builtin module. Currently loads modules from the file system.
    /// </summary>
    /// <param name="module">The builtin module name</param>
    /// <param name="moduleData">Start address of the serialized core module</param>
    /// <param name="sizeInBytes">The size in bytes of the serialized builtin module</param>
    /// <remarks>
    ///     NOTE! API is experimental and not ready for production code
    /// </remarks>
    [PreserveSig]
    SlangResult LoadBuiltinModule(
        BuiltinModuleName module,
        nint moduleData,
        nuint sizeInBytes);

    /// <summary>
    ///      Save the builtin module to the file system
    /// </summary>
    /// <param name="module">The builtin module name</param>
    /// <param name="archiveType">The type of archive used to hold the builtin module</param>
    /// <param name="blob">The serialized blob containing the builtin module</param>
    /// <remarks>
    ///     NOTE! API is experimental and not ready for production code
    /// </remarks>
    [PreserveSig]
    SlangResult SaveBuiltinModule(
        BuiltinModuleName module,
        SlangArchiveType archiveType,
        out ISlangBlob blob);

    /// <summary>
    ///     Get the on-disk path of the downstream/pass-through compiler that Slang will actually load
    ///     and use for <paramref name="passThrough"/>, applying the same lazy discovery and library search order used
    ///     during compilation. This lets a client locate the exact library Slang selected - for example,
    ///     the specific NVRTC that will compile CUDA - and load it itself to query capabilities (such as
    ///     the supported architectures) directly.
    ///
    ///     This is not a cheap accessor: the first call for a given <paramref name="passThrough"/> performs discovery and
    ///     loads the downstream library into the process (then memoizes it for subsequent calls).
    ///
    ///     The path is recovered from the loaded shared library, so it is available for the shared-library
    ///     pass-throughs (e.g. NVRTC, DXC, FXC, glslang). A pass-through backed by an executable located
    ///     on <c>PATH</c> (e.g. Clang/GCC/VS) or a target without shared-library introspection (e.g. WASM) has
    ///     no such path and returns <see cref="SlangResult.SLANG_E_NOT_AVAILABLE"/>, which the client must keep distinct
    ///     from <see cref="SlangResult.SLANG_E_NOT_FOUND"/> (the compiler was not located at all).
    /// </summary>
    /// <param name="passThrough">The downstream compiler to query (e.g. <see cref="SlangPassThrough.Nvrtc"/>).</param>
    /// <param name="path">On <see cref="SlangResult.SLANG_OK"/> receives the resolved library path as a blob; left untouched on any failure return.</param>
    /// <returns>
    ///    <see cref="SlangResult.SLANG_OK"/> if the compiler was located, loaded, and its path recovered.
    ///    <see cref="SlangResult.SLANG_E_NOT_FOUND"/> if the compiler could not be located or loaded (and likewise for
    ///    <see cref="SlangPassThrough.None"/> or an out-of-range value). <see cref="SlangResult.SLANG_E_NOT_AVAILABLE"/> if the compiler was
    ///    loaded but has no recoverable on-disk path - it is not backed by a shared library (an
    ///    executable-based command-line compiler such as Clang/GCC/VS, or Metal) or the platform has no
    ///    shared-library introspection (e.g. WASM).
    /// </returns>
    [PreserveSig]
    SlangResult GetDownstreamCompilerPath(
        SlangPassThrough passThrough,
        out ISlangBlob path);
}

public static class IGlobalSessionExtensions
{
    extension(IGlobalSession globalSession)
    {
        /// <inheritdoc cref="IGlobalSession.ParseCommandLineArguments"/>
        public SlangResult ParseCommandLineArguments(string[] argv, out SessionDesc sessionDesc, out nint auxAllocation)
        {
            sessionDesc = new SessionDesc();
            return globalSession.ParseCommandLineArguments(argv.Length, argv, ref sessionDesc, out auxAllocation);
        }
    }
}
