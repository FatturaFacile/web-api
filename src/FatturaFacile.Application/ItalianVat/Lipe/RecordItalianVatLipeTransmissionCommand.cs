// <copyright file="RecordItalianVatLipeTransmissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Records the receipt of the Agenzia delle Entrate.
/// </summary>
public sealed record RecordItalianVatLipeTransmissionCommand : ICommand<ItalianVatLipeDto>, ITransactionalRequest
{
    /// <summary>Gets the communication.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the protocol of the receipt.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets when the file was transmitted (UTC); now when missing.</summary>
    public DateTime? TransmittedAt { get; init; }
}
