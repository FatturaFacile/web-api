// <copyright file="GetPrivacyDataMapQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Privacy;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.DataMap;

/// <summary>
/// Handles <see cref="GetPrivacyDataMapQuery"/> (Laravel "PersonalDataMapService::build").
/// </summary>
/// <param name="tables">The personal data tables.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPrivacyDataMapQueryHandler(PersonalDataTables tables, IDateTimeProvider clock)
    : IRequestHandler<GetPrivacyDataMapQuery, PrivacyDataMapDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataMapDto> Handle(GetPrivacyDataMapQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyDataMapDto> HandleCoreAsync(GetPrivacyDataMapQuery request, CancellationToken cancellationToken)
    {
        List<PrivacyDataMapTableDto> rows = [];
        foreach (var entry in PersonalDataRegistry.Entries)
        {
            rows.Add(new PrivacyDataMapTableDto(
                entry.Table,
                entry.Label,
                entry.Category,
                entry.Models,
                entry.PersonalColumns,
                [],
                entry.SubjectTypes,
                PersonalDataRetentionCodes.ToCode(entry.Retention),
                entry.RetentionNote,
                entry.SupportsRetentionPolicy,
                await tables.CountRowsAsync(entry.Table, cancellationToken).ConfigureAwait(false)));
        }

        return new PrivacyDataMapDto(
            rows,
            [.. PersonalDataRegistry.LinkedRecords.Select(r => new PrivacyDataMapLinkedRecordDto(r.Table, r.SubjectTypes, PersonalDataRetentionCodes.ToCode(r.Retention), r.Note))],
            PersonalDataRegistry.Exemptions,
            request.Scan ? new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) : null,
            clock.UtcNow);
    }
}
