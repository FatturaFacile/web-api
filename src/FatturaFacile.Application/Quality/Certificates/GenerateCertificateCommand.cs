// <copyright file="GenerateCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>Generates the certificate of a released inspection.</summary>
public sealed record GenerateCertificateCommand : ICommand<CertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the inspection.</summary>
    public required Guid InspectionId { get; init; }

    /// <summary>Gets the EN 10204 type, 3.1 when not sent.</summary>
    public Optional<string?> CertificateType { get; init; }

    /// <summary>Gets the language.</summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>Gets the delivery note.</summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }
}
