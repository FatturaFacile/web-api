// <copyright file="UpdateScannerProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Changes a scanner profile ("PUT /api/v1/wms/scanner-profiles/{id}"): only the fields that are sent change.
/// </summary>
/// <param name="ScannerProfileId">The profile.</param>
public sealed record UpdateScannerProfileCommand(Guid ScannerProfileId) : ICommand<ScannerProfileDto>, ITransactionalRequest, IScannerProfileBody
{
    /// <inheritdoc />
    public Optional<string?> Code { get; init; }

    /// <inheritdoc />
    public Optional<string?> Name { get; init; }

    /// <inheritdoc />
    public Optional<string?> VendorDriver { get; init; }

    /// <inheritdoc />
    public Optional<string?> Description { get; init; }

    /// <inheritdoc />
    public Optional<JsonElement?> Config { get; init; }

    /// <inheritdoc />
    public Optional<IReadOnlyList<string>?> Symbologies { get; init; }

    /// <inheritdoc />
    public Optional<JsonElement?> FeedbackRules { get; init; }

    /// <inheritdoc />
    public Optional<JsonElement?> Wedge { get; init; }

    /// <inheritdoc />
    public Optional<string?> ConflictPolicy { get; init; }

    /// <inheritdoc />
    public Optional<bool?> IsDefault { get; init; }

    /// <inheritdoc />
    public Optional<bool?> IsActive { get; init; }
}
