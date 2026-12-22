// <copyright file="SubmitIntrastatDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Records that a validated declaration was submitted to the customs agency, which locks it.</summary>
public sealed record SubmitIntrastatDeclarationCommand : ICommand<IntrastatDeclarationDto>, ITransactionalRequest
{
    /// <summary>Gets the declaration.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the protocol number the customs agency gave.</summary>
    public Optional<string?> ProtocolNumber { get; init; }

    /// <summary>Gets when the declaration was submitted; the current time when it is not sent.</summary>
    public Optional<DateTime?> SubmittedAt { get; init; }
}
