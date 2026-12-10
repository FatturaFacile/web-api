// <copyright file="DeleteContractClauseFallbackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Removes a fallback wording of a clause (a soft delete).
/// </summary>
/// <param name="Id">The clause.</param>
/// <param name="FallbackId">The fallback.</param>
public sealed record DeleteContractClauseFallbackCommand(Guid Id, Guid FallbackId) : ICommand<Unit>, ITransactionalRequest;
