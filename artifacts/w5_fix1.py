import re
base = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Domain\Buying" + "\\"
def sub(path, pairs):
    p = base + path
    s = open(p, encoding="utf-8").read()
    for a, b in pairs:
        if a not in s:
            print("MISSING", path, a[:60])
        s = s.replace(a, b)
    open(p, "w", encoding="utf-8").write(s)

# RequisitionStatuses
sub(r"Requisitions\RequisitionStatuses.cs", [
 ("""        status == Draft || status == BudgetExceededBlocked || (legacy && status == Rejected);""",
  """        StatusMatch.In(status, Draft, BudgetExceededBlocked) || (legacy && StatusMatch.Is(status, Rejected));"""),
 ("status is Approved or PartiallyConverted;", "StatusMatch.In(status, Approved, PartiallyConverted);"),
 ("status is Approved or Sourcing or PartiallyConverted;", "StatusMatch.In(status, Approved, Sourcing, PartiallyConverted);"),
])
# RfqStatuses
sub(r"Rfqs\RfqStatuses.cs", [
 ("status is Published or BiddingOpen or Issued;", "StatusMatch.In(status, Published, BiddingOpen, Issued);"),
 ("status == Draft;\n\n    /// <summary>Determines whether the RFQ can be published", "StatusMatch.Is(status, Draft);\n\n    /// <summary>Determines whether the RFQ can be published"),
 ("public static bool CanBePublished(string status) => status == Draft;", "public static bool CanBePublished(string status) => StatusMatch.Is(status, Draft);"),
 ("status is Published or BiddingOpen or Issued or UnderEvaluation;", "StatusMatch.In(status, Published, BiddingOpen, Issued, UnderEvaluation);"),
 ("status is Draft or Published or BiddingOpen or Issued or UnderEvaluation or Expired;", "StatusMatch.In(status, Draft, Published, BiddingOpen, Issued, UnderEvaluation, Expired);"),
])
# InvitationStatuses
sub(r"Rfqs\InvitationStatuses.cs", [
 ("status is not (Declined or AwardedFull or AwardedPartial or NotAwarded);", "!StatusMatch.In(status, Declined, AwardedFull, AwardedPartial, NotAwarded);"),
 ("status is Pending or Sent or Invited or Viewed;", "StatusMatch.In(status, Pending, Sent, Invited, Viewed);"),
 ("status is BidSubmittedStatus or BidRevised or BidReceived or BidAwarded or BidRejected;", "StatusMatch.In(status, BidSubmittedStatus, BidRevised, BidReceived, BidAwarded, BidRejected);"),
])
