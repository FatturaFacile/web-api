// <copyright file="SignClmContractPrimaryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Records the primary electronic signature of a contract that is waiting for it.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="SignerName">The name of the signer; the one of the workflow when absent.</param>
public sealed record SignClmContractPrimaryCommand(Guid Id, string? SignerName) : ICommand<ClmSignatureWorkflowDto>, ITransactionalRequest;
