// <copyright file="VerifyDocumentSignatureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Checks a signature against the current file of its document.</summary>
/// <param name="Id">The signature.</param>
public sealed record VerifyDocumentSignatureCommand(Guid Id) : ICommand<DocumentSignatureVerificationDto>, ITransactionalRequest;
