// <copyright file="GetDocumentFlowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// Handles <see cref="GetDocumentFlowQuery"/>.
/// </summary>
/// <param name="resolver">The resolver of the documents of the flow.</param>
/// <param name="builder">The builder of the nodes and the edges.</param>
/// <param name="quantities">The reader of the quantities.</param>
public sealed class GetDocumentFlowQueryHandler(DocumentFlowResolver resolver, DocumentFlowGraphBuilder builder, DocumentFlowQuantityReader quantities)
    : IRequestHandler<GetDocumentFlowQuery, DocumentFlowDto>
{
    /// <inheritdoc/>
    public Task<DocumentFlowDto> Handle(GetDocumentFlowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentFlowDto> HandleCoreAsync(GetDocumentFlowQuery request, CancellationToken cancellationToken)
    {
        var scope = await resolver.ResolveAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false);
        var graph = await builder.BuildAsync(request.Type, request.Id, scope, cancellationToken).ConfigureAwait(false);
        var (total, orders) = await quantities.ReadAsync(graph.Orders, cancellationToken).ConfigureAwait(false);
        return new DocumentFlowDto(new DocumentFlowAnchorDto(request.Type, request.Id), graph.Nodes, graph.Edges, total, orders);
    }
}
