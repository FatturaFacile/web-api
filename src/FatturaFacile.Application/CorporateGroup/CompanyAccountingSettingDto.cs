// <copyright file="CompanyAccountingSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The accounts a company uses for intercompany operations.</summary>
public sealed record CompanyAccountingSettingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the intercompany receivable account.</summary>
    public Guid? IcReceivableAccountId { get; init; }

    /// <summary>Gets the intercompany payable account.</summary>
    public Guid? IcPayableAccountId { get; init; }

    /// <summary>Gets the intercompany revenue account.</summary>
    public Guid? IcRevenueAccountId { get; init; }

    /// <summary>Gets the intercompany expense account.</summary>
    public Guid? IcExpenseAccountId { get; init; }

    /// <summary>Gets the output VAT account.</summary>
    public Guid? VatPayableAccountId { get; init; }

    /// <summary>Gets the input VAT account.</summary>
    public Guid? VatReceivableAccountId { get; init; }
}
