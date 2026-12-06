// <copyright file="RevokeDelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Delegations;

/// <summary>
/// Revokes an access delegation.
/// </summary>
/// <param name="Id">The delegation identifier.</param>
public sealed record RevokeDelegationCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
