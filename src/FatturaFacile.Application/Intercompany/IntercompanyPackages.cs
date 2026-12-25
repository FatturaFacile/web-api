// <copyright file="IntercompanyPackages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Generates and presents the consolidated financial statement packages.
/// </summary>
/// <param name="statements">The statements.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="figures">The elimination journal sources.</param>
/// <param name="mediator">Sends the intercompany reconciliation of the consolidation module.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IntercompanyPackages(
    IntercompanyStatementsService statements,
    IntercompanyRunSchedules schedules,
    IntercompanyJournalReader figures,
    ISender mediator,
    IDateTimeProvider clock,
    IMapper mapper)
{
    private const string MetaSection = "meta";

    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Builds a new package of a run; it is not saved.</summary>
    /// <param name="run">The run.</param>
    /// <param name="group">The group of the run.</param>
    /// <param name="standard">The standard.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The package.</returns>
    public Task<IntercompanyConsolidationPackage> BuildAsync(ConsolidationRun run, ConsolidationGroup group, string standard, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(group);
        return BuildCoreAsync(run, group, standard, cancellationToken);
    }

    /// <summary>Presents a package.</summary>
    /// <param name="package">The package.</param>
    /// <param name="withPayload">Whether to include the payload.</param>
    /// <returns>The package as the API shows it.</returns>
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The object enumerator is a struct whose Dispose is a no-op.")]
    public IntercompanyPackageDto Present(IntercompanyConsolidationPackage package, bool withPayload)
    {
        ArgumentNullException.ThrowIfNull(package);
        using var document = JsonDocument.Parse(package.Payload);
        return mapper.Map<IntercompanyPackageDto>(package) with
        {
            Sections = [.. document.RootElement.EnumerateObject().Select(p => p.Name).Where(n => !string.Equals(n, MetaSection, StringComparison.Ordinal))],
            Payload = withPayload ? document.RootElement.Clone() : null,
        };
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private async Task<IntercompanyConsolidationPackage> BuildCoreAsync(ConsolidationRun run, ConsolidationGroup group, string standard, CancellationToken cancellationToken)
    {
        var built = await statements.BuildAsync(run, group, standard, IntercompanyStatementSelection.All, cancellationToken).ConfigureAwait(false);
        var payload = new IntercompanyPackagePayload
        {
            Meta = new IntercompanyPackageMetaDto
            {
                Standard = built.Standard,
                RunId = run.Id,
                RunVersion = run.Version,
                Currency = run.GroupCurrency,
                PeriodStart = run.PeriodStart,
                PeriodEnd = run.PeriodEnd,
                Status = run.Status,
                GroupId = group.Id,
            },
            BalanceSheet = built.BalanceSheet!,
            IncomeStatement = built.IncomeStatement!,
            CashFlow = built.CashFlow!,
            Presentation = built.Presentation,
            Shareholdings = IntercompanyRunSchedules.Shareholdings(run),
            NciSchedule = await schedules.NciAsync(run, group, cancellationToken).ConfigureAwait(false),
            ReciprocalReconciliation = await mediator.Send(new GetIntercompanyReconciliationQuery(group.Id) { FiscalPeriodId = run.FiscalPeriodId }, cancellationToken).ConfigureAwait(false),
            EliminationLedger = await figures.ReadAsync(run, type: null, entityTenantId: null, cancellationToken).ConfigureAwait(false),
            Translation = new IntercompanyPackageTranslationDto { TranslationReserve = built.TranslationReserve, Rates = Parse(run.RatesJson) },
        };
        var json = JsonSerializer.Serialize(payload, Options);
        var package = new IntercompanyConsolidationPackage
        {
            RunId = run.Id,
            Standard = built.Standard,
            Payload = json,
            Checksum = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(json))),
            GeneratedAt = clock.UtcNow,
        };
        package.AssignTenant(run.TenantId);
        return package;
    }
}
