using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace WFWiring.WinForms;

[ToolboxItem(true)]
[Designer("WFWiring.EventBindingDesigner")]
public sealed class EventBindingComponent : Component, ISupportInitialize
{
    private Action unsubscribe;

    public EventBindingComponent()
    {
    }

    public EventBindingComponent(IContainer container)
    {
        if (container == null)
            throw new ArgumentNullException(nameof(container));

        container.Add(this);
    }

    [Category("WFWiring")]
    [Description("Choose the events and methods to connect.")]
    [Editor("WFWiring.BindingEditor", typeof(UITypeEditor))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public EventBindingSettings Bindings { get; set; } = new();

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(null)]
    public Control Owner { get; set; }

    void ISupportInitialize.BeginInit()
    {
    }

    void ISupportInitialize.EndInit()
    {
        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime &&
            unsubscribe == null && Owner is IEventBindingOwner owner)
        {
            unsubscribe = owner.SubscribeToEvents();
        }
    }

    protected override void Dispose(bool disposing)
    {
        try
        {
            if (disposing)
            {
                var detach = unsubscribe;
                unsubscribe = null;
                detach?.Invoke();
            }
        }
        finally
        {
            base.Dispose(disposing);
        }
    }
}

public interface IEventBindingOwner
{
    Action SubscribeToEvents();
}

[Editor("WFWiring.BindingEditor", typeof(UITypeEditor))]
public sealed class EventBindingSettings
{
    public override string ToString() => "Edit event bindings…";
}
