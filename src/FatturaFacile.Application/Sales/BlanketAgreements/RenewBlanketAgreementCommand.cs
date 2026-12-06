// <copyright file="RenewBlanketAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Renews a blanket agreement: a new draft with the same lines and prices, a fresh balance and a validity period of the same
/// length starting the day after the old one ends ("POST /api/v1/blanket-agreements/{id}/renew").
/// </summary>
/// <param name="Id">The agreement to renew.</param>
public sealed record RenewBlanketAgreementCommand(Guid Id) : ICommand<BlanketAgreementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the first day of validity of the renewal, when it is not the day after the old one ends.
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day of validity of the renewal (not before its first day).
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; init; }
}
