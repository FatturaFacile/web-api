// <copyright file="CreateRegisterContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Creates a contract of the register: a supplier contract (a framework agreement) with its renewal and notice terms. A customer
/// contract is a service contract of service management, which is not ported, so it answers 404.
/// </summary>
public sealed record CreateRegisterContractCommand : RegisterContractTerms, ICommand<RegisterContractDto>, ITransactionalRequest
{
    /// <summary>Gets the kind of contract: customer or supplier.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the supplier on the other side.</summary>
    public Optional<Guid?> CounterpartyId { get; init; }

    /// <summary>Gets the number, unique in the company.</summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day; required for a supplier contract.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the committed value (0 when absent).</summary>
    public Optional<decimal?> ContractValue { get; init; }

    /// <summary>Gets the currency (three characters); a supplier contract does not keep it in the register.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the status: draft or active (active when absent).</summary>
    public Optional<string?> Status { get; init; }
}
