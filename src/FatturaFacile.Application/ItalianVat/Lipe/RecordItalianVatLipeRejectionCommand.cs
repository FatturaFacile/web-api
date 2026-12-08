// <copyright file="RecordItalianVatLipeRejectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Records that the Agenzia delle Entrate rejected the file.
/// </summary>
public sealed record RecordItalianVatLipeRejectionCommand : ICommand<ItalianVatLipeDto>, ITransactionalRequest
{
    /// <summary>Gets the communication.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}
