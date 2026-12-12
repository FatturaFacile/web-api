// <copyright file="IScannerProfileBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// The fields shared by the create and the update of a scanner profile.
/// </summary>
public interface IScannerProfileBody
{
    /// <summary>Gets the code, unique in the company.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the vendor driver.</summary>
    public Optional<string?> VendorDriver { get; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; }

    /// <summary>Gets the intent and SDK settings.</summary>
    public Optional<JsonElement?> Config { get; }

    /// <summary>Gets the enabled symbologies.</summary>
    public Optional<IReadOnlyList<string>?> Symbologies { get; }

    /// <summary>Gets the feedback rules per signal.</summary>
    public Optional<JsonElement?> FeedbackRules { get; }

    /// <summary>Gets the keyboard wedge settings.</summary>
    public Optional<JsonElement?> Wedge { get; }

    /// <summary>Gets the offline conflict policy of the profile.</summary>
    public Optional<string?> ConflictPolicy { get; }

    /// <summary>Gets whether new devices of the driver get this profile; false when not sent on create.</summary>
    public Optional<bool?> IsDefault { get; }

    /// <summary>Gets whether the profile is usable; true when not sent on create.</summary>
    public Optional<bool?> IsActive { get; }
}
