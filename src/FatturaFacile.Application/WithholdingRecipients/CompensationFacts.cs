// <copyright file="CompensationFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The facts of one compensation; for a registered recipient the payee facts come from the profile instead.</summary>
public sealed record CompensationFacts
{
    /// <summary>Gets the regime of an ad-hoc simulation.</summary>
    public string? Regime { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public decimal? GrossAmount { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly? PaymentDate { get; init; }

    /// <summary>Gets the service date; the payment date when not set.</summary>
    public DateOnly? ServiceDate { get; init; }

    /// <summary>Gets the days of the performance.</summary>
    public int? PerformanceDays { get; init; }

    /// <summary>Gets the documented acquisition expenses.</summary>
    public decimal? AcquisitionExpenses { get; init; }

    /// <summary>Gets the birth date.</summary>
    public DateOnly? BirthDate { get; init; }

    /// <summary>Gets the Codice Fiscale.</summary>
    public string? TaxCode { get; init; }

    /// <summary>Gets the Enasarco mandate.</summary>
    public string? EnasarcoMandate { get; init; }

    /// <summary>Gets a value indicating whether FIRR accrues.</summary>
    public bool? FirrEnabled { get; init; }

    /// <summary>Gets a value indicating whether the work is cultural.</summary>
    public bool? IsCulturalSector { get; init; }

    /// <summary>Gets the activity of a foreign performer.</summary>
    public string? ActivityType { get; init; }

    /// <summary>Gets a value indicating whether the reduced-withholding declaration is on file.</summary>
    public bool? HasReducedCertificate { get; init; }

    /// <summary>Gets the compensations already paid by the company in the year.</summary>
    public decimal? PriorCompanyIncome { get; init; }

    /// <summary>Gets the income certified from other clients.</summary>
    public decimal? ThirdPartyIncome { get; init; }

    /// <summary>Gets the AVS base already charged.</summary>
    public decimal? PriorAvsBase { get; init; }

    /// <summary>Gets the canton.</summary>
    public string? Canton { get; init; }
}
