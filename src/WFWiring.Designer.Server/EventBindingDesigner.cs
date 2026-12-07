using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using Microsoft.DotNet.DesignTools.TypeRouting;
using WFWiring.WinForms;

namespace WFWiring.Designer.Server;

[ExportTypeRoutingDefinitionProvider]
internal sealed class BindingDesignerRouting : TypeRoutingDefinitionProvider
{
    public override IEnumerable<TypeRoutingDefinition> GetDefinitions()
    {
        yield return new TypeRoutingDefinition(
            TypeRoutingKinds.Designer, "WFWiring.EventBindingDesigner", typeof(EventBindingDesigner));
    }
}

internal sealed class EventBindingDesigner : Microsoft.DotNet.DesignTools.Designers.ComponentDesigner
{
    public override void InitializeNewComponent(IDictionary defaultValues)
    {
        base.InitializeNewComponent(defaultValues);
        if (GetService(typeof(IDesignerHost)) is IDesignerHost { RootComponent: Control owner })
        {
            TypeDescriptor.GetProperties(Component)[nameof(EventBindingComponent.Owner)]
                .SetValue(Component, owner);
        }
    }
}
