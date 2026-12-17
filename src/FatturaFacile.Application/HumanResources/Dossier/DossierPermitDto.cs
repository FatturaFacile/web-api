// <copyright file="DossierPermitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>The work permit as shown in a dossier.</summary>
public sealed record DossierPermitDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type.</summary>
    public string PermitType { get; init; } = string.Empty;

    /// <summary>Gets the canton.</summary>
    public string? IssuingCanton { get; init; }

    /// <summary>Gets the expiry date.</summary>
    public DateOnly? PermitExpiryDate { get; init; }

    /// <summary>Gets the cross-border regime.</summary>
    public string CrossBorderRegime { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the weekly return is confirmed.</summary>
    public bool WeeklyReturnConfirmed { get; init; }

    /// <summary>Gets the share of remote work of the year.</summary>
    public decimal TeleworkPercentageYtd { get; init; }

    /// <summary>Gets the alert level.</summary>
    public string TeleworkAlertLevel { get; init; } = string.Empty;
}
