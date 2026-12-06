// <copyright file="GetRfqQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="GetRfqQuery"/>.
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
public sealed class GetRfqQueryHandler(RfqWorkspace workspace) : IRequestHandler<GetRfqQuery, RfqDto>
{
    /// <inheritdoc/>
    public Task<RfqDto> Handle(GetRfqQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqDto> HandleCoreAsync(GetRfqQuery request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await workspace.PresentAsync(rfq, RfqInclude.Detail, cancellationToken).ConfigureAwait(false);
    }
}
