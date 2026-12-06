// <copyright file="DeleteCreditLimitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Deletes a credit limit ("DELETE /api/v1/invoicing/receivables/credit-limits/{id}").
/// </summary>
/// <param name="Id">The limit.</param>
public sealed record DeleteCreditLimitCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
