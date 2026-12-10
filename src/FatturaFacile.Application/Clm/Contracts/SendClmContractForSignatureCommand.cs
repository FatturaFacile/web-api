// <copyright file="SendClmContractForSignatureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Sends a draft contract for e-signature and opens its signature workflow.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="SignerName">The name of the signer.</param>
/// <param name="SignerEmail">The e-mail address of the signer.</param>
/// <param name="Jurisdiction">The signature jurisdiction ("eIDAS" or "ZertES"), or null to follow the governing law.</param>
public sealed record SendClmContractForSignatureCommand(Guid Id, string? SignerName, string? SignerEmail, string? Jurisdiction)
    : ICommand<ClmSignatureWorkflowDto>, ITransactionalRequest;
