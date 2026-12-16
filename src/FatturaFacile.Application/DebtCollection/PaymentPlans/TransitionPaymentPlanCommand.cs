// <copyright file="TransitionPaymentPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Closes an active payment plan as completed, defaulted or cancelled.</summary>
/// <param name="Id">The plan.</param>
/// <param name="Status">The status the plan moves to: completed, defaulted or cancelled.</param>
public sealed record TransitionPaymentPlanCommand(Guid Id, string Status) : ICommand<PaymentPlanDto>, ITransactionalRequest;
