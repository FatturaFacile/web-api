// <copyright file="SavePreservationConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Saves the digital preservation configuration of the company. Credentials left out (or null) are kept; an object replaces them and an empty object clears them.</summary>
/// <param name="Jurisdiction">The regime: it, ch or both.</param>
/// <param name="Provider">The conservator.</param>
/// <param name="Credentials">The credentials of the conservator.</param>
/// <param name="PreservationOfficerName">The name of the preservation officer.</param>
/// <param name="PreservationOfficerTaxCode">The tax code of the preservation officer.</param>
/// <param name="TsaUrl">The address of the time stamp authority (https).</param>
/// <param name="TsaCredentials">The credentials of the time stamp authority.</param>
/// <param name="AutoSealFrequency">How often the batches are sealed.</param>
/// <param name="DefaultRetentionYears">The years a batch is kept by default, from 10 to 50.</param>
/// <param name="IsActive">Whether the digital preservation is active.</param>
public sealed record SavePreservationConfigurationCommand(
    string? Jurisdiction,
    string? Provider,
    IReadOnlyDictionary<string, string?>? Credentials,
    string? PreservationOfficerName,
    string? PreservationOfficerTaxCode,
    string? TsaUrl,
    IReadOnlyDictionary<string, string?>? TsaCredentials,
    string? AutoSealFrequency,
    int? DefaultRetentionYears,
    bool? IsActive) : ICommand<PreservationConfigurationDto>, ITransactionalRequest;
