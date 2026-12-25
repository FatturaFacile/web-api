// <copyright file="RecipientThresholdsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients.Calculation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The progress of a recipient in a year.</summary>
/// <param name="Year">The year.</param>
/// <param name="Thresholds">The progress against each limit.</param>
public sealed record RecipientThresholdsDto(int Year, IReadOnlyList<CompensationThreshold> Thresholds);
