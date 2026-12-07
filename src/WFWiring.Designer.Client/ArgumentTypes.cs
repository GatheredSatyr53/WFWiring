using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace WFWiring.Designer.Client;

internal sealed class ArgumentTypes
{
    private readonly SemanticModel model;
    private readonly INamedTypeSymbol control;
    private readonly CSharpCompilation compilation;

    public ArgumentTypes(SemanticModel model, ClassDeclarationSyntax declaration)
    {
        this.model = model;
        control = model.GetDeclaredSymbol(declaration);
        compilation = (CSharpCompilation)model.Compilation;
    }

    public ITypeSymbol Parameter(ParameterSyntax parameter) =>
        (model.GetDeclaredSymbol(parameter) as IParameterSymbol)?.Type;

    public bool Accepts(ITypeSymbol target, ITypeSymbol value) =>
        target != null && value != null && target.TypeKind != TypeKind.Error && value.TypeKind != TypeKind.Error &&
        compilation.ClassifyConversion(value, target).IsImplicit;

    public bool Accepts(ITypeSymbol target, SpecialType value) =>
        Accepts(target, compilation.GetSpecialType(value));

    public ITypeSymbol Component(string name) => name.Length == 0 ? control : MemberType(control, name);

    public ITypeSymbol Property(string component, string property) =>
        MemberType(Component(component), property);

    public ITypeSymbol EventArgument(string component, string eventName, int index)
    {
        var invoke = (MemberType(Component(component), eventName) as INamedTypeSymbol)?.DelegateInvokeMethod;
        return invoke != null && index < invoke.Parameters.Length ? invoke.Parameters[index].Type : null;
    }

    private static ITypeSymbol MemberType(ITypeSymbol type, string name)
    {
        for (var current = type as INamedTypeSymbol; current != null; current = current.BaseType)
        {
            var member = current.GetMembers(name).FirstOrDefault();
            if (member != null)
            {
                return member switch
                {
                    IFieldSymbol field => field.Type,
                    IPropertySymbol property => property.Type,
                    IEventSymbol sourceEvent => sourceEvent.Type,
                    _ => null
                };
            }
        }

        return null;
    }

    public string[] Suppliers(string component, ITypeSymbol target)
    {
        if (Component(component) is not INamedTypeSymbol receiver)
            return [];

        var names = new HashSet<string>(StringComparer.Ordinal);
        var compatible = new List<string>();
        for (var current = receiver; current != null; current = current.BaseType)
        {
            foreach (var group in current.GetMembers().Where(member => member.CanBeReferencedByName)
                         .GroupBy(member => member.Name, StringComparer.Ordinal))
            {
                if (!names.Add(group.Key))
                    continue;

                foreach (var member in group)
                {
                    if (member.IsStatic || !compilation.IsSymbolAccessibleWithin(member, control, receiver))
                        continue;

                    var invoke = member switch
                    {
                        IMethodSymbol { MethodKind: MethodKind.Ordinary, Arity: 0 } method => method,
                        IFieldSymbol { Type: INamedTypeSymbol fieldType } => fieldType.DelegateInvokeMethod,
                        IPropertySymbol { IsIndexer: false, GetMethod: { } getter, Type: INamedTypeSymbol propertyType }
                            when compilation.IsSymbolAccessibleWithin(getter, control, receiver)
                            => propertyType.DelegateInvokeMethod,
                        _ => null
                    };
                    if (invoke is { ReturnsVoid: false, Parameters.Length: 0 } && Accepts(target, invoke.ReturnType))
                    {
                        compatible.Add(member.Name);
                        break;
                    }
                }
            }
        }

        return [.. compatible.OrderBy(name => name, StringComparer.Ordinal)];
    }

    public IMethodSymbol[] Constructors(ITypeSymbol type)
    {
        if (type is not INamedTypeSymbol { IsAbstract: false, IsStatic: false, IsRefLikeType: false,
            TypeKind: TypeKind.Class or TypeKind.Struct } named ||
            named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
            return [];

        var hasRequiredMembers = false;
        for (var current = named; current != null; current = current.BaseType)
            hasRequiredMembers |= current.GetMembers().Any(member =>
                member is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true });

        return [.. named.InstanceConstructors.Where(constructor =>
            compilation.IsSymbolAccessibleWithin(constructor, control) &&
            (!hasRequiredMembers || constructor.GetAttributes().Any(attribute =>
                attribute.AttributeClass?.ToDisplayString() == "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute")) &&
            constructor.Parameters.All(parameter => parameter.RefKind == RefKind.None &&
                parameter.Type.TypeKind is not (TypeKind.Pointer or TypeKind.FunctionPointer) &&
                !parameter.Type.IsRefLikeType))];
    }
}
