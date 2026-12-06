// <copyright file="DeleteSupplierCostRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Deletes a supplier cost rule ("DELETE /api/v1/purchases/cost-rules/{id}"); the documents already received keep their
/// account.
/// </summary>
/// <param name="Id">The rule identifier.</param>
public sealed record DeleteSupplierCostRuleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
