// <copyright file="UpdateContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Changes a draft contract; the fields that are not sent keep their value.</summary>
public sealed record UpdateContractCommand : ContractFields, ICommand<ContractDto>, ITransactionalRequest
{
    /// <summary>Gets the contract.</summary>
    public Guid Id { get; init; }
}
