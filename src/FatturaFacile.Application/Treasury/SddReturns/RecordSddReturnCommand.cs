// <copyright file="RecordSddReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>Records one returned direct debit from an unpaid notice of the bank.</summary>
public sealed record RecordSddReturnCommand : ICommand<SddReturnEventDto>, ITransactionalRequest
{
    /// <summary>Gets the debit that came back.</summary>
    public Guid? CollectionItemId { get; init; }

    /// <summary>Gets the reason code, such as "AC04".</summary>
    public string? ReasonCode { get; init; }

    /// <summary>Gets the description of the bank.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the fee of the bank.</summary>
    public decimal? BankFee { get; init; }

    /// <summary>Gets the value date, today by default.</summary>
    public DateOnly? ValueDate { get; init; }
}
