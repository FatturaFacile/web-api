// <copyright file="RunSubscriptionDunningCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Runs the dunning of the company: closes the cases of the paid invoices, announces the collection retries that are due and
/// escalates the overdue invoices along the dunning policy.
/// </summary>
public sealed record RunSubscriptionDunningCommand : ICommand<DunningRunResultDto>, ITransactionalRequest;
