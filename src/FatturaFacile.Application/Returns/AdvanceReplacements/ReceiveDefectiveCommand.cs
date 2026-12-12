// <copyright file="ReceiveDefectiveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Records that the defective unit of an advance replacement came back
/// ("POST /api/v1/returns/advance-replacements/{id}/receive-defective").
/// </summary>
public sealed record ReceiveDefectiveCommand : ICommand<AdvanceReplacementDto>, ITransactionalRequest
{
    /// <summary>Gets the advance replacement.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the notes (the old notes stay when none are sent).</summary>
    public Optional<string?> Notes { get; init; }
}
