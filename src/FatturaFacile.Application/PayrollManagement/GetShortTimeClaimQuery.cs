// <copyright file="GetShortTimeClaimQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets a short-time work claim with its employees.</summary>
/// <param name="Id">The claim.</param>
public sealed record GetShortTimeClaimQuery(Guid Id) : IQuery<PayrollShortTimeClaimDto>;
