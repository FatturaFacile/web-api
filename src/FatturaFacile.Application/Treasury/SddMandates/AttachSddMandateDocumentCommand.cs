// <copyright file="AttachSddMandateDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Attaches the signed mandate document.</summary>
public sealed record AttachSddMandateDocumentCommand : ICommand<SddMandateDto>, ITransactionalRequest
{
    /// <summary>Gets the mandate.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the file.</summary>
    public TreasuryUpload? Document { get; init; }
}
