import re

base = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\Buying\Rfqs" + "\\"


def rd(n):
    return open(base + n, encoding="utf-8").read()


def wr(n, s):
    open(base + n, "w", encoding="utf-8").write(s)


def sub(n, pairs):
    s = rd(n)
    for a, b in pairs:
        if a not in s:
            print("MISSING", n, a[:60])
        s = s.replace(a, b)
    wr(n, s)


# ---- Award
sub("AwardRfqCommandHandler.cs", [
    ("""        if (allocations.Select(a => a.RfqLineId).Distinct().Count() != allocations.Count || allocations.Any(a => rows.All(l => l.Id != a.RfqLineId)))
        {
            throw new ValidationException([new ValidationFailure("allocations", "Each request line can be allocated once and must belong to the request.")]);
        }

        return allocations.ToDictionary(a => a.RfqLineId, a => a.SupplierId);""",
     """        var valid = allocations.Select(a => a.RfqLineId).ToHashSet().Count == allocations.Count && allocations.All(a => rows.Any(l => l.Id == a.RfqLineId));
        return valid
            ? allocations.ToDictionary(a => a.RfqLineId, a => a.SupplierId)
            : throw new ValidationException([new ValidationFailure("allocations", "Each request line can be allocated once and must belong to the request.")]);"""),
    ("if (bid is null || offer is null || offer.IsNoBid)", "if (bid is null || offer?.IsNoBid != false)"),
    ("""        var single = created.Count == 1 ? picks[0] : default;
        rfq.Award(command.Mode!, now, requisitionAccess.RequireUserId(), created.Count == 1 ? single.Bid.SupplierId : null, created.Count == 1 ? single.Bid.Id : null, created.Count == 1 ? created.Values.First().Id : null);""",
     """        (Guid?, Guid?, Guid?) single = created.Count == 1 ? (picks[0].Bid.SupplierId, picks[0].Bid.Id, created.Values.First().Id) : (null, null, null);
        var (singleSupplier, singleBid, singleOrder) = single;
        rfq.Award(command.Mode!, now, requisitionAccess.RequireUserId(), singleSupplier, singleBid, singleOrder);"""),
    ("var outcome = count == 0 ? InvitationStatuses.NotAwarded : count == lineCount ? InvitationStatuses.AwardedFull : InvitationStatuses.AwardedPartial;",
     "var outcome = Outcome(count, lineCount);"),
    ("        var ids = sourced.Select(l => l.PurchaseRequisitionLineId!.Value).ToList();", "        var ids = sourced.ConvertAll(l => l.PurchaseRequisitionLineId!.Value);"),
    ("    private async Task<RfqDto> HandleCoreAsync(AwardRfqCommand command",
     """    private static string Outcome(int awarded, int lineCount)
    {
        if (awarded == 0)
        {
            return InvitationStatuses.NotAwarded;
        }

        return awarded == lineCount ? InvitationStatuses.AwardedFull : InvitationStatuses.AwardedPartial;
    }

    private async Task<RfqDto> HandleCoreAsync(AwardRfqCommand command"""),
])

# ---- CreateFromRequisitions
sub("CreateRfqFromRequisitionsCommandHandler.cs", [
    ("sources.Select(s => s.Currency).Distinct(StringComparer.Ordinal).Count() > 1", "sources.Select(s => s.Currency).Distinct(StringComparer.Ordinal).Skip(1).Any()"),
    ("        var picks = new List<", "        var ordered = sources.OrderBy(s => s.RequisitionNumber, StringComparer.Ordinal).ToList();\n        var picks = new List<"),
    ("foreach (var source in sources.OrderBy(s => s.RequisitionNumber, StringComparer.Ordinal))", "foreach (var source in ordered)"),
    ("picks.AddRange(rows.OrderBy(l => l.LineNumber).Where(l => Quotable(l) > 0m).Select(l => (source, l, Quotable(l))));", "picks.AddRange(rows.Where(l => Quotable(l) > 0m).OrderBy(l => l.LineNumber).Select(l => (source, l, Quotable(l))));"),
    ("var first = sources.OrderBy(s => s.RequisitionNumber, StringComparer.Ordinal).First();", "var first = ordered[0];"),
    ("string.Join(\", \", sources.Select(s => s.RequisitionNumber).Order(StringComparer.Ordinal))", "string.Join(\", \", ordered.Select(s => s.RequisitionNumber))"),
    ("new RfqHeader(title, null, first.Currency, null, command.ResponseDeadline.Value!.Value, first.RequestedDeliveryDate is { } due ? due : null, EvaluationWeights.Default, SealedBidding: false, first.CostCenterId, null)",
     "new RfqHeader(title, Description: null, first.Currency, Incoterms: null, command.ResponseDeadline.Value!.Value, first.RequestedDeliveryDate, EvaluationWeights.Default, SealedBidding: false, first.CostCenterId, Notes: null)"),
    ("new RfqLineInput(line.Id, line.CatalogItemId, null, null, line.Description, quantity, line.UnitOfMeasure, line.EstimatedUnitPrice > 0m ? line.EstimatedUnitPrice : null, null, requisition.RequestedDeliveryDate)",
     "new RfqLineInput(line.Id, line.CatalogItemId, CustomItemCode: null, Sku: null, line.Description, quantity, line.UnitOfMeasure, line.EstimatedUnitPrice > 0m ? line.EstimatedUnitPrice : null, Specifications: null, requisition.RequestedDeliveryDate)"),
])

