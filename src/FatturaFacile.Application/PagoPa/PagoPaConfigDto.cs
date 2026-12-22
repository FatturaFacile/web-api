// <copyright file="PagoPaConfigDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>A PagoPA configuration; the secrets are never returned, only whether they are stored.</summary>
public sealed record PagoPaConfigDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company of the creditor.</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the fiscal code of the creditor.</summary>
    public string CreditorFiscalCode { get; init; } = string.Empty;

    /// <summary>Gets the name of the creditor.</summary>
    public string CreditorName { get; init; } = string.Empty;

    /// <summary>Gets the station of the intermediary.</summary>
    public string StationId { get; init; } = string.Empty;

    /// <summary>Gets the intermediary.</summary>
    public string IntermediaryId { get; init; } = string.Empty;

    /// <summary>Gets the application code.</summary>
    public string ApplicationCode { get; init; } = string.Empty;

    /// <summary>Gets the aux digit.</summary>
    public string AuxDigit { get; init; } = string.Empty;

    /// <summary>Gets the segregation code.</summary>
    public string? SegregationCode { get; init; }

    /// <summary>Gets the CBILL code.</summary>
    public string? CbillCode { get; init; }

    /// <summary>Gets the transport.</summary>
    public string Transport { get; init; } = string.Empty;

    /// <summary>Gets the provider.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the address of the GPD services.</summary>
    public string? GpdBaseUrl { get; init; }

    /// <summary>Gets the address of the ACA services.</summary>
    public string? AcaBaseUrl { get; init; }

    /// <summary>Gets the address of the FdR services.</summary>
    public string? FdrBaseUrl { get; init; }

    /// <summary>Gets a value indicating whether a key of the services is stored.</summary>
    public bool HasCredentials { get; init; }

    /// <summary>Gets the service of the creditor on the App IO.</summary>
    public string? AppIoServiceId { get; init; }

    /// <summary>Gets a value indicating whether a key of the App IO is stored.</summary>
    public bool HasAppIoKey { get; init; }

    /// <summary>Gets the IBAN the payments go to.</summary>
    public string? DefaultIban { get; init; }

    /// <summary>Gets the second IBAN.</summary>
    public string? SecondaryIban { get; init; }

    /// <summary>Gets the rules that split a payment.</summary>
    public IReadOnlyList<PagoPaSplitRule> SplitRules { get; init; } = [];

    /// <summary>Gets the path of the webhook of PagoPA.</summary>
    public string WebhookPath { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the configuration is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
