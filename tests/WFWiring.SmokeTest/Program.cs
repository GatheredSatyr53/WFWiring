using System;
using System.Collections.Generic;
using System.Linq;

namespace WFWiring.SmokeTest;

partial class Control
{
    private readonly EventSource button = new();
    private readonly EventSource list = new();
    private readonly List<string> calls = new();

    private Control()
    {
        InitializeEventBindings();
    }

    private void Record(string action, int? value = null) =>
        calls.Add(value is null ? action : $"{action}={value}");

    private void OnClosing(object sender, EventArgs args) =>
        Record(ReferenceEquals(sender, button) && args == EventArgs.Empty ? "closing" : "unexpected");

    public static void Main()
    {
        var control = new Control();
        control.button.RaiseClick();
        control.list.RaiseChanged(42);
        control.button.RaiseClosing();

        if (!control.calls.SequenceEqual(new[] { "button", "item=42", "closing" }))
            throw new InvalidOperationException(string.Join(", ", control.calls));

        Console.WriteLine("Event bindings passed");
    }
}

sealed class EventSource
{
    public event Action Click;
    public event Action<object, int> Changed;
    public event EventHandler Closing;

    public void RaiseClick() => Click?.Invoke();
    public void RaiseChanged(int value) => Changed?.Invoke(this, value);
    public void RaiseClosing() => Closing?.Invoke(this, EventArgs.Empty);
}
