// <copyright file="DockCertificateMilestoneDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A certified milestone.</summary>
/// <param name="Milestone">The milestone.</param>
/// <param name="OccurredAt">The occurred at.</param>
/// <param name="Hash">The hash.</param>
public sealed record DockCertificateMilestoneDto(
    string Milestone, DateTime OccurredAt, string Hash);
