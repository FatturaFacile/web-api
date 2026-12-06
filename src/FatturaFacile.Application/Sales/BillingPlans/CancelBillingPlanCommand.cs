// <copyright file="CancelBillingPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Cancels a billing plan: its pending items are cancelled, the invoiced ones stay (they are corrected with credit notes).
/// </summary>
/// <param name="Id">The billing plan identifier.</param>
public sealed record CancelBillingPlanCommand(Guid Id) : ICommand<BillingPlanDto>, ITransactionalRequest;
