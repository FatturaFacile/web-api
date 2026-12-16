// <copyright file="UpdateLeaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Changes the terms of a draft lease.</summary>
public sealed record UpdateLeaseCommand : LeaseContractFields, ICommand<LeaseContractDto>, ITransactionalRequest
{
    /// <summary>Gets the lease.</summary>
    public Guid Id { get; init; }
}
