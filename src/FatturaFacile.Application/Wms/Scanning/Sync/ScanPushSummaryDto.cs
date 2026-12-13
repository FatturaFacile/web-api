// <copyright file="ScanPushSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// The outcome of a pushed queue.
/// </summary>
/// <param name="Processed">The applied events.</param>
/// <param name="Duplicates">The replays.</param>
/// <param name="Conflicts">The refused events.</param>
/// <param name="AutoResolved">The ones a policy closed.</param>
/// <param name="Results">One entry per event, in the order applied.</param>
public sealed record ScanPushSummaryDto(int Processed, int Duplicates, int Conflicts, int AutoResolved, IReadOnlyList<ScanSubmitResultDto> Results);
