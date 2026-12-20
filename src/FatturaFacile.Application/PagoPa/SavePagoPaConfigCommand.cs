// <copyright file="SavePagoPaConfigCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Creates a PagoPA configuration, or changes one: a field that is not sent keeps its value, and a secret that is sent as
/// <see langword="null"/> is erased.
/// </summary>
public sealed record SavePagoPaConfigCommand : ICommand<PagoPaConfigDto>, ITransactionalRequest
{
    /// <summary>Gets the configuration to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the company of the creditor.</summary>
    public Optional<Guid?> CompanyId { get; init; }

    /// <summary>Gets the fiscal code of the creditor; required to create a configuration.</summary>
    public Optional<string?> CreditorFiscalCode { get; init; }

    /// <summary>Gets the name of the creditor; required to create a configuration.</summary>
    public Optional<string?> CreditorName { get; init; }

    /// <summary>Gets the station of the intermediary; required to create a configuration.</summary>
    public Optional<string?> StationId { get; init; }

    /// <summary>Gets the intermediary; required to create a configuration.</summary>
    public Optional<string?> IntermediaryId { get; init; }

    /// <summary>Gets the application code.</summary>
    public Optional<string?> ApplicationCode { get; init; }

    /// <summary>Gets the aux digit; required to create a configuration.</summary>
    public Optional<string?> AuxDigit { get; init; }

    /// <summary>Gets the segregation code.</summary>
    public Optional<string?> SegregationCode { get; init; }

    /// <summary>Gets the CBILL code.</summary>
    public Optional<string?> CbillCode { get; init; }

    /// <summary>Gets the transport.</summary>
    public Optional<string?> Transport { get; init; }

    /// <summary>Gets the provider.</summary>
    public Optional<string?> Provider { get; init; }

    /// <summary>Gets the address of the GPD services.</summary>
    public Optional<string?> GpdBaseUrl { get; init; }

    /// <summary>Gets the address of the ACA services.</summary>
    public Optional<string?> AcaBaseUrl { get; init; }

    /// <summary>Gets the address of the FdR services.</summary>
    public Optional<string?> FdrBaseUrl { get; init; }

    /// <summary>Gets the key of the services.</summary>
    public Optional<string?> ApiKey { get; init; }

    /// <summary>Gets the client certificate.</summary>
    public Optional<string?> MtlsCertificatePem { get; init; }

    /// <summary>Gets the private key of the client certificate.</summary>
    public Optional<string?> MtlsPrivateKeyPem { get; init; }

    /// <summary>Gets the service of the creditor on the App IO.</summary>
    public Optional<string?> AppIoServiceId { get; init; }

    /// <summary>Gets the key of the service on the App IO.</summary>
    public Optional<string?> AppIoApiKey { get; init; }

    /// <summary>Gets the IBAN the payments go to.</summary>
    public Optional<string?> DefaultIban { get; init; }

    /// <summary>Gets the second IBAN.</summary>
    public Optional<string?> SecondaryIban { get; init; }

    /// <summary>Gets the rules that split a payment.</summary>
    public Optional<IReadOnlyList<PagoPaSplitInput>?> SplitRules { get; init; }

    /// <summary>Gets the secret that signs the calls of PagoPA.</summary>
    public Optional<string?> WebhookSecret { get; init; }

    /// <summary>Gets a value indicating whether the configuration is in use.</summary>
    public Optional<bool?> IsActive { get; init; }
}