# ---- validators with block bodies
for n, cls in [("DeclineRfqPortalCommandValidator.cs", "DeclineRfqPortalCommandValidator"), ("SubmitRfqPortalBidCommandValidator.cs", "SubmitRfqPortalBidCommandValidator"), ("UpdateRfqAttachmentCommandValidator.cs", "UpdateRfqAttachmentCommandValidator")]:
    s = rd(n)
    m = re.search(r"    public %s\(\) =>\s*(.*?);\n}" % cls, s, re.S)
    body = m.group(1).strip()
    new = "    public %s()\n    {\n        %s;\n    }\n}" % (cls, body.replace("\n            ", "\n            "))
    s = s[: m.start()] + new + s[m.end():]
    wr(n, s)

sub("GetRfqMatrixQueryHandler.cs", [
    ("var matrix = rows.Select(line =>", "var matrix = rows.ConvertAll(line =>"),
    (".DefaultIfEmpty(null).Min();", ".DefaultIfEmpty(defaultValue: null).Min();"),
    ("var dtos = cells.Select(c => new RfqMatrixCellDto(", "var dtos = cells.ConvertAll(c => new RfqMatrixCellDto("),
    ("c.Offer?.IsAwarded ?? false)).ToList();", "c.Offer?.IsAwarded ?? false));"),
    ("        }).ToList();\n        return new RfqMatrixDto", "        });\n        return new RfqMatrixDto"),
])
sub("ListRfqsQueryHandler.cs", [("rows => rows.Select(RfqAssembler.Header),", "rows => rows.Select(r => RfqAssembler.Header(r)),")])
sub("PublishRfqCommandHandler.cs", [("var tokens = issued.Select(i => new RfqInviteTokenDto(i.Invitation.SupplierId, names.GetValueOrDefault(i.Invitation.SupplierId), i.Token, expires)).ToList();",
                                     "var tokens = issued.ConvertAll(i => new RfqInviteTokenDto(i.Invitation.SupplierId, names.GetValueOrDefault(i.Invitation.SupplierId), i.Token, expires));")])
sub("PortalStatus.cs", [("    Ok,", "    Ok = 0,"), ("    InvalidToken,", "    InvalidToken = 1,"), ("    Gone,", "    Gone = 2,")])
sub("RfqBidAccess.cs", [("    /// <returns>The request and its bids.</returns>", "    /// <returns>The request and its bids.</returns>\n    /// <exception cref=\"EntityNotFoundException\">The request does not exist.</exception>\n    /// <exception cref=\"BusinessRuleViolationException\">The bids are still sealed.</exception>")])
sub("RfqBidWriter.cs", [("sent.Select(l => l.RfqLineId).Distinct().Count() != sent.Count", "sent.Select(l => l.RfqLineId).ToHashSet().Count != sent.Count")])
sub("RfqDto.cs", [("}\n;\n", "}\n")])
sub("RfqDto.cs", [("(\"DateTime\", \"CreatedAt\"", "(\"DateTime\", \"CreatedAt\"")]) if False else None
sub("RfqDto.cs", [("DateTime CreatedAt,", "DateTime? CreatedAt,"), ("DateTime UpdatedAt)", "DateTime? UpdatedAt)")])
sub("RfqAttachmentDto.cs", [("DateTime CreatedAt)", "DateTime? CreatedAt)")])
sub("RfqAttachmentFile.cs", [("byte[] Content", "ReadOnlyMemory<byte> Content")])
sub("StoreRfqAttachmentCommand.cs", [("byte[]? Content", "ReadOnlyMemory<byte> Content")])
sub("StoreRfqAttachmentCommandValidator.cs", [
    (".Must(content => content is { Length: > 0 })", ".Must(content => content.Length > 0)"),
    (".Must(content => content is null || content.Length <= MaxBytes)", ".Must(content => content.Length <= MaxBytes)"),
])
sub("StoreRfqAttachmentCommandHandler.cs", [("var content = command.Content!;", "var content = command.Content.ToArray();")])
sub("StoreRfqQuoteCommandHandler.cs", [("using FatturaFacile.Domain.Buying.Rfqs;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Buying.Rfqs;")])
sub("RfqScoring.cs", [("""        if (leads.Count == 0)
        {
            return 100m;
        }

        return lead is > 0 ? Round((decimal)leads.Min() / lead.Value * 100m) : 0m;""",
                      """        var shortest = leads.Count == 0 ? 0 : leads.Min();
        var score = lead is > 0 ? Round((decimal)shortest / lead.Value * 100m) : 0m;
        return leads.Count == 0 ? 100m : score;""")])
