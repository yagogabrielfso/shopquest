using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace ShopQuest.ArchitectureTests;

public class ModuleBoundaryTests
{
    private static readonly string[] Modules = ["Catalog", "Orders", "Payments", "Notifications"];

    public static IEnumerable<object[]> AllModules => Modules.Select(m => new object[] { m });

    private static List<string> ReferencesOf(string assemblyName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, assemblyName + ".dll");
        using var stream = File.OpenRead(path);
        using var pe = new PEReader(stream);
        var md = pe.GetMetadataReader();
        return md.AssemblyReferences
                 .Select(h => md.GetString(md.GetAssemblyReference(h).Name))
                 .ToList();
    }

    [Theory]
    [MemberData(nameof(AllModules))]
    public void ModuleTalksToOtherModulesOnlyThroughContracts(string module)
    {
        var forbidden = Modules.Where(m => m != module)
                               .Select(m => $"ShopQuest.Modules.{m}")
                               .ToHashSet();

        var violations = ReferencesOf($"ShopQuest.Modules.{module}").Where(forbidden.Contains).ToList();

        Assert.Empty(violations);
    }

    [Fact]
    public void SharedKernelDependsOnNoModule()
    {
        var refs = ReferencesOf("ShopQuest.SharedKernel");
        Assert.DoesNotContain(refs, n => n.StartsWith("ShopQuest.Modules.", StringComparison.Ordinal));
    }
}
