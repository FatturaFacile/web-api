// <copyright file="AttachInspectionEvidenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Evidence;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Uploads the photo or document of a photo or document parameter.</summary>
public sealed record AttachInspectionEvidenceCommand : ICommand<InspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the inspection.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the parameter.</summary>
    public Optional<Guid?> ParameterId { get; init; }

    /// <summary>Gets the sample, the first one when not sent.</summary>
    public Optional<int?> SampleIndex { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }

    /// <summary>Gets the file.</summary>
    public EvidenceFile? File { get; init; }
}
