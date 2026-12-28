// <copyright file="CreateTaxVstDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Declares a taxable benefit: computes the tax and the payment deadline.</summary>
public sealed record CreateTaxVstDeclarationCommand : ICommand<TaxVstDeclarationDto>, ITransactionalRequest
{
    /// <summary>Gets the ESTV form.</summary>
    public string? FormCode { get; init; }

    /// <summary>Gets the tax year; the year of the due date when absent.</summary>
    public int? TaxYear { get; init; }

    /// <summary>Gets the kind of benefit; dividend when absent.</summary>
    public string? BenefitType { get; init; }

    /// <summary>Gets the beneficiary.</summary>
    public string? BeneficiaryName { get; init; }

    /// <summary>Gets the country of the beneficiary.</summary>
    public string? BeneficiaryCountry { get; init; }

    /// <summary>Gets the day of the resolution.</summary>
    public DateOnly? ResolutionDate { get; init; }

    /// <summary>Gets the due date of the benefit.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the gross benefit.</summary>
    public decimal? GrossAmount { get; init; }

    /// <summary>Gets the fields of the form as JSON text.</summary>
    public string? FormData { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
