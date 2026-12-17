// <copyright file="UpdateMpsBucketCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MasterSchedule.Buckets;

/// <summary>Edits the receipt, forecast or lock of a bucket; a null quantity gives the cell back to the calculation.</summary>
/// <param name="BucketId">The bucket.</param>
/// <param name="Field">The field.</param>
/// <param name="Value">The quantity.</param>
/// <param name="Locked">The lock state.</param>
/// <param name="Note">The audit note.</param>
/// <param name="ManagementOverride">Whether a frozen bucket may be changed.</param>
public sealed record UpdateMpsBucketCommand(Guid BucketId, string? Field, decimal? Value, bool Locked, string? Note, bool ManagementOverride)
    : ICommand<MpsCellResultDto>, ITransactionalRequest;
