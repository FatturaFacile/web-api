// <copyright file="UploadSdsRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Uploads a draft revision of a safety data sheet.</summary>
public sealed record UploadSdsRevisionCommand : ICommand<SdsRevisionDto>, ITransactionalRequest, IIdempotentRequest
{
    /// <inheritdoc/>
    public string? IdempotencyKey { get; init; }

    /// <summary>Gets the ProductId value.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the File value.</summary>
    public SafetySheetFile? File { get; init; }

    /// <summary>Gets the Language value.</summary>
    public Optional<string?> Language { get; init; }

    /// <summary>Gets the VersionNumber value.</summary>
    public Optional<string?> VersionNumber { get; init; }

    /// <summary>Gets the RevisionDate value.</summary>
    public Optional<DateOnly?> RevisionDate { get; init; }

    /// <summary>Gets the EffectiveDate value.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the ReachCompliant value.</summary>
    public Optional<bool?> ReachCompliant { get; init; }

    /// <summary>Gets the OpchimCompliant value.</summary>
    public Optional<bool?> OpchimCompliant { get; init; }

    /// <summary>Gets the IsExtendedSds value.</summary>
    public Optional<bool?> IsExtendedSds { get; init; }

    /// <summary>Gets the ChangeSummary value.</summary>
    public Optional<string?> ChangeSummary { get; init; }
}
