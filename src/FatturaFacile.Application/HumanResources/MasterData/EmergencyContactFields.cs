// <copyright file="EmergencyContactFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>The sent fields of an emergency contact.</summary>
public abstract record EmergencyContactFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the relationship.</summary>
    public Optional<string?> Relationship { get; init; }

    /// <summary>Gets the phone number.</summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>Gets the second phone number.</summary>
    public Optional<string?> AlternatePhone { get; init; }

    /// <summary>Gets the e-mail address.</summary>
    public Optional<string?> Email { get; init; }

    /// <summary>Gets the calling order.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
