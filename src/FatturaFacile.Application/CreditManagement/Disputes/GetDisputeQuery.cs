// <copyright file="GetDisputeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Gets a dispute.</summary>
/// <param name="Id">The dispute.</param>
public sealed record GetDisputeQuery(Guid Id) : IQuery<DisputeDto>;
