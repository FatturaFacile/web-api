// <copyright file="OcrInboundEmailResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>What became of the attachments of an inbound e-mail.</summary>
/// <param name="Accepted">The number of jobs that were created.</param>
/// <param name="JobIds">The jobs.</param>
/// <param name="Skipped">The attachments that were not turned into jobs.</param>
public sealed record OcrInboundEmailResultDto(int Accepted, IReadOnlyList<Guid> JobIds, IReadOnlyList<OcrInboundSkippedDto> Skipped);
