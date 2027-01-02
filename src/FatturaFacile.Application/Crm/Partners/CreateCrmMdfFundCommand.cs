// <copyright file="CreateCrmMdfFundCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Creates the fund of a partner for a year; without an amount it accrues from the tier of the partner.</summary>
public sealed record CreateCrmMdfFundCommand : ICommand<CrmMdfFundDto>
{
    /// <summary>Gets the partner.</summary>
    public Guid? PartnerId { get; init; }

    /// <summary>Gets the year.</summary>
    public int? FiscalYear { get; init; }

    /// <summary>Gets the allocated amount.</summary>
    public decimal? AllocatedAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }
}
