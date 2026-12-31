// <copyright file="GetVarroaRegisterDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetVarroaRegisterDocumentQuery"/>.
/// </summary>
/// <param name="treatments">The treatments.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="kit">The document support.</param>
public sealed class GetVarroaRegisterDocumentQueryHandler(
    IRepository<VarroaTreatment> treatments,
    IRepository<Apiary> apiaries,
    IRepository<Hive> hives,
    BeekeepingDocumentKit kit)
    : IRequestHandler<GetVarroaRegisterDocumentQuery, BeekeepingFile>
{
    /// <inheritdoc/>
    public Task<BeekeepingFile> Handle(GetVarroaRegisterDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BeekeepingFile> HandleCoreAsync(GetVarroaRegisterDocumentQuery request, CancellationToken cancellationToken)
    {
        var hasYear = int.TryParse(request.Year, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year) && year is >= 1 and <= 9999;
        var from = hasYear ? new DateOnly(year, 1, 1) : DateOnly.MinValue;
        var to = hasYear ? new DateOnly(year, 12, 31) : DateOnly.MaxValue;
        var byApiary = !string.IsNullOrEmpty(request.ApiaryId);

        // A malformed identifier matches nothing.
        _ = Guid.TryParse(request.ApiaryId, out var apiaryId);
        var found = await treatments
            .ListAsync(t => t.TreatmentDate >= from && t.TreatmentDate <= to && (!byApiary || t.ApiaryId == apiaryId), cancellationToken)
            .ConfigureAwait(false);
        var standIds = found.Select(t => t.ApiaryId).Distinct().ToList();
        var stands = await apiaries.ListAsync(a => standIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var names = stands.ToDictionary(a => a.Id, a => a.Code + " " + a.Name);
        var treated = found.SelectMany(t => BeekeepingJson.ReadStrings(t.HiveIdsJson)).Select(Guid.Parse).Distinct().ToList();
        var colonies = await hives.ListAsync(h => treated.Contains(h.Id), cancellationToken).ConfigureAwait(false);
        var codes = colonies.ToDictionary(h => h.Id, h => h.Code);
        var wholeApiary = await kit.TextAsync("whole_apiary", cancellationToken).ConfigureAwait(false);

        var rows = found
            .OrderBy(t => t.TreatmentDate)
            .Select(IReadOnlyList<string> (t) =>
            [
                names.GetValueOrDefault(t.ApiaryId, string.Empty),
                BeekeepingDocumentKit.Date(t.TreatmentDate),
                string.IsNullOrWhiteSpace(t.CommercialName) ? t.Product : t.CommercialName,
                t.ActiveSubstance,
                t.DrugBatch ?? string.Empty,
                t.PrescriptionRef ?? string.Empty,
                t.Veterinarian ?? string.Empty,
                t.Dosage ?? string.Empty,
                t.WithdrawalDays.ToString(CultureInfo.InvariantCulture),
                BeekeepingDocumentKit.Date(t.WithdrawalEndDate),
                t.WholeApiary
                    ? wholeApiary
                    : string.Join(", ", BeekeepingJson.ReadStrings(t.HiveIdsJson).Select(id => codes.GetValueOrDefault(Guid.Parse(id), string.Empty)).Order(StringComparer.Ordinal)),
            ])
            .ToList();
        var headers = await kit
            .TextsAsync(cancellationToken, "apiary", "date", "product", "substance", "drug_batch", "prescription", "veterinarian", "dosage", "withdrawal_days", "withdrawal_end", "scope")
            .ConfigureAwait(false);
        var title = await kit.TextAsync("varroa_register_title", cancellationToken).ConfigureAwait(false);
        if (hasYear)
        {
            title = string.Create(CultureInfo.InvariantCulture, $"{title} {year}");
        }

        return await kit.TableAsync(title, headers, rows, [], "varroa-register.pdf", cancellationToken).ConfigureAwait(false);
    }
}