sub("RfqPortalAccess.cs", [("""        var gone = rfq is null
            || (invitation.TokenExpiresAt is { } expires && expires < now)
            || StatusMatch.In(rfq.Status, RfqStatuses.Draft, RfqStatuses.Cancelled)
            || (forBidding && (!RfqStatuses.IsOpenForBidding(rfq.Status) || rfq.EffectiveDeadline() <= now));
        return gone ? new RfqPortalContext(PortalStatus.Gone) : new RfqPortalContext(PortalStatus.Ok, invitation, rfq);""",
                          """        if (rfq is null || (invitation.TokenExpiresAt is { } expires && expires < now) || StatusMatch.In(rfq.Status, RfqStatuses.Draft, RfqStatuses.Cancelled))
        {
            return new RfqPortalContext(PortalStatus.Gone);
        }

        var closedForBids = forBidding && (!RfqStatuses.IsOpenForBidding(rfq.Status) || rfq.EffectiveDeadline() <= now);
        return closedForBids ? new RfqPortalContext(PortalStatus.Gone) : new RfqPortalContext(PortalStatus.Ok, invitation, rfq);""")])

# ---- PortalResult factories -> PortalOutcome
pr = rd("PortalResult.cs")
i = pr.index("{\n    /// <summary>\n    /// Builds a successful")
pr = pr[:i].rstrip() + ";\n"
pr = pr.replace("public sealed record PortalResult<T>(PortalStatus Status, T? Value = default)", "public sealed record PortalResult<T>(PortalStatus Status, T? Value = default)")
wr("PortalResult.cs", pr)
wr("PortalOutcome.cs", """// <copyright file="PortalOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Builds <see cref="PortalResult{T}"/> values.
/// </summary>
public static class PortalOutcome
{
    /// <summary>
    /// Builds a successful result.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static PortalResult<T> Success<T>(T value) => new(PortalStatus.Ok, value);

    /// <summary>
    /// Builds a refusal.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="status">The reason.</param>
    /// <returns>The result.</returns>
    public static PortalResult<T> Refused<T>(PortalStatus status) => new(status);
}
""")
for n in ["ViewRfqPortalCommandHandler.cs", "DownloadRfqPortalAttachmentQueryHandler.cs", "SubmitRfqPortalBidCommandHandler.cs", "DeclineRfqPortalCommandHandler.cs"]:
    s = rd(n)
    s = re.sub(r"PortalResult<([\w]+)>\.Refused\(", r"PortalOutcome.Refused<\1>(", s)
    s = re.sub(r"PortalResult<([\w]+)>\.Success\(value: true\)", r"PortalOutcome.Success(value: true)", s)
    s = re.sub(r"PortalResult<([\w]+)>\.Success\(", r"PortalOutcome.Success(", s)
    wr(n, s)

# ---- LocalDisk and RfqLineWriter S4457 splits
sub("LocalDiskRfqAttachmentStore.cs", [
    ("""    public async Task<StoredRfqFile> SaveAsync(Guid? tenantId, Guid rfqId, byte[] content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        var relative""", """    public Task<StoredRfqFile> SaveAsync(Guid? tenantId, Guid rfqId, byte[] content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        return SaveCoreAsync(tenantId, rfqId, content, cancellationToken);
    }

    private async Task<StoredRfqFile> SaveCoreAsync(Guid? tenantId, Guid rfqId, byte[] content, CancellationToken cancellationToken)
    {
        var relative"""),
])
sub("RfqLineWriter.cs", [
    ("""    public async Task<RfqLine> AddLineAsync(Rfq rfq, int number, RfqLineInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(input);
        var line""", """    public Task<RfqLine> AddLineAsync(Rfq rfq, int number, RfqLineInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(input);
        return AddLineCoreAsync(rfq, number, input, cancellationToken);
    }

    private async Task<RfqLine> AddLineCoreAsync(Rfq rfq, int number, RfqLineInput input, CancellationToken cancellationToken)
    {
        var line"""),
])

# ---- RfqAssembler restructure
s = rd("RfqAssembler.cs")
a = s.index("    /// <summary>\n    /// Builds the full DTO of a request.")
b = s.index("    /// <summary>\n    /// Maps one bid with")
inst = s[a:b]
s = s[:a] + s[b:]
c = s.index("    /// <summary>\n    /// Resolves the display names")
s = s[:c] + inst + s[c:]
s = s.replace("        var ids = rows.Select(b => b.Id).ToList();", "        var ids = rows.ConvertAll(b => b.Id);")
s = s.replace("""    public async Task<IReadOnlyDictionary<Guid, string>> SupplierNamesAsync(IEnumerable<Guid> supplierIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplierIds);
        var ids = supplierIds.Distinct().ToList();""", """    public Task<IReadOnlyDictionary<Guid, string>> SupplierNamesAsync(IEnumerable<Guid> supplierIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplierIds);
        return SupplierNamesCoreAsync(supplierIds.Distinct().ToList(), cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> SupplierNamesCoreAsync(List<Guid> ids, CancellationToken cancellationToken)
    {""")
wr("RfqAssembler.cs", s)
print("done")
