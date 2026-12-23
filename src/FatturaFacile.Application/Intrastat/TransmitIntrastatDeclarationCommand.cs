// <copyright file="TransmitIntrastatDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Writes the file of a validated declaration, delivers it through a channel and records the attempt. Not transactional: a failed
/// attempt is recorded although the request is refused.
/// </summary>
public sealed record TransmitIntrastatDeclarationCommand : ICommand<IntrastatTransmissionDto>
{
    /// <summary>Gets the declaration.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets what is needed to build the file.</summary>
    public IntrastatFileRequest File { get; init; } = new();

    /// <summary>Gets the transmission channel; "sandbox" when it is not sent.</summary>
    public Optional<string?> TransmissionChannel { get; init; }
}
