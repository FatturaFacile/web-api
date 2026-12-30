// <copyright file="IssueCustomsCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Issues a certificate from an invoice.</summary>
public sealed record IssueCustomsCertificateCommand : ICommand<CustomsCertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the invoice.</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> CertificateType { get; init; }

    /// <summary>Gets the declaration.</summary>
    public Optional<Guid?> DeclarationId { get; init; }

    /// <summary>Gets the number; the next of the series when none.</summary>
    public Optional<string?> CertificateNumber { get; init; }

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

    /// <summary>Gets what is stated about the invoice lines.</summary>
    public Optional<IReadOnlyList<CustomsCertificateLineInput>?> Lines { get; init; }
}
