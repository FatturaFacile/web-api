// <copyright file="ResidencePermitFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>The sent fields of a residence permit.</summary>
public abstract record ResidencePermitFields
{
    /// <summary>Gets the kind of permit.</summary>
    public Optional<string?> PermitType { get; init; }

    /// <summary>Gets the permit number.</summary>
    public Optional<string?> PermitNumber { get; init; }

    /// <summary>Gets the day of issue.</summary>
    public Optional<DateOnly?> IssuedOn { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ExpiresOn { get; init; }

    /// <summary>Gets a value indicating whether the renewal was requested.</summary>
    public Optional<bool?> RenewalRequested { get; init; }

    /// <summary>Gets the day the renewal was requested.</summary>
    public Optional<DateOnly?> RenewalRequestedOn { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
