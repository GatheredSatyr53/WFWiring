using System.Composition;
using Microsoft.DotNet.DesignTools.Protocol;
using Microsoft.DotNet.DesignTools.Protocol.DataPipe;
using Microsoft.DotNet.DesignTools.Protocol.Endpoints;

namespace WFWiring.Designer.Protocol;

[Shared]
[ExportEndpoint]
public sealed class BindingCatalogEndpoint : Endpoint<BindingCatalogRequest, BindingCatalogResponse>
{
    public const string EndpointName = "WFWiring.GetBindingCatalog";
    public override string Name => EndpointName;

    protected override BindingCatalogRequest CreateRequest(IDataPipeReader reader) => new(reader);
    protected override BindingCatalogResponse CreateResponse(IDataPipeReader reader) => new(reader);
}

public sealed class BindingCatalogRequest : Request
{
    public BindingCatalogRequest(SessionId sessionId) => SessionId = sessionId;
    public BindingCatalogRequest(IDataPipeReader reader) : base(reader) { }

    public SessionId SessionId { get; private set; }

    protected override void ReadProperties(IDataPipeReader reader) =>
        SessionId = reader.ReadSessionId(nameof(SessionId));

    protected override void WriteProperties(IDataPipeWriter writer) =>
        writer.Write(nameof(SessionId), SessionId);
}

public sealed class BindingCatalogResponse : Response
{
    public BindingCatalogResponse(string catalog) => Catalog = catalog;
    public BindingCatalogResponse(IDataPipeReader reader) : base(reader) { }

    public string Catalog { get; private set; }

    protected override void ReadProperties(IDataPipeReader reader) =>
        Catalog = reader.ReadString(nameof(Catalog));

    protected override void WriteProperties(IDataPipeWriter writer) =>
        writer.Write(nameof(Catalog), Catalog);
}
