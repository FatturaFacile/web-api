// <copyright file="SignClmContractDoubleArt1341Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Records the distinct second signature that specifically approves the onerous clauses (Articles 1341 and 1342 of the Italian
/// Civil Code) and activates the contract.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="AcknowledgedClauseIds">The clauses the signer approved; every onerous clause of the contract must be there.</param>
/// <param name="AcknowledgmentConfirmed">Whether the signer confirmed the approval in writing.</param>
/// <param name="AcknowledgmentText">The text the signer approved; the standard wording when absent.</param>
/// <param name="SignerName">The name of the signer; the one of the workflow when absent.</param>
public sealed record SignClmContractDoubleArt1341Command(
    Guid Id,
    IReadOnlyList<Guid>? AcknowledgedClauseIds,
    bool? AcknowledgmentConfirmed,
    string? AcknowledgmentText,
    string? SignerName) : ICommand<ClmSignatureWorkflowDto>, ITransactionalRequest;
