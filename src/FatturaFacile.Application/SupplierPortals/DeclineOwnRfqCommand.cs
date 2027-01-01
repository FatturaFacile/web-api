// <copyright file="DeclineOwnRfqCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The signed-in supplier will not bid.</summary>
/// <param name="Token">The session token.</param>
/// <param name="RfqId">The request.</param>
/// <param name="Reason">Why.</param>
/// <param name="Client">The caller.</param>
public sealed record DeclineOwnRfqCommand(string? Token, Guid RfqId, string? Reason, SupplierPortalClient? Client) : ICommand<bool>, ITransactionalRequest;
