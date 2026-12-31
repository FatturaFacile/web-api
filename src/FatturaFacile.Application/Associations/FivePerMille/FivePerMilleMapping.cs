// <copyright file="FivePerMilleMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Maps the allocations of the 5x1000.</summary>
public static class FivePerMilleMapping
{
    /// <summary>Maps an allocation.</summary>
    /// <param name="row">The allocation.</param>
    /// <returns>The view.</returns>
    public static FivePerMilleAllocationDto ToDto(AssociationFivePerMilleAllocation row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new FivePerMilleAllocationDto(row.Id, row.ReferenceYear, row.ReceivedOn, row.Amount, row.PaymentMethod, row.Notes, row.JournalEntryId, row.CreatedAt);
    }
}
