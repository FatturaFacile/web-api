// <copyright file="SaveTaxSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Changes the cross-border settings of the company; only the values that were sent change.</summary>
public sealed record SaveTaxSettingsCommand : IRequest<TaxSettingsDto>
{
    /// <summary>Gets the fiscal country.</summary>
    public Optional<string?> FiscalCountry { get; init; }

    /// <summary>Gets the VIES registration.</summary>
    public Optional<bool?> ViesActive { get; init; }

    /// <summary>Gets the VAT identification number.</summary>
    public Optional<string?> VatIdentificationNumber { get; init; }

    /// <summary>Gets the OSS option.</summary>
    public Optional<bool?> OssVoluntaryOptIn { get; init; }

    /// <summary>Gets the IOSS registration.</summary>
    public Optional<bool?> IossRegistered { get; init; }

    /// <summary>Gets the IOSS number.</summary>
    public Optional<string?> IossNumber { get; init; }

    /// <summary>Gets the Swiss mail-order option.</summary>
    public Optional<bool?> ChMailOrderOptIn { get; init; }

    /// <summary>Gets the day of the Swiss mail-order registration.</summary>
    public Optional<DateOnly?> ChMailOrderRegisteredAt { get; init; }
}
