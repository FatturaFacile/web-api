// <copyright file="CreateContractVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Stores an edited text or the text of the counterparty as the next version of a contract; it joins the open negotiation round.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="Body">The text.</param>
/// <param name="Source">Where the text comes from: edit (when not sent) or counterparty.</param>
/// <param name="Notes">The notes, or null.</param>
public sealed record CreateContractVersionCommand(string Kind, Guid ContractId, string? Body, string? Source, string? Notes)
    : ICommand<ContractDocumentVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the kind of contract of the route: empty while only the body is bound, which carries none.</summary>
    public string Kind { get; init; } = Kind ?? string.Empty;
}
