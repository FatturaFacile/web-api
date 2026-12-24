// <copyright file="TaxPaymentCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A codice tributo with its compilation rules.</summary>
public sealed record TaxPaymentCodeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the section.</summary>
    public string Section { get; init; } = string.Empty;

    /// <summary>Gets the tax group.</summary>
    public string TaxGroup { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the description.</summary>
    public string TranslationKey { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the instalment or region is mandatory.</summary>
    public bool RequiresRateazione { get; init; }

    /// <summary>Gets a value indicating whether the month is mandatory.</summary>
    public bool RequiresMese { get; init; }

    /// <summary>Gets a value indicating whether the year is mandatory.</summary>
    public bool RequiresAnno { get; init; }

    /// <summary>Gets a value indicating whether the office code is mandatory.</summary>
    public bool RequiresCodiceEnte { get; init; }

    /// <summary>Gets a value indicating whether the registration number is mandatory.</summary>
    public bool RequiresMatricola { get; init; }

    /// <summary>Gets a value indicating whether the code can be paid.</summary>
    public bool AllowedDebit { get; init; }

    /// <summary>Gets a value indicating whether the code can be offset.</summary>
    public bool AllowedCredit { get; init; }

    /// <summary>Gets the penalty code.</summary>
    public string? PenaltyTaxCode { get; init; }

    /// <summary>Gets the interest code.</summary>
    public string? InterestTaxCode { get; init; }

    /// <summary>Gets a value indicating whether the code is a ravvedimento code.</summary>
    public bool IsRavvedimentoCode { get; init; }
}
