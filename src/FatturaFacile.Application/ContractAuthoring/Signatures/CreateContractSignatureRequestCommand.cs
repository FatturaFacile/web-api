// <copyright file="CreateContractSignatureRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Prepares an e-signature request for a version of a contract text: the signers in order, the provider and the expiry. The
/// request starts as a draft and the audit trail records its creation.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="DocumentVersionId">The text to sign.</param>
/// <param name="Provider">The provider; "internal" when not sent.</param>
/// <param name="OrderMode">The order of the signers: sequential (when not sent) or parallel.</param>
/// <param name="ExpiresOn">The day the request expires; it must be after today.</param>
/// <param name="Signers">The signers in the order they sign, 1 to 20.</param>
public sealed record CreateContractSignatureRequestCommand(
    string Kind,
    Guid ContractId,
    Guid? DocumentVersionId,
    string? Provider,
    string? OrderMode,
    DateOnly? ExpiresOn,
    IReadOnlyList<ContractSignerInput>? Signers) : ICommand<ContractSignatureRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the kind of contract of the route: empty while only the body is bound, which carries none.</summary>
    public string Kind { get; init; } = Kind ?? string.Empty;
}
