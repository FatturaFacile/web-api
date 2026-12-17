// <copyright file="ImportCadBomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.BomDiff;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Imports a CAD bill of materials: creates the missing items, compares and records the session.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The bills.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="flattener">The flattener.</param>
/// <param name="committer">The committer.</param>
/// <param name="reader">The reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportCadBomCommandHandler(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<ItemRevision> revisions,
    IRepository<CadImportSession> sessions,
    BomFlattener flattener,
    CadBomCommitter committer,
    CadImportReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ImportCadBomCommand, CadImportDto>
{
    private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /// <inheritdoc/>
    public Task<CadImportDto> Handle(ImportCadBomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Json<T>(T value) => JsonSerializer.Serialize(value, PlmJson.Options);

    private async Task<CadImportDto> HandleCoreAsync(ImportCadBomCommand request, CancellationToken cancellationToken)
    {
        var parts = request.Parts.Value is { Count: > 0 } sent
            ? CadPartRules.Normalize(sent.Select(p => p.ToPart()))
            : CadPayloadParser.Parse(request.RawPayload.Value, request.PayloadFormat.Value);
        var productCode = request.ProductCode.Value!;
        var codes = parts.Select(p => p.ItemCode).Append(productCode).Distinct(StringComparer.Ordinal).ToList();
        var byCode = (await items.ListAsync(i => codes.Contains(i.ItemCode), cancellationToken).ConfigureAwait(false))
            .ToDictionary(i => i.ItemCode, StringComparer.Ordinal);
        var autoCreate = request.AutoCreateMissingParts.Value ?? true;
        var created = new List<object>();
        var warnings = new List<string>();

        if (!byCode.TryGetValue(productCode, out var product) && autoCreate)
        {
            product = new ManufacturingItem
            {
                ItemCode = productCode,
                Name = request.BomName.Value ?? productCode,
                ItemType = "finished_good",
                ProcurementType = ManufacturingVocabulary.Make,
            };
            await items.AddAsync(product, cancellationToken).ConfigureAwait(false);
            byCode[productCode] = product;
            created.Add(new { MfgItemId = product.Id, product.ItemCode, IsProduct = true });
        }

        foreach (var part in parts)
        {
            if (byCode.ContainsKey(part.ItemCode))
            {
                continue;
            }

            if (!autoCreate)
            {
                warnings.Add($"Missing item [{part.ItemCode}] skipped because auto_create_missing_parts is disabled.");
                continue;
            }

            var item = new ManufacturingItem
            {
                ItemCode = part.ItemCode,
                Name = part.Name,
                ItemType = ManufacturingVocabulary.RawMaterial,
                ProcurementType = ManufacturingVocabulary.Buy,
                Uom = part.Uom,
                StandardCost = part.UnitCost,
                CurrentCost = part.UnitCost,
            };
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            byCode[part.ItemCode] = item;
            created.Add(new { MfgItemId = item.Id, item.ItemCode, part.DrawingNumber, IsProduct = false });
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        BillOfMaterials? live = null;
        if (product is not null)
        {
            var productId = product.Id;
            live = (await boms.ListAsync(
                    b => b.ItemId == productId
                        && (b.Status == ManufacturingVocabulary.Draft || b.Status == ManufacturingVocabulary.PendingEcoApproval || b.Status == ManufacturingVocabulary.Active),
                    cancellationToken).ConfigureAwait(false))
                .OrderByDescending(b => b.Version).FirstOrDefault();
        }

        var diff = await CompareAsync(parts, live, cancellationToken).ConfigureAwait(false);
        var revisionLabel = request.RevisionCode.Value ?? "A";
        var revision = product is null
            ? null
            : await SyncRevisionAsync(request, product, live, revisionLabel, parts, warnings, cancellationToken).ConfigureAwait(false);

        var session = new CadImportSession
        {
            SessionCode = $"CAD-{clock.UtcNow.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture)}-{RandomNumberGenerator.GetString(CodeAlphabet, 5)}",
            ProductId = product?.Id,
            TargetRevisionId = revision?.Id,
            TargetMbomId = live?.Id,
            CadSourceSystem = request.CadSourceSystem.Value!,
            SourceFileMetadataJson = PlmJson.Write(request.SourceFileMetadata.Value),
            ParsedPartListJson = Json(parts),
            NewPartsToCreateCount = created.Count,
            CreatedPartsJson = Json(created),
            ChangedQuantitiesJson = Json(diff.Modified),
            RemovedPartsJson = Json(diff.Removed),
            SideBySideDiffJson = Json(diff),
            CostRollupJson = Json(diff.CostRollup),
        };

        if ((request.CommitToMbom.Value ?? false) && product is not null)
        {
            var lines = CadBomCommitter.Lines(product.Id, parts, byCode);
            if (lines.Count > 0)
            {
                var bom = await committer.CommitAsync(product, live, request.BomName.Value ?? product.Name, revisionLabel, lines, cancellationToken).ConfigureAwait(false);
                session.TargetMbomId = bom.Id;
                session.Status = PlmVocabulary.CadCommitted;
                session.CommittedAt = clock.UtcNow;
                if (revision is not null && string.Equals(revision.Status, PlmVocabulary.Draft, StringComparison.Ordinal))
                {
                    revision.MbomId = bom.Id;
                    revisions.Update(revision);
                }
            }
        }

        session.ValidationWarningsJson = Json(warnings);
        await sessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(session, cancellationToken).ConfigureAwait(false);
    }

    private async Task<BomDiffDto> CompareAsync(IReadOnlyList<CadPart> parts, BillOfMaterials? live, CancellationToken cancellationToken)
    {
        var before = live is null ? [] : await flattener.FlattenAsync(live, cancellationToken).ConfigureAwait(false);
        var structure = JsonSerializer.SerializeToElement(new { Parts = parts }, PlmJson.Options);
        var after = await flattener.FlattenPartsAsync(structure, cancellationToken).ConfigureAwait(false);
        return BomComparison.Compare(before, after) with
        {
            FromBomId = live?.Id,
            FromLabel = live is null ? "mBOM -" : $"mBOM {live.BomNumber} ({live.Revision})",
            ToLabel = "eBOM (CAD)",
        };
    }

    private async Task<ItemRevision> SyncRevisionAsync(
        ImportCadBomCommand request,
        ManufacturingItem product,
        BillOfMaterials? live,
        string label,
        IReadOnlyList<CadPart> parts,
        List<string> warnings,
        CancellationToken cancellationToken)
    {
        var productId = product.Id;
        var structure = Json(new { Source = request.CadSourceSystem.Value, Parts = parts });
        var attachments = request.CadAttachments.Value is { ValueKind: JsonValueKind.Array } list && list.GetArrayLength() > 0 ? list.GetRawText() : null;
        var revision = (await revisions.ListAsync(r => r.ItemId == productId && r.Revision == label, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (revision is null)
        {
            revision = new ItemRevision
            {
                ItemId = productId,
                Revision = label,
                EngineeringPartNumber = product.ItemCode,
                Description = request.BomName.Value ?? product.Name,
                EbomStructureJson = structure,
                MbomId = live?.Id,
                CadDrawingPdfAndStepFileIds = attachments,
                RohsAndReachCompliant = parts.All(p => p.RohsCompliant && p.ReachCompliant),
                ConflictMineralsCompliant = parts.All(p => p.ConflictMineralsCompliant),
            };
            await revisions.AddAsync(revision, cancellationToken).ConfigureAwait(false);
        }
        else if (string.Equals(revision.Status, PlmVocabulary.Draft, StringComparison.Ordinal))
        {
            revision.EbomStructureJson = structure;
            revision.CadDrawingPdfAndStepFileIds = attachments ?? revision.CadDrawingPdfAndStepFileIds;
            revisions.Update(revision);
        }
        else
        {
            warnings.Add($"Revision [{label}] is not a draft and was not changed.");
        }

        return revision;
    }
}
