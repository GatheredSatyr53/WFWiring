using WFWiring;

namespace WFWiring.SmokeTest;

[EventBinding(nameof(button), nameof(EventSource.Click), "() => Record(\"button\")")]
[EventBinding(nameof(list), nameof(EventSource.Changed), "(_, value) => Record(\"item\", value)")]
partial class Control { }
