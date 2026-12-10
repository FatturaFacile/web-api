// <copyright file="DeleteMarginPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Deletes a margin policy ("DELETE /api/v1/pricing/margin-policies/{id}").
/// </summary>
/// <param name="Id">The policy.</param>
public sealed record DeleteMarginPolicyCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
