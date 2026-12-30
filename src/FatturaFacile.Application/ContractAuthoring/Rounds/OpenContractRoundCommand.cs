// <copyright file="OpenContractRoundCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Rounds;

/// <summary>
/// Opens the next negotiation round of a contract; the previous round must be closed.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="Summary">The opening summary, or null.</param>
public sealed record OpenContractRoundCommand(string Kind, Guid ContractId, string? Summary) : ICommand<ContractRoundDto>, ITransactionalRequest
{
    /// <summary>Gets the kind of contract of the route: empty while only the body is bound, which carries none.</summary>
    public string Kind { get; init; } = Kind ?? string.Empty;
}
