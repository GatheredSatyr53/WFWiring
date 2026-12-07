using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml.Linq;
using EnvDTE;
using Microsoft.DotNet.DesignTools.Client;
using Microsoft.DotNet.DesignTools.Client.TypeRouting;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using WFWiring.Designer.Protocol;

namespace WFWiring.Designer.Client;

[ExportTypeRoutingDefinitionProvider]
internal sealed class BindingEditorRouting : TypeRoutingDefinitionProvider
{
    public override IEnumerable<TypeRoutingDefinition> GetDefinitions()
    {
        yield return new TypeRoutingDefinition(
            TypeRoutingKinds.Editor, "WFWiring.BindingEditor", typeof(BindingPropertyEditor));
    }
}

public sealed class BindingPropertyEditor : UITypeEditor
{
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) => UITypeEditorEditStyle.Modal;

    public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
    {
        if (provider == null)
            return value;

        var ui = provider.GetService(typeof(IUIService)) as IUIService;
        try
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            var editorService = provider.GetRequiredService<IWindowsFormsEditorService>();
            var session = provider.GetRequiredService<DesignerSession>();
            var client = provider.GetRequiredService<IDesignToolsClient>();
            var endpoint = client.Protocol.GetEndpoint<BindingCatalogEndpoint>().GetSender(client);
            var catalog = XElement.Parse(endpoint.SendRequest(new BindingCatalogRequest(session.Id)).Catalog);
            if (catalog.Attribute("error") is XAttribute error)
                throw new InvalidOperationException(error.Value);

            var dte = provider.GetService(typeof(SDTE)) as DTE ?? Package.GetGlobalService(typeof(SDTE)) as DTE;
            var files = BindingFiles.Open(dte, (string)catalog.Attribute("root"));
            using (var dialog = new BindingEditor(files, catalog))
                editorService.ShowDialog(dialog);
        }
        catch (Exception exception)
        {
            if (ui != null)
                ui.ShowError(exception.Message);
            else
                MessageBox.Show(exception.Message, "Event Bindings", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        return value;
    }
}
