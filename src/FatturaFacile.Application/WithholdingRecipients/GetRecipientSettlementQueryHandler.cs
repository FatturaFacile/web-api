// <copyright file="GetRecipientSettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="GetRecipientSettlementQuery"/>.</summary>
/// <param name="settlements">The settlements.</param>
/// <param name="profiles">The recipients.</param>
/// <param name="views">The responses.</param>
public sealed class GetRecipientSettlementQueryHandler(
    IRepository<RecipientSettlement> settlements,
    IRepository<RecipientProfile> profiles,
    RecipientSettlementViews views)
    : IRequestHandler<GetRecipientSettlementQuery, RecipientSettlementDto>
{
    /// <inheritdoc/>
    public Task<RecipientSettlementDto> Handle(GetRecipientSettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecipientSettlementDto> HandleCoreAsync(GetRecipientSettlementQuery request, CancellationToken cancellationToken)
    {
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw WithholdingRecipientErrors.SettlementNotFound();
        var profile = await profiles.GetByIdAsync(settlement.RecipientProfileId, cancellationToken).ConfigureAwait(false);
        return views.Present(settlement, profile);
    }
}
