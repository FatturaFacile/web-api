// <copyright file="SaveEbillBillerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Creates a biller profile, or changes one: a field that is not sent keeps its value, and a secret that is sent as <see langword="null"/>
/// is erased.
/// </summary>
public sealed record SaveEbillBillerCommand : ICommand<EbillBillerDto>, ITransactionalRequest
{
    /// <summary>Gets the biller profile to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the company the biller issues the invoices for.</summary>
    public Optional<Guid?> CompanyId { get; init; }

    /// <summary>Gets the Biller ID at the network; required to create a profile.</summary>
    public Optional<string?> BillerId { get; init; }

    /// <summary>Gets the name of the biller; required to create a profile.</summary>
    public Optional<string?> BillerName { get; init; }

    /// <summary>Gets the UID of the biller.</summary>
    public Optional<string?> UidChe { get; init; }

    /// <summary>Gets the VAT number of the biller.</summary>
    public Optional<string?> VatNumberChe { get; init; }

    /// <summary>Gets the network.</summary>
    public Optional<string?> NetworkPartner { get; init; }

    /// <summary>Gets the provider.</summary>
    public Optional<string?> Provider { get; init; }

    /// <summary>Gets the address of the API of the provider.</summary>
    public Optional<string?> ApiBaseUrl { get; init; }

    /// <summary>Gets the client identifier at the provider.</summary>
    public Optional<string?> ClientId { get; init; }

    /// <summary>Gets the client secret.</summary>
    public Optional<string?> ClientSecret { get; init; }

    /// <summary>Gets the signing certificate.</summary>
    public Optional<string?> SigningCertificatePem { get; init; }

    /// <summary>Gets the private key.</summary>
    public Optional<string?> PrivateKeyPem { get; init; }

    /// <summary>Gets the IBAN invoices are paid to.</summary>
    public Optional<string?> DefaultIban { get; init; }

    /// <summary>Gets the QR-IBAN of the QR-bills.</summary>
    public Optional<string?> DefaultQrIban { get; init; }

    /// <summary>Gets a value indicating whether standing approvals are enabled.</summary>
    public Optional<bool?> StandingApprovalEnabled { get; init; }

    /// <summary>Gets the fallback channel.</summary>
    public Optional<string?> FallbackChannel { get; init; }

    /// <summary>Gets the hours before the fallback channel is used.</summary>
    public Optional<int?> FallbackDelayHours { get; init; }

    /// <summary>Gets a value indicating whether the courtesy PDF goes with the eBill.</summary>
    public Optional<bool?> AttachCourtesyPdf { get; init; }

    /// <summary>Gets the secret that signs the calls of the network.</summary>
    public Optional<string?> WebhookSecret { get; init; }

    /// <summary>Gets a value indicating whether the biller is in use.</summary>
    public Optional<bool?> Active { get; init; }
}
