// <copyright file="IDsarSubjectData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// The access of the privacy requests to the personal data of the other modules: which records a retention duty protects,
/// what an erasure anonymizes and what a portable package contains. Subject kinds without records in the ported modules
/// answer empty results.
/// </summary>
public interface IDsarSubjectData
{
    /// <summary>
    /// Finds the records of a data subject that a statutory retention duty protects.
    /// </summary>
    /// <param name="subjectType">The kind of data subject.</param>
    /// <param name="entityId">The identifier of the record of the data subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<FiscalLockReport> InspectFiscalLockAsync(string subjectType, string entityId, CancellationToken cancellationToken);

    /// <summary>
    /// Counts what an erasure would anonymize, without changing anything.
    /// </summary>
    /// <param name="subjectType">The kind of data subject.</param>
    /// <param name="entityId">The identifier of the record of the data subject.</param>
    /// <param name="fiscalLocked">Whether protected records exist, which keeps the fiscal identity of the subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows per table.</returns>
    public Task<IReadOnlyList<ErasedTable>> PreviewErasureAsync(string subjectType, string entityId, bool fiscalLocked, CancellationToken cancellationToken);

    /// <summary>
    /// Anonymizes the personal data of a data subject (without saving: the caller commits the unit of work).
    /// </summary>
    /// <param name="subjectType">The kind of data subject.</param>
    /// <param name="entityId">The identifier of the record of the data subject.</param>
    /// <param name="fiscalLocked">Whether protected records exist, which keeps the fiscal identity of the subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows anonymized per table.</returns>
    public Task<IReadOnlyList<ErasedTable>> EraseAsync(string subjectType, string entityId, bool fiscalLocked, CancellationToken cancellationToken);

    /// <summary>
    /// Collects the personal data held about a data subject.
    /// </summary>
    /// <param name="subjectType">The kind of data subject.</param>
    /// <param name="entityId">The identifier of the record of the data subject, when linked.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data per table.</returns>
    public Task<DsarSubjectExport> ExportAsync(string subjectType, string? entityId, CancellationToken cancellationToken);
}
