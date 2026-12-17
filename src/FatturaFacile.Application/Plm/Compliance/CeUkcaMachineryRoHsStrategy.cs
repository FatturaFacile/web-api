// <copyright file="CeUkcaMachineryRoHsStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>
/// EU Machinery Directive 2006/42/EC, EU Machinery Regulation 2023/1230, Swiss machinery ordinance (RS 819.14, CH-EU
/// agreement), UKCA, RoHS, REACH, conflict minerals and ISO 9001 / IATF 16949 / ISO 13485 traceability. It is a self
/// assessment aid, not a certification.
/// </summary>
/// <param name="items">The items.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="components">The bill lines.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="clock">The clock.</param>
public sealed class CeUkcaMachineryRoHsStrategy(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<BillOfMaterialsComponent> components,
    IRepository<ItemRevision> revisions,
    IDateTimeProvider clock) : IPlmRegulatoryComplianceStrategy
{
    /// <summary>The code of the strategy.</summary>
    public const string StrategyCode = "ce_ukca_machinery_rohs";

    private const string Completed = "completed";

    private const string Pending = "pending";

    private static readonly string[] Regulations =
    [
        "EU_MACHINERY_DIRECTIVE_2006_42_EC", "EU_MACHINERY_REGULATION_2023_1230", "CH_OMACCH_RS_819_14_MRA",
        "UKCA_SUPPLY_OF_MACHINERY_2008", "ROHS_2011_65_EU_2015_863", "REACH_EC_1907_2006", "CONFLICT_MINERALS_3TG_EU_2017_821",
    ];

    /// <inheritdoc/>
    public string Code => StrategyCode;

    /// <inheritdoc/>
    public Task<ComplianceEvaluationDto> EvaluateAsync(ItemRevision revision, TechnicalDossier? dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(revision);
        return EvaluateCoreAsync(revision, dossier, cancellationToken);
    }

    private static string StateOf(bool met) => met ? Completed : Pending;

    private static List<ChecklistEntryDto> DefaultChecklist(ItemRevision revision, bool rohsReach, bool conflict)
    {
        var drawings = PlmJson.HasEntries(revision.CadDrawingPdfAndStepFileIds);
        var file = !string.IsNullOrWhiteSpace(revision.TechnicalFileRef);
        return
        [
            Entry("RISK_ASSESSMENT_ISO_12100", "2006/42/EC + EU 2023/1230", StateOf(file)),
            Entry("ESSENTIAL_HEALTH_SAFETY_REQ", "OMacch RS 819.14 / MRA CH-EU", StateOf(file)),
            Entry("CAD_CONSTRUCTION_DRAWINGS", "2006/42/EC Annex VII", StateOf(drawings)),
            Entry("ROHS_REACH_DECLARATION", "2011/65/EU + EC 1907/2006", StateOf(rohsReach)),
            Entry("CONFLICT_MINERALS_3TG", "EU 2017/821", StateOf(conflict)),
            Entry("EU_CH_DECLARATION_OF_CONFORMITY", "CE / UKCA / OMacch", StateOf(file && rohsReach)),
        ];
    }

    private static ChecklistEntryDto Entry(string code, string regulation, string status) => new() { Code = code, Regulation = regulation, Status = status };

    private static Dictionary<string, AuditReadinessDto> Readiness(ItemRevision revision)
    {
        var lineage = revision.ParentRevisionId is not null || revision.Revision.Length > 0;
        var drawings = PlmJson.HasEntries(revision.CadDrawingPdfAndStepFileIds);
        var file = !string.IsNullOrWhiteSpace(revision.TechnicalFileRef);
        var checks = new AuditChecksDto
        {
            RevisionLineage = lineage,
            CadDrawingsAttached = drawings,
            TechnicalFileRef = file,
            AuditTrailRecorded = PlmJson.HasEntries(revision.AuditTrailJson) || revision.ChangeOrderId is not null,
        };
        AuditReadinessDto Standard(string name, bool ready) => new() { Standard = name, Ready = ready, Checks = checks };
        return new Dictionary<string, AuditReadinessDto>(StringComparer.Ordinal)
        {
            ["ISO_9001"] = Standard("ISO_9001", lineage && (drawings || file)),
            ["IATF_16949"] = Standard("IATF_16949", lineage && drawings && file),
            ["ISO_13485"] = Standard("ISO_13485", lineage && drawings && file && revision.RohsAndReachCompliant),
        };
    }

    private async Task<ComplianceEvaluationDto> EvaluateCoreAsync(ItemRevision revision, TechnicalDossier? dossier, CancellationToken cancellationToken)
    {
        var failing = new Dictionary<Guid, NonCompliantComponentDto>();
        var checkedCount = 0;
        if (revision.MbomId is { } mbomId && await boms.GetByIdAsync(mbomId, cancellationToken).ConfigureAwait(false) is { } top)
        {
            checkedCount = await WalkAsync(top, failing, cancellationToken).ConfigureAwait(false);
        }

        var rohsReach = revision.RohsAndReachCompliant && failing.Values.All(c => c.RohsAndReachCompliant);
        var conflict = revision.ConflictMineralsCompliant && failing.Values.All(c => c.ConflictMineralsCompliant);
        var checklist = dossier?.ChecklistItemsJson is { } stored
            ? JsonSerializer.Deserialize<List<ChecklistEntryDto>>(stored, PlmJson.Options)!
            : DefaultChecklist(revision, rohsReach, conflict);
        var omacch = dossier?.OmacchMraChEuCompliant ?? true;
        var complete = checklist.TrueForAll(e => string.Equals(e.Status, Completed, StringComparison.Ordinal));
        var environmental = rohsReach && conflict && failing.Count == 0;
        return new ComplianceEvaluationDto
        {
            StrategyCode = StrategyCode,
            Regulations = Regulations,
            OverallCompliant = environmental && omacch && complete,
            RohsCompliant = rohsReach,
            ReachCompliant = rohsReach,
            ConflictMineralsCompliant = conflict,
            OmacchMraChEuCompliant = omacch,
            BomComponentsChecked = checkedCount,
            NonCompliantComponents = [.. failing.Values],
            Checklist = checklist,
            IsoAuditReadiness = Readiness(revision),
            EvaluatedAt = clock.UtcNow,
        };
    }

    /// <summary>Walks the bill expanding each item once, so that a structure containing itself ends.</summary>
    /// <param name="top">The bill.</param>
    /// <param name="failing">The failing components found.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of components.</returns>
    private async Task<int> WalkAsync(BillOfMaterials top, Dictionary<Guid, NonCompliantComponentDto> failing, CancellationToken cancellationToken)
    {
        var count = 0;
        var visited = new HashSet<Guid> { top.ItemId };
        var pending = new Queue<BillOfMaterials>();
        pending.Enqueue(top);
        while (pending.TryDequeue(out var bom))
        {
            var bomId = bom.Id;
            var lines = await components.ListAsync(c => c.BomId == bomId, cancellationToken).ConfigureAwait(false);
            var ids = lines.Select(l => l.ComponentItemId).ToList();
            var found = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
            var latest = (await revisions.ListAsync(r => ids.Contains(r.ItemId), cancellationToken).ConfigureAwait(false))
                .GroupBy(r => r.ItemId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(r => string.Equals(r.Status, PlmVocabulary.Released, StringComparison.Ordinal))
                        .ThenByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).First());
            foreach (var item in lines.Where(l => found.ContainsKey(l.ComponentItemId)).Select(l => found[l.ComponentItemId]))
            {
                count++;
                if (latest.TryGetValue(item.Id, out var current) && (!current.RohsAndReachCompliant || !current.ConflictMineralsCompliant))
                {
                    failing[item.Id] = new NonCompliantComponentDto
                    {
                        MfgItemId = item.Id,
                        ItemCode = item.ItemCode,
                        ItemName = item.Name,
                        Revision = current.Revision,
                        RohsAndReachCompliant = current.RohsAndReachCompliant,
                        ConflictMineralsCompliant = current.ConflictMineralsCompliant,
                    };
                }

                if (!visited.Add(item.Id))
                {
                    continue;
                }

                var itemId = item.Id;
                var sub = (await boms.ListAsync(
                        b => b.ItemId == itemId && b.Status != ManufacturingVocabulary.Draft && b.Status != ManufacturingVocabulary.PendingEcoApproval,
                        cancellationToken).ConfigureAwait(false))
                    .OrderByDescending(b => b.Version).FirstOrDefault();
                if (sub is not null)
                {
                    pending.Enqueue(sub);
                }
            }
        }

        return count;
    }
}
