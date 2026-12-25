// <copyright file="CompensationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>Everything a calculator needs about one compensation: the amount, the payee facts and what was already paid in the tax year.</summary>
public sealed record CompensationInput
{
    /// <summary>Gets the regime.</summary>
    public required string Regime { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public required decimal Gross { get; init; }

    /// <summary>Gets the payment date.</summary>
    public required DateOnly PaymentDate { get; init; }

    /// <summary>Gets the tax year.</summary>
    public required int TaxYear { get; init; }

    /// <summary>Gets the birth date.</summary>
    public DateOnly? BirthDate { get; init; }

    /// <summary>Gets the Codice Fiscale.</summary>
    public string? TaxCode { get; init; }

    /// <summary>Gets the compensations already posted for the payee in the tax year.</summary>
    public decimal PriorCompanyIncome { get; init; }

    /// <summary>Gets the self-certified income from other clients in the same year.</summary>
    public decimal ThirdPartyIncome { get; init; }

    /// <summary>Gets the AVS base already charged in the tax year.</summary>
    public decimal PriorAvsBase { get; init; }

    /// <summary>Gets a value indicating whether the agent declared the continuous use of employees or third parties.</summary>
    public bool HasReducedWithholdingCertificate { get; init; }

    /// <summary>Gets the Enasarco mandate.</summary>
    public string? EnasarcoMandate { get; init; }

    /// <summary>Gets a value indicating whether FIRR accrues.</summary>
    public bool FirrEnabled { get; init; }

    /// <summary>Gets a value indicating whether the work is cultural or artistic.</summary>
    public bool CulturalSector { get; init; }

    /// <summary>Gets the activity of a foreign performer.</summary>
    public string? ActivityType { get; init; }

    /// <summary>Gets the days of the performance.</summary>
    public int PerformanceDays { get; init; } = 1;

    /// <summary>Gets the documented acquisition expenses.</summary>
    public decimal? AcquisitionExpenses { get; init; }
}
