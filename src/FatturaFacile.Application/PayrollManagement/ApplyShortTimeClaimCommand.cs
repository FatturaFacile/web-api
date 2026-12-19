// <copyright file="ApplyShortTimeClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Applies the compensation of a claim to the payroll inputs of its month, one input for every employee with a compensation.</summary>
/// <param name="Id">The claim.</param>
public sealed record ApplyShortTimeClaimCommand(Guid Id) : ICommand<PayrollShortTimeClaimDto>, ITransactionalRequest;
