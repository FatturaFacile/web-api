// <copyright file="CancelLeaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Cancels a draft lease.</summary>
/// <param name="Id">The lease.</param>
/// <param name="Reason">The reason.</param>
public sealed record CancelLeaseCommand(Guid Id, Optional<string?> Reason) : ICommand<LeaseContractDto>, ITransactionalRequest;
