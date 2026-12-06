base = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\Buying\Rfqs" + "\\"


def rd(n):
    return open(base + n, encoding="utf-8", newline="").read()


def wr(n, s):
    open(base + n, "w", encoding="utf-8", newline="").write(s)


s = rd("RfqDto.cs")
i = s.rstrip().rfind("};")
s = s[:i] + "}" + s[i + 2:]
wr("RfqDto.cs", s)

s = rd("AwardRfqCommandHandler.cs")
s = s.replace("""        (Guid?, Guid?, Guid?) single = created.Count == 1 ? (picks[0].Bid.SupplierId, picks[0].Bid.Id, created.Values.First().Id) : (null, null, null);
        var (singleSupplier, singleBid, singleOrder) = single;""".replace("\n", "\r\n") if "\r\n" in s else """        (Guid?, Guid?, Guid?) single = created.Count == 1 ? (picks[0].Bid.SupplierId, picks[0].Bid.Id, created.Values.First().Id) : (null, null, null);
        var (singleSupplier, singleBid, singleOrder) = single;""",
              """        (Guid? singleSupplier, Guid? singleBid, Guid? singleOrder) = created.Count == 1 ? (picks[0].Bid.SupplierId, picks[0].Bid.Id, created.Values.First().Id) : (null, null, null);""")
nl = "\r\n" if "\r\n" in s else "\n"
old = nl.join(["        if (awarded == 0)", "        {", "            return InvitationStatuses.NotAwarded;", "        }", "", "        return awarded == lineCount ? InvitationStatuses.AwardedFull : InvitationStatuses.AwardedPartial;"])
new = nl.join(["        return awarded switch", "        {", "            0 => InvitationStatuses.NotAwarded,", "            _ when awarded == lineCount => InvitationStatuses.AwardedFull,", "            _ => InvitationStatuses.AwardedPartial,", "        };"])
if old not in s:
    print("MISSING outcome")
s = s.replace(old, new)
wr("AwardRfqCommandHandler.cs", s)

s = rd("LocalDiskRfqAttachmentStore.cs")
nl = "\r\n" if "\r\n" in s else "\n"
a = s.index("    private async Task<StoredRfqFile> SaveCoreAsync")
b = s.index("    /// <inheritdoc/>", a)
block = s[a:b]
s = s[:a] + s[b:]
c = s.index("    private string? Resolve")
s = s[:c] + block + s[c:]
wr("LocalDiskRfqAttachmentStore.cs", s)

s = rd("RfqAssembler.cs")
s = s.replace("SupplierNamesCoreAsync(supplierIds.Distinct().ToList(), cancellationToken)", "SupplierNamesCoreAsync([.. supplierIds.Distinct()], cancellationToken)")
wr("RfqAssembler.cs", s)
print("ok")
