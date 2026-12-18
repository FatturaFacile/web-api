// <copyright file="RevokeDelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Revokes a delegation; revoking a revoked delegation changes nothing.</summary>
/// <param name="Id">The delegation.</param>
public sealed record RevokeDelegationCommand(Guid Id) : ICommand<LmDelegationDto>, ITransactionalRequest;
