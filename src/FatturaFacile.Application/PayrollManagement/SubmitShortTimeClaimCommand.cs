// <copyright file="SubmitShortTimeClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Submits a short-time work claim to the authority.</summary>
/// <param name="Id">The claim.</param>
public sealed record SubmitShortTimeClaimCommand(Guid Id) : ICommand<PayrollShortTimeClaimDto>, ITransactionalRequest;
