// <copyright file="DossierHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>One entry of the dossier history.</summary>
public sealed record DossierHistoryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the contract.</summary>
    public Guid? ContractId { get; init; }

    /// <summary>Gets the kind of change.</summary>
    public string ChangeType { get; init; } = string.Empty;

    /// <summary>Gets the effective date.</summary>
    public DateOnly EffectiveDate { get; init; }

    /// <summary>Gets when it was recorded.</summary>
    public DateTime RecordedAt { get; init; }

    /// <summary>Gets who recorded it.</summary>
    public Guid? RecordedByUserId { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the values before, only with access to personal data.</summary>
    public JsonElement? PreviousSnapshot { get; init; }

    /// <summary>Gets the values after, only with access to personal data.</summary>
    public JsonElement? NewSnapshot { get; init; }
}
