// <copyright file="ExportChildcareSubsidiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ExportChildcareSubsidiesQuery"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="bills">The bills.</param>
/// <param name="rules">The rules.</param>
/// <param name="children">The children.</param>
/// <param name="protector">The field protection.</param>
public sealed class ExportChildcareSubsidiesQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareMonthlyBill> bills,
    IRepository<ChildcareSubsidyRule> rules,
    IRepository<ChildcareChild> children,
    ISecretProtector protector)
    : IRequestHandler<ExportChildcareSubsidiesQuery, ChildcareFileDto>
{
    private static readonly string[] Header =
        ["reference_code", "last_name", "first_name", "birth_date", "canton", "rule", "source_reference", "period", "attended_days", "gross_amount", "subsidy_amount"];

    /// <inheritdoc/>
    public Task<ChildcareFileDto> Handle(ExportChildcareSubsidiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareFileDto> HandleCoreAsync(ExportChildcareSubsidiesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var period = request.Period!;
        var found = await bills.ListAsync(b => b.Period == period && b.SubsidyRuleId != null, cancellationToken).ConfigureAwait(false);
        var ruleIds = found.Select(b => b.SubsidyRuleId!.Value).Distinct().ToList();
        var childIds = found.Select(b => b.ChildId).Distinct().ToList();
        var ruleById = (await rules.ListAsync(r => ruleIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        var childById = (await children.ListAsync(c => childIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var canton = string.IsNullOrEmpty(request.Canton) ? null : request.Canton;

        var rows = found
            .Select(b => (Bill: b, Rule: ruleById.GetValueOrDefault(b.SubsidyRuleId!.Value), Child: childById.GetValueOrDefault(b.ChildId)))
            .Where(x => x.Rule is not null && x.Child is not null && (canton is null || string.Equals(x.Rule.Canton, canton, StringComparison.Ordinal)))
            .OrderBy(x => x.Child!.ReferenceCode, StringComparer.Ordinal)
            .Select(x => Row(x.Bill, x.Rule!, x.Child!));
        return new ChildcareFileDto(CsvDocument.ToBytes([Header, .. rows]), "text/csv; charset=UTF-8", $"subsidies-{period}.csv");
    }

    private IReadOnlyList<string> Row(ChildcareMonthlyBill bill, ChildcareSubsidyRule rule, ChildcareChild child) =>
    [
        child.ReferenceCode,
        protector.Unprotect(child.LastNameProtected),
        protector.Unprotect(child.FirstNameProtected),
        child.BirthDateProtected is { } birth ? protector.Unprotect(birth) : string.Empty,
        rule.Canton,
        rule.Name,
        rule.SourceReference ?? string.Empty,
        bill.Period,
        bill.AttendedDays.ToString(CultureInfo.InvariantCulture),
        bill.GrossAmount.ToString("0.00", CultureInfo.InvariantCulture),
        bill.SubsidyAmount.ToString("0.00", CultureInfo.InvariantCulture),
    ];
}
