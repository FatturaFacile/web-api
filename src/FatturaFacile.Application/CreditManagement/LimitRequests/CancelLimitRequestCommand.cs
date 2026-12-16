// <copyright file="CancelLimitRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Withdraws a pending credit limit request; no approval is needed.</summary>
/// <param name="Id">The request.</param>
public sealed record CancelLimitRequestCommand(Guid Id) : ICommand<LimitRequestDto>, ITransactionalRequest;
