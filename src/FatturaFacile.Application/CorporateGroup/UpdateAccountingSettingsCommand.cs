// <copyright file="UpdateAccountingSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Sets the intercompany accounts of a company; an account that is not sent keeps its value.</summary>
public sealed record UpdateAccountingSettingsCommand : ICommand<CompanyAccountingSettingDto>, ITransactionalRequest
{
    /// <summary>Gets the company.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the intercompany receivable account.</summary>
    public Optional<Guid?> IcReceivableAccountId { get; init; }

    /// <summary>Gets the intercompany payable account.</summary>
    public Optional<Guid?> IcPayableAccountId { get; init; }

    /// <summary>Gets the intercompany revenue account.</summary>
    public Optional<Guid?> IcRevenueAccountId { get; init; }

    /// <summary>Gets the intercompany expense account.</summary>
    public Optional<Guid?> IcExpenseAccountId { get; init; }

    /// <summary>Gets the output VAT account.</summary>
    public Optional<Guid?> VatPayableAccountId { get; init; }

    /// <summary>Gets the input VAT account.</summary>
    public Optional<Guid?> VatReceivableAccountId { get; init; }
}
