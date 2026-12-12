// <copyright file="UploadEffectScanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Attachments;

/// <summary>Stores the scan of one side of an effect, replacing the previous one.</summary>
public sealed record UploadEffectScanCommand : ICommand<AttachmentDto>, ITransactionalRequest
{
    /// <summary>Gets the effect.</summary>
    public Guid EffectId { get; init; }

    /// <summary>Gets the side.</summary>
    public Optional<string?> Side { get; init; }

    /// <summary>Gets the file.</summary>
    public ScanFile? Scan { get; init; }
}
