// <copyright file="ReplaceCustomsCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Replaces a valid certificate with a new one that copies its goods.</summary>
public sealed record ReplaceCustomsCertificateCommand : ICommand<CustomsCertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the certificate.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets why.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the issuing authority.</summary>
    public Optional<string?> IssuingAuthority { get; init; }

    /// <summary>Gets the place of issue.</summary>
    public Optional<string?> IssuingPlace { get; init; }

    /// <summary>Gets the day of issue; today when none.</summary>
    public Optional<DateOnly?> IssuedOn { get; init; }

    /// <summary>Gets the transport details.</summary>
    public Optional<string?> TransportDetails { get; init; }

    /// <summary>Gets the remarks.</summary>
    public Optional<string?> Remarks { get; init; }
}
