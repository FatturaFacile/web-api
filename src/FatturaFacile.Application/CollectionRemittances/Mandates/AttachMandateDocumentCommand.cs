// <copyright file="AttachMandateDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Stores the signed document of a mandate.</summary>
public sealed record AttachMandateDocumentCommand : ICommand<MandateDto>, ITransactionalRequest
{
    /// <summary>Gets the mandate.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the signed document.</summary>
    public TreasuryUpload? Document { get; init; }

    /// <summary>Gets the signature day.</summary>
    public Optional<DateOnly?> SignedAt { get; init; }
}
