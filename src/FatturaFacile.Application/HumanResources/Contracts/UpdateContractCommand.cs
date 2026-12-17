// <copyright file="UpdateContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Changes the descriptive data of the active contract.</summary>
public sealed record UpdateContractCommand : ContractNoticeFields, ICommand<EmploymentContractDto>, ITransactionalRequest
{
    /// <summary>Gets the contract.</summary>
    public Guid Id { get; init; }
}
