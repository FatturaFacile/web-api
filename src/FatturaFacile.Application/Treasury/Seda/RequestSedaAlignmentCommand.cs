// <copyright file="RequestSedaAlignmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Creates the SEDA request of a mandate.</summary>
public sealed record RequestSedaAlignmentCommand : ICommand<SedaMessageDto>, ITransactionalRequest
{
    /// <summary>Gets the mandate.</summary>
    public Guid MandateId { get; init; }

    /// <summary>Gets activation, modification or cancellation.</summary>
    public Optional<string?> Type { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
