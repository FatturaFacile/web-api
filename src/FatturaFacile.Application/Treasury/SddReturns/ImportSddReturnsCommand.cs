// <copyright file="ImportSddReturnsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>Reads a pain.002 report and records every rejected direct debit.</summary>
public sealed record ImportSddReturnsCommand : ICommand<SddReturnImportDto>, ITransactionalRequest
{
    /// <summary>Gets the report.</summary>
    public TreasuryUpload? File { get; init; }

    /// <summary>Gets the fee of the bank, applied to every return of the file.</summary>
    public decimal? BankFee { get; init; }

    /// <summary>Gets the value date, today by default.</summary>
    public DateOnly? ValueDate { get; init; }
}
