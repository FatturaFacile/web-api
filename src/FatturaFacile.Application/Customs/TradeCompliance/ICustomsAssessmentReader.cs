// <copyright file="ICustomsAssessmentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Reads the archived assessment decisions of the company.</summary>
public interface ICustomsAssessmentReader
{
    /// <summary>The document type of an export assessment decision.</summary>
    public const string ExportDocumentType = CustomsAssessmentDocumentTypes.Export;

    /// <summary>Lists the decisions that belong to a declaration.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decisions.</returns>
    public Task<IReadOnlyList<CustomsAssessmentSummaryDto>> ListAsync(CancellationToken cancellationToken);
}
