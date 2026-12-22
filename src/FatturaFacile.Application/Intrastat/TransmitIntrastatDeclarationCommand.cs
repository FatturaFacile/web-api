// <copyright file="TransmitIntrastatDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Builds the file of a declaration that was not submitted and records the attempt to transmit it.</summary>
public sealed record TransmitIntrastatDeclarationCommand : ICommand<IntrastatTransmissionDto>, ITransactionalRequest
{
    /// <summary>Gets the declaration.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets what is needed to build the file.</summary>
    public IntrastatFileRequest File { get; init; } = new();

    /// <summary>Gets the transmission channel; "manual" when it is not sent.</summary>
    public Optional<string?> TransmissionChannel { get; init; }
}
