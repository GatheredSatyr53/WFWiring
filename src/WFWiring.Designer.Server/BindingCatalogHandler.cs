using System;
using System.ComponentModel;
using System.Linq;
using System.Xml.Linq;
using Microsoft.DotNet.DesignTools.Protocol.Endpoints;
using WFWiring.Designer.Protocol;
using WFWiring.WinForms;

namespace WFWiring.Designer.Server;

[ExportRequestHandler(BindingCatalogEndpoint.EndpointName)]
internal sealed class BindingCatalogHandler : RequestHandler<BindingCatalogRequest, BindingCatalogResponse>
{
    public override BindingCatalogResponse HandleRequest(BindingCatalogRequest request)
    {
        var host = GetDesignerHost(request.SessionId);
        var components = host.Container.Components.Cast<IComponent>().ToArray();
        if (components.OfType<EventBindingComponent>().Count() != 1)
        {
            return new BindingCatalogResponse(new XElement("catalog",
                new XAttribute("error", "Use one EventBindingComponent per form or user control.")).ToString());
        }

        var sources = components
            .Where(component => component != host.RootComponent && component is not EventBindingComponent &&
                !string.IsNullOrEmpty(component.Site?.Name))
            .OrderBy(component => component.Site.Name)
            .Select(component => DescribeSource(component, component.Site.Name));
        var catalog = new XElement("catalog", new XAttribute("root", host.RootComponentClassName),
            DescribeSource(host.RootComponent, ""), sources);

        return new BindingCatalogResponse(catalog.ToString(SaveOptions.DisableFormatting));
    }

    private static XElement DescribeSource(IComponent component, string name)
    {
        var events = TypeDescriptor.GetEvents(component).Cast<EventDescriptor>()
            .Where(descriptor => descriptor.IsBrowsable)
            .OrderBy(descriptor => descriptor.Name)
            .Select(DescribeEvent);
        var properties = component.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Where(property => property.GetMethod?.IsPublic == true && property.GetIndexParameters().Length == 0)
            .Select(property => property.Name)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(property => property, StringComparer.Ordinal)
            .Select(property => new XElement("property", new XAttribute("name", property)));
        return new XElement("source", new XAttribute("name", name), events, properties);
    }

    private static XElement DescribeEvent(EventDescriptor descriptor)
    {
        var type = descriptor.EventType;
        var invoke = type.GetMethod("Invoke");
        if (invoke?.ReturnType != typeof(void) || type.IsNested || type.ContainsGenericParameters)
            return null;

        var parameters = invoke.GetParameters();
        if (parameters.Any(parameter => parameter.ParameterType.IsByRef || parameter.ParameterType.IsPointer ||
            parameter.ParameterType.IsByRefLike || parameter.ParameterType.IsFunctionPointer))
            return null;

        return new XElement("event", new XAttribute("name", descriptor.Name),
            new XAttribute("delegate", TypeName(type)), parameters.Select(parameter =>
                new XElement("argument", new XAttribute("name", parameter.Name ?? "Argument"),
                    new XAttribute("type", parameter.ParameterType.Name))));
    }

    private static string TypeName(Type type)
    {
        if (type.IsArray)
            return TypeName(type.GetElementType()) + "[" + new string(',', type.GetArrayRank() - 1) + "]";
        if (!type.IsGenericType)
            return "global::" + type.FullName.Replace('+', '.');
        return "global::" + type.FullName.Split('`')[0] + "<" +
            string.Join(", ", type.GetGenericArguments().Select(TypeName)) + ">";
    }
}
