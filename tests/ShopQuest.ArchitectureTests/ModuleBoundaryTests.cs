using System.Reflection;

namespace ShopQuest.ArchitectureTests;

public class ModuleBoundaryTests
{
    private static readonly string[] Modules = ["Catalog", "Orders", "Payments", "Notifications"];

    public static IEnumerable<object[]> AllModules => Modules.Select(m => new object[] { m });

    [Theory]
    [MemberData(nameof(AllModules))]
    public void ModuleTalksToOtherModulesOnlyThroughContracts(string module)
    {
        var forbidden = Modules.Where(m => m != module)
                               .Select(m => $"ShopQuest.Modules.{m}")   // nome exato: o .Contracts não entra
                               .ToHashSet();

        var violations = Assembly.Load($"ShopQuest.Modules.{module}")
                                 .GetReferencedAssemblies()
                                 .Select(a => a.Name!)
                                 .Where(forbidden.Contains)
                                 .ToList();

        Assert.Empty(violations);
    }

    [Fact]
    public void SharedKernelDependsOnNoModule()
    {
        var refs = Assembly.Load("ShopQuest.SharedKernel").GetReferencedAssemblies().Select(a => a.Name!);
        Assert.DoesNotContain(refs, n => n.StartsWith("ShopQuest.Modules.", StringComparison.Ordinal));
    }
}