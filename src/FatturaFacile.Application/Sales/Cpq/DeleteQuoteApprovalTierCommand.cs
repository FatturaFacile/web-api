// <copyright file="DeleteQuoteApprovalTierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Deletes an approval tier (soft delete).
/// </summary>
/// <param name="Id">The tier.</param>
public sealed record DeleteQuoteApprovalTierCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
