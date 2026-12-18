// <copyright file="PreviewTimeAndMaterialsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Previews the lines a time and materials draft up to a date would carry, without creating anything.</summary>
public sealed record PreviewTimeAndMaterialsQuery : IQuery<TimeAndMaterialsPreviewDto>
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the last day billed (Y-m-d); today when not sent.</summary>
    public string? UpToDate { get; init; }
}
