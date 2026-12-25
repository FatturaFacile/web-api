// <copyright file="RecipientSettlementViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Builds the responses of the settlements.</summary>
/// <param name="mapper">The mapper.</param>
public sealed class RecipientSettlementViews(IMapper mapper)
{
    /// <summary>Maps a settlement with the name of its recipient.</summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="profile">The recipient, when it still exists.</param>
    /// <returns>The response.</returns>
    public RecipientSettlementDto Present(RecipientSettlement settlement, RecipientProfile? profile) =>
        mapper.Map<RecipientSettlementDto>(settlement) with { RecipientName = profile?.DisplayName };
}
