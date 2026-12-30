// <copyright file="GroupPackageStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Stores the reporting packages: resolves mappings, natures and counterparties, and reads them back.</summary>
/// <param name="packages">The packages.</param>
/// <param name="lines">The rows.</param>
/// <param name="mappings">The account mappings.</param>
/// <param name="nodes">The entities.</param>
/// <param name="auditor">The audit trail.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class GroupPackageStore(
    IRepository<ReportingPackage> packages,
    IRepository<ReportingPackageLine> lines,
    IRepository<PerimeterAccountMapping> mappings,
    IRepository<OwnershipNode> nodes,
    PerimeterAuditor auditor,
    IMapper mapper,
    TimeProvider time)
{
    private static readonly string[] Natures = ["asset", "liability", "equity", "revenue", "expense"];

    /// <summary>Reads the package of an entity with its rows.</summary>
    /// <param name="nodeId">The entity.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The package, or null when there is none.</returns>
    public async Task<PackageDto?> ViewAsync(Guid nodeId, CancellationToken cancellationToken)
    {
        var package = (await packages.ListAsync(p => p.NodeId == nodeId, cancellationToken).ConfigureAwait(false)).MaxBy(p => p.ImportedAt);
        if (package is null)
        {
            return null;
        }

        var rows = await lines.ListAsync(l => l.PackageId == package.Id, cancellationToken).ConfigureAwait(false);
        return Present(package, rows);
    }

    /// <summary>Removes the package of an entity; the caller saves.</summary>
    /// <param name="nodeId">The entity.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveAsync(Guid nodeId, CancellationToken cancellationToken)
    {
        foreach (var package in await packages.ListAsync(p => p.NodeId == nodeId, cancellationToken).ConfigureAwait(false))
        {
            foreach (var line in await lines.ListAsync(l => l.PackageId == package.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(line);
            }

            packages.Remove(package);
        }
    }

    /// <summary>Removes every package of a perimeter; the caller saves.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemovePerimeterAsync(Guid perimeterId, CancellationToken cancellationToken)
    {
        foreach (var line in await lines.ListAsync(l => l.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        foreach (var package in await packages.ListAsync(p => p.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false))
        {
            packages.Remove(package);
        }
    }

    /// <summary>Replaces the package of an entity, puts the perimeter back to draft and records it; the caller saves.</summary>
    /// <param name="perimeter">The open perimeter.</param>
    /// <param name="node">The entity.</param>
    /// <param name="content">The rows.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The new package.</returns>
    public Task<PackageDto> StoreAsync(GroupPerimeter perimeter, OwnershipNode node, GroupPackageContent content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(perimeter);
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(content);
        return StoreCoreAsync(perimeter, node, content, cancellationToken);
    }

    private static string NatureOf(GroupPackageRow row, string? groupCode) =>
        row.Nature is { } declared ? Declared(declared, row.Row) : Derived(row, groupCode ?? row.AccountCode);

    private static string Declared(string nature, int row) =>
        Natures.Contains(nature, StringComparer.Ordinal) ? nature : throw GroupConsolidationErrors.PackageNatureInvalid(row, Excerpt(nature));

    private static string Derived(GroupPackageRow row, string code) => ChartAccount(code)?.Nature ?? code[0] switch
    {
        '1' => "asset",
        '2' => "liability",
        '3' => "equity",
        '4' => "revenue",
        >= '5' and <= '8' => "expense",
        _ => throw GroupConsolidationErrors.PackageNatureMissing(row.Row),
    };

    private static string Excerpt(string value) => value.Length > 40 ? value[..40] : value;

    private static GroupChartAccountDto? ChartAccount(string code) => GroupChartOfAccounts.Accounts.FirstOrDefault(a => string.Equals(a.Code, code, StringComparison.Ordinal));

    private static string GenericAccount(string nature) => nature switch
    {
        "asset" => GroupAccounts.OtherAssets,
        "liability" => GroupAccounts.OtherLiabilities,
        "equity" => GroupAccounts.Reserves,
        "revenue" => GroupAccounts.Revenue,
        _ => GroupAccounts.OperatingCosts,
    };

    private static ReportingPackageLine Line(Guid perimeterId, GroupPackageRow row, PerimeterAccountMapping? mapping, Dictionary<string, Guid> index)
    {
        var mapped = mapping?.GroupAccountCode ?? row.GroupAccountCode;
        var nature = NatureOf(row, mapped);
        var group = mapped ?? (ChartAccount(row.AccountCode) is null ? GenericAccount(nature) : row.AccountCode);
        var tag = row.IcTag ?? mapping?.IcTag;
        if (tag is not null && !GroupConsolidationVocabulary.IcTags.Contains(tag, StringComparer.Ordinal))
        {
            throw GroupConsolidationErrors.PackageIcTagInvalid(row.Row, Excerpt(tag));
        }

        var counterparty = mapping?.CounterpartyNodeId;
        if (row.Counterparty is { } text)
        {
            if (!index.TryGetValue(text.ToUpperInvariant(), out var found))
            {
                throw GroupConsolidationErrors.PackageCounterpartyUnknown(row.Row, Excerpt(text));
            }

            counterparty = found;
        }

        return new ReportingPackageLine
        {
            PerimeterId = perimeterId,
            LineNo = row.Row,
            AccountCode = row.AccountCode,
            AccountName = row.AccountName,
            GroupAccountCode = group,
            Nature = nature,
            Debit = row.Debit,
            Credit = row.Credit,
            Balance = row.Debit - row.Credit,
            OpeningBalance = row.OpeningBalance,
            CounterpartyNodeId = counterparty,
            IcTag = tag,
        };
    }

    private PackageDto Present(ReportingPackage package, IReadOnlyList<ReportingPackageLine> rows) => mapper.Map<PackageDto>(package) with
    {
        Lines = mapper.Map<IReadOnlyList<PackageLineDto>>(rows.OrderBy(l => l.LineNo).ToList()),
    };

    private async Task<PackageDto> StoreCoreAsync(GroupPerimeter perimeter, OwnershipNode node, GroupPackageContent content, CancellationToken cancellationToken)
    {
        var mapped = await mappings.ListAsync(m => m.PerimeterId == perimeter.Id && (m.NodeId == null || m.NodeId == node.Id), cancellationToken).ConfigureAwait(false);
        var byAccount = new Dictionary<string, PerimeterAccountMapping>(StringComparer.Ordinal);
        foreach (var mapping in mapped.OrderBy(m => m.NodeId is null ? 0 : 1))
        {
            byAccount[mapping.SourceAccountCode] = mapping;
        }

        var index = new Dictionary<string, Guid>(StringComparer.Ordinal);
        foreach (var other in await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
        {
            index[other.Id.ToString().ToUpperInvariant()] = other.Id;
            index[other.Code.ToUpperInvariant()] = other.Id;
        }

        List<ReportingPackageLine> rows = [.. content.Rows.Select(r => Line(perimeter.Id, r, byAccount.GetValueOrDefault(r.AccountCode), index))];
        var totalled = rows.Where(r => !string.Equals(r.IcTag, GroupAccounts.InTransitTag, StringComparison.Ordinal)).ToList();
        var debit = totalled.Sum(r => r.Debit);
        var credit = totalled.Sum(r => r.Credit);
        var package = new ReportingPackage
        {
            PerimeterId = perimeter.Id,
            NodeId = node.Id,
            Source = content.Source,
            Currency = node.FunctionalCurrency,
            FileName = content.FileName is { Length: > 200 } name ? name[..200] : content.FileName,
            LinesCount = rows.Count,
            TotalDebit = debit,
            TotalCredit = credit,
            IsBalanced = Math.Abs(debit - credit) <= 0.01m,
            ImportedAt = time.GetUtcNow().UtcDateTime,
        };

        await RemoveAsync(node.Id, cancellationToken).ConfigureAwait(false);
        await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            row.PackageId = package.Id;
            await lines.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        PerimeterViews.Invalidate(perimeter);
        var action = string.Equals(content.Source, "internal", StringComparison.Ordinal) ? "package_extracted" : "package_imported";
        await auditor.RecordAsync(perimeter.Id, action, new { node_id = node.Id, source = content.Source, lines = rows.Count, balanced = package.IsBalanced }, cancellationToken).ConfigureAwait(false);
        return Present(package, rows);
    }
}
