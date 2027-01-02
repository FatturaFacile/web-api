// <copyright file="DeleteCrmPricingRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Deletes a pricing rule.</summary>
/// <param name="Id">The record.</param>
public sealed record DeleteCrmPricingRuleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
