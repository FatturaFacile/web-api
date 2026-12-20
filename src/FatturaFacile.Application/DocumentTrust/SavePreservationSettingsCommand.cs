// <copyright file="SavePreservationSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Saves the settings of the preservation archive. A field that is absent stays as it is; retention_years replaces the years of every class
/// (a null clears them) and a class whose value is <see langword="null"/> was not a whole number.
/// </summary>
public sealed record SavePreservationSettingsCommand : ICommand<PreservationSettingsDto>, ITransactionalRequest
{
    /// <summary>Gets the years each class is kept; a <see langword="null"/> year was not a whole number.</summary>
    public Optional<IReadOnlyDictionary<string, int?>?> RetentionYears { get; init; }

    /// <summary>Gets a value indicating whether the accountant confirmed the years.</summary>
    public Optional<bool?> ConfirmedByAccountant { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the time stamp authority.</summary>
    public Optional<PreservationTimestampInput?> Timestamp { get; init; }
}
