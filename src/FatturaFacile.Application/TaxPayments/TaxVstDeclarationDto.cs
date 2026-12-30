// <copyright file="TaxVstDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A Verrechnungssteuer declaration.</summary>
public sealed record TaxVstDeclarationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ESTV form.</summary>
    public string FormCode { get; init; } = string.Empty;

    /// <summary>Gets the tax year.</summary>
    public int TaxYear { get; init; }

    /// <summary>Gets the kind of benefit.</summary>
    public string BenefitType { get; init; } = string.Empty;

    /// <summary>Gets the beneficiary.</summary>
    public string? BeneficiaryName { get; init; }

    /// <summary>Gets the country of the beneficiary.</summary>
    public string? BeneficiaryCountry { get; init; }

    /// <summary>Gets the day of the resolution.</summary>
    public DateOnly? ResolutionDate { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the gross benefit.</summary>
    public decimal GrossAmount { get; init; }

    /// <summary>Gets the rate.</summary>
    public decimal RatePercent { get; init; }

    /// <summary>Gets the tax due.</summary>
    public decimal TaxAmount { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal NetAmount { get; init; }

    /// <summary>Gets the last day to pay.</summary>
    public DateOnly PaymentDeadline { get; init; }

    /// <summary>Gets the days left while unpaid.</summary>
    public int? DaysRemaining { get; init; }

    /// <summary>Gets a value indicating whether an unpaid tax is past its deadline.</summary>
    public bool Overdue { get; init; }

    /// <summary>Gets a value indicating whether the tax was paid after the deadline.</summary>
    public bool PaidLate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the instant of the filing.</summary>
    public DateTime? DeclaredAt { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly? PaidOn { get; init; }

    /// <summary>Gets the amount paid.</summary>
    public decimal? PaidAmount { get; init; }

    /// <summary>Gets the payment reference.</summary>
    public string? PaymentReference { get; init; }

    /// <summary>Gets the fields of the form.</summary>
    public System.Text.Json.JsonElement? FormData { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
