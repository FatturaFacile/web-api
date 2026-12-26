// <copyright file="MergePreviewPartnerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>One partner of the merge wizard.</summary>
/// <param name="Partner">The summary.</param>
/// <param name="Fields">The mergeable fields, bank accounts masked.</param>
/// <param name="LinkedDocuments">The linked documents.</param>
/// <param name="References">Rows per table column.</param>
public sealed record MergePreviewPartnerDto(
    PartnerSummaryDto Partner,
    IReadOnlyDictionary<string, string?> Fields,
    LinkedDocumentsDto LinkedDocuments,
    IReadOnlyDictionary<string, int> References);
