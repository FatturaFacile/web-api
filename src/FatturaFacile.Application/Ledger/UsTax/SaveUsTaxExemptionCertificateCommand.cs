// <copyright file="SaveUsTaxExemptionCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Creates an exemption certificate (Laravel "UsTaxExemptionCertificateController@store") or updates the supplied fields of one
/// ("update"); the customer and the state of a certificate never change.
/// </summary>
/// <param name="Id">The certificate to update, or <see langword="null"/> to create one.</param>
public sealed record SaveUsTaxExemptionCertificateCommand(Guid? Id = null) : ICommand<UsTaxExemptionCertificateDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer (required on creation, must exist in the tenant).
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the two letter state code (creation only).
    /// </summary>
    public Optional<string?> State { get; init; }

    /// <summary>
    /// Gets the jurisdiction the certificate is limited to; <see langword="null"/> covers the whole state.
    /// </summary>
    public Optional<Guid?> JurisdictionId { get; init; }

    /// <summary>
    /// Gets the number of the certificate (required on creation, at most 60 characters).
    /// </summary>
    public Optional<string?> CertificateNumber { get; init; }

    /// <summary>
    /// Gets the reason of the exemption; "resale" when it is not sent on creation.
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the day the certificate was issued (required on creation).
    /// </summary>
    public Optional<DateOnly?> IssuedOn { get; init; }

    /// <summary>
    /// Gets the day the certificate expires; <see langword="null"/> when it does not.
    /// </summary>
    public Optional<DateOnly?> ExpiresOn { get; init; }

    /// <summary>
    /// Gets a value indicating whether the certificate can be used; <see langword="true"/> when it is not sent on creation.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the notes (at most 255 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
