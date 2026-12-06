// <copyright file="DeleteDiscountPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Deletes a discount policy and its rules ("DELETE /api/v1/sales/discount-policies/{id}"); reserved to the sales managers.
/// </summary>
/// <param name="Id">The policy identifier.</param>
public sealed record DeleteDiscountPolicyCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
