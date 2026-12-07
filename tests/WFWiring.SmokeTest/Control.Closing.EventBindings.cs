using WFWiring;

namespace WFWiring.SmokeTest;

[EventBinding(nameof(button), nameof(EventSource.Closing), nameof(OnClosing))]
partial class Control { }
