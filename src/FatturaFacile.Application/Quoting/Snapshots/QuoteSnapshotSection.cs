// <copyright file="QuoteSnapshotSection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// A section of a quote as frozen in a snapshot.
/// </summary>
/// <param name="Id">The section.</param>
/// <param name="OriginId">The section of the first revision it descends from.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="PageBreakBefore">Whether the section starts a new page.</param>
/// <param name="DiscountPercent">The discount of the section in percent.</param>
public sealed record QuoteSnapshotSection(Guid Id, Guid OriginId, string Title, string? Description, bool PageBreakBefore, decimal DiscountPercent);
