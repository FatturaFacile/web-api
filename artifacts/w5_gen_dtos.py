import os

root = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\Buying\Rfqs" + "\\"
os.makedirs(root, exist_ok=True)

HEAD = "// <copyright file=\"{n}.cs\" company=\"Fattura Facile\">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n"


def pascal_doc(name):
    return name


def record(name, doc, fields, usings=(), base=""):
    lines = [HEAD.format(n=name)]
    for u in usings:
        lines.append("using %s;\n" % u)
    if usings:
        lines.append("\n")
    lines.append("namespace FatturaFacile.Application.Buying.Rfqs;\n\n")
    lines.append("/// <summary>\n/// %s\n/// </summary>\n" % doc)
    for t, n, d in fields:
        lines.append("/// <param name=\"%s\">%s</param>\n" % (n, d))
    sig = ",\n    ".join("%s %s" % (t, n) for t, n, d in fields)
    lines.append("public sealed record %s(\n    %s)%s;\n" % (name, sig, base))
    open(root + name + ".cs", "w", encoding="utf-8").write("".join(lines))


G = "Guid"
record("RfqLineDto", "A line of a request for quotation.", [
    (G, "Id", "The line identifier."), ("int", "LineNumber", "The position."),
    (G + "?", "PurchaseRequisitionLineId", "The requisition line it comes from."),
    (G + "?", "ItemId", "The catalog item."), ("string?", "CustomItemCode", "The free item code."),
    ("string?", "InternalSku", "The internal SKU."), ("string", "Description", "The description."),
    ("string?", "TechnicalSpecifications", "The specifications."), ("decimal", "Quantity", "The quantity."),
    ("string", "Uom", "The unit of measure."), ("decimal?", "TargetUnitPrice", "The target price."),
    ("DateOnly?", "RequiredByDate", "The required date."), (G + "?", "AwardedSupplierId", "The supplier it was awarded to."),
    (G + "?", "AwardedBidLineId", "The winning bid line."), (G + "?", "GeneratedPurchaseOrderId", "The purchase order generated.")])
record("RfqInvitationDto", "A supplier invited to a request for quotation (the access token is never exposed).", [
    (G, "Id", "The invitation identifier."), (G, "SupplierId", "The supplier contact."),
    ("string?", "SupplierName", "The supplier name."), ("string", "Status", "The invitation status."),
    ("DateTime?", "InvitedAt", "When the invitation was sent."), ("DateTime?", "TokenExpiresAt", "When the portal link expires."),
    ("DateTime?", "FirstViewedAt", "When the supplier first opened the portal."), ("DateTime?", "SubmittedAt", "When the bid was submitted."),
    ("string?", "DeclinedReason", "Why the supplier declined.")])
record("RfqBidLineDto", "A line of a supplier bid.", [
    (G, "Id", "The bid line identifier."), (G, "RfqLineId", "The request line."), ("bool", "IsNoBid", "Whether the supplier declined the line."),
    ("decimal", "Quantity", "The quantity."), ("decimal", "UnitPrice", "The unit price."), ("decimal", "DiscountPercent", "The discount."),
    ("decimal", "NetUnitPrice", "The unit price after discount."), ("decimal", "TaxRate", "The tax rate."),
    ("decimal", "LineTotalNet", "The net line total."), ("int?", "LeadTimeDays", "The lead time."),
    ("DateOnly?", "PromisedDeliveryDate", "The promised delivery."), ("string?", "SupplierNotes", "The notes."),
    ("decimal?", "LineWeightedScore", "The line score."), ("bool", "IsAwarded", "Whether the line was awarded.")])
record("RfqBidDto", "A supplier bid (supplier quote) with its lines.", [
    (G, "Id", "The bid identifier."), (G, "RfqId", "The request."), (G, "SupplierId", "The supplier contact."),
    ("string?", "SupplierName", "The supplier name."), (G, "InvitationId", "The invitation."),
    ("string?", "QuoteReference", "The supplier reference."), ("DateOnly", "QuoteDate", "The quote date."),
    ("DateOnly?", "ValidUntil", "The validity."), ("string", "Currency", "The bid currency."),
    ("decimal", "ExchangeRateToRfq", "The rate to the request currency."), ("int", "PaymentTermsDays", "The payment terms."),
    ("string?", "Incoterms", "The Incoterms."), ("decimal", "ShippingCost", "The shipping."),
    ("decimal", "CustomsDutyPercent", "The duty percentage."), ("decimal", "InsuranceCost", "The insurance."),
    ("decimal", "OtherLandedCharges", "The other charges."), ("decimal", "FinancingCost", "The financing cost."),
    ("decimal", "TotalCostOfOwnership", "The total cost of ownership."), ("int?", "LeadTimeDays", "The lead time."),
    ("string", "Status", "The bid status."), ("decimal", "TotalAmount", "The total."), ("decimal", "TotalNetAmount", "The net total."),
    ("decimal", "TotalLandedCost", "The landed cost."), ("decimal?", "WeightedOverallScore", "The weighted score."),
    ("string?", "Notes", "The notes."), ("DateTime?", "SubmittedAt", "When it was submitted."),
    ("string?", "QuoteAttachmentFileName", "The attached quote file."),
    ("IReadOnlyList<RfqBidLineDto>", "Lines", "The bid lines.")])
record("RfqAttachmentDto", "A file attached to a request for quotation.", [
    (G, "Id", "The attachment identifier."), (G, "RfqId", "The request."), ("string", "FileName", "The file name."),
    ("string", "MimeType", "The media type."), ("long", "FileSizeBytes", "The size."), ("string", "Sha256Hash", "The SHA-256 hash."),
    ("bool", "IsVisibleToSuppliers", "Whether suppliers can download it."), ("DateTime", "CreatedAt", "When it was uploaded.")])
record("RfqDto", "A request for quotation with its lines, invitations and attachments.", [
    (G, "Id", "The identifier."), (G + "?", "TenantId", "The tenant."), ("string", "RfqNumber", "The number."),
    ("string", "Title", "The title."), ("string?", "Description", "The description."),
    (G + "?", "PurchaseRequisitionId", "The originating requisition."), ("string", "Status", "The status."),
    ("DateOnly?", "IssueDate", "The issue date."), ("DateOnly", "ResponseDeadline", "The response deadline."),
    ("DateTime?", "SubmissionDeadline", "The exact submission deadline."), ("DateOnly?", "ExpectedDeliveryDate", "The expected delivery."),
    ("string", "Currency", "The currency."), ("string?", "Incoterms", "The Incoterms."),
    ("IReadOnlyDictionary<string, int>", "EvaluationWeights", "The evaluation weights."), ("bool", "SealedBidding", "Whether bids are sealed until the deadline."),
    (G + "?", "BuyerUserId", "The buyer."), (G + "?", "CostCenterId", "The cost center."), ("string?", "AwardMode", "The award mode."),
    (G + "?", "AwardedSupplierId", "The single awarded supplier."), (G + "?", "AwardedQuoteId", "The single awarded bid."),
    (G + "?", "PurchaseOrderId", "The single purchase order."), ("DateTime?", "AwardedAt", "When it was awarded."),
    ("string?", "Notes", "The notes."), ("DateTime", "CreatedAt", "When it was created."), ("DateTime", "UpdatedAt", "When it was last changed.")],
    base="\n{\n    /// <summary>Gets the lines.</summary>\n    public IReadOnlyList<RfqLineDto> Lines { get; init; } = [];\n\n    /// <summary>Gets the invited suppliers.</summary>\n    public IReadOnlyList<RfqInvitationDto> Invitations { get; init; } = [];\n\n    /// <summary>Gets the attachments.</summary>\n    public IReadOnlyList<RfqAttachmentDto> Attachments { get; init; } = [];\n}")
record("RfqComparisonRowDto", "A bid row of the comparison with its scores.", [
    (G, "BidId", "The bid."), (G, "SupplierId", "The supplier."), ("string?", "SupplierName", "The supplier name."),
    ("string", "Status", "The bid status."), ("decimal", "TotalNetAmount", "The net total in the request currency."),
    ("decimal", "TotalLandedCost", "The landed cost."), ("decimal", "TotalCostOfOwnership", "The cost of ownership."),
    ("int?", "LeadTimeDays", "The lead time."), ("int", "PaymentTermsDays", "The payment terms."),
    ("decimal", "PriceScore", "The price score (0-100)."), ("decimal", "LeadTimeScore", "The lead time score."),
    ("decimal", "RatingScore", "The supplier rating score."), ("decimal", "PaymentScore", "The payment terms score."),
    ("decimal", "WeightedScore", "The weighted score."), ("int", "Rank", "The rank, 1 being the best.")])
record("RfqComparisonDto", "The side-by-side comparison of the bids of a request.", [
    (G, "RfqId", "The request."), ("string", "Currency", "The request currency."),
    ("IReadOnlyDictionary<string, int>", "Weights", "The evaluation weights."),
    ("IReadOnlyList<RfqComparisonRowDto>", "Bids", "The ranked bids.")])
record("RfqMatrixCellDto", "The price offered by a supplier for a request line.", [
    (G, "SupplierId", "The supplier."), (G + "?", "BidLineId", "The bid line."), ("bool", "IsNoBid", "Whether the supplier declined the line."),
    ("decimal?", "NetUnitPrice", "The net unit price in the request currency."), ("int?", "LeadTimeDays", "The lead time."),
    ("bool", "IsBestPrice", "Whether this is the lowest price of the line."), ("bool", "IsAwarded", "Whether the line was awarded.")])
record("RfqMatrixRowDto", "A request line with the offers of the suppliers.", [
    (G, "RfqLineId", "The request line."), ("string", "Description", "The description."), ("decimal", "Quantity", "The quantity."),
    ("decimal?", "TargetUnitPrice", "The target price."), ("IReadOnlyList<RfqMatrixCellDto>", "Cells", "The offers.")])
record("RfqMatrixDto", "The line-by-supplier price matrix of a request.", [
    (G, "RfqId", "The request."), ("IReadOnlyList<RfqMatrixRowDto>", "Rows", "The lines.")])
record("RfqInviteTokenDto", "The portal access of an invited supplier, returned once when the request is published.", [
    (G, "SupplierId", "The supplier."), ("string?", "SupplierName", "The supplier name."),
    ("string", "AccessToken", "The portal token (only its hash is stored)."), ("DateTime", "ExpiresAt", "When the link expires.")])
record("RfqPublishResult", "The outcome of publishing a request.", [
    ("RfqDto", "Rfq", "The published request."), ("IReadOnlyList<RfqInviteTokenDto>", "Invitations", "The portal tokens, shown once.")])
record("RfqAttachmentFile", "The content of an attachment to download.", [
    ("byte[]", "Content", "The bytes."), ("string", "FileName", "The file name."), ("string", "MimeType", "The media type.")])
record("RfqPortalDto", "The supplier portal view of a request.", [
    (G, "RfqId", "The request."), ("string", "RfqNumber", "The number."), ("string", "Title", "The title."), ("string?", "Description", "The description."),
    ("string", "Status", "The status."), ("string", "Currency", "The currency."), ("string?", "Incoterms", "The Incoterms."),
    ("DateTime", "Deadline", "The submission deadline."), ("DateOnly?", "ExpectedDeliveryDate", "The expected delivery."),
    ("string", "InvitationStatus", "The invitation status."), ("IReadOnlyList<RfqLineDto>", "Lines", "The lines."),
    ("IReadOnlyList<RfqAttachmentDto>", "Attachments", "The attachments visible to suppliers."), ("RfqBidDto?", "Bid", "The bid already submitted.")])
record("RfqLineInput", "A request line as sent by the client.", [
    (G + "?", "RequisitionLineId", "The requisition line."), (G + "?", "ItemId", "The catalog item."), ("string?", "CustomItemCode", "The free item code."),
    ("string?", "Sku", "The internal SKU."), ("string?", "Description", "The description."), ("decimal?", "Quantity", "The quantity."),
    ("string?", "Uom", "The unit of measure."), ("decimal?", "TargetUnitPrice", "The target price."),
    ("string?", "Specifications", "The specifications."), ("DateOnly?", "RequiredBy", "The required date.")])
record("RfqBidLineInput", "A bid line as sent by the client.", [
    (G, "RfqLineId", "The request line."), ("bool", "IsNoBid", "Whether the supplier declines the line."),
    ("decimal?", "UnitPrice", "The unit price."), ("decimal?", "DiscountPercent", "The discount."), ("decimal?", "TaxRate", "The tax rate."),
    ("int?", "LeadTimeDays", "The lead time."), ("DateOnly?", "PromisedDeliveryDate", "The promised delivery."), ("string?", "Notes", "The notes.")])
record("RfqBidInput", "A bid as sent by the client.", [
    ("string?", "QuoteReference", "The supplier reference."), ("DateOnly?", "QuoteDate", "The quote date."), ("DateOnly?", "ValidUntil", "The validity."),
    ("string?", "Currency", "The bid currency."), ("decimal?", "ExchangeRateToRfq", "The rate to the request currency."),
    ("int?", "PaymentTermsDays", "The payment terms."), ("string?", "Incoterms", "The Incoterms."), ("decimal?", "ShippingCost", "The shipping."),
    ("decimal?", "CustomsDutyPercent", "The duty percentage."), ("decimal?", "InsuranceCost", "The insurance."),
    ("decimal?", "OtherLandedCharges", "The other charges."), ("int?", "LeadTimeDays", "The lead time."), ("string?", "Notes", "The notes."),
    ("IReadOnlyList<RfqBidLineInput>?", "Lines", "The bid lines.")])
record("RfqAwardAllocation", "The supplier a request line is awarded to.", [
    (G, "RfqLineId", "The request line."), (G, "SupplierId", "The supplier.")])
record("PortalResult<T>", "The outcome of a supplier portal call: the value, or why the token was refused.", [
    ("PortalStatus", "Status", "The outcome."), ("T?", "Value", "The value when the call succeeded.")])
open(root + "PortalStatus.cs", "w", encoding="utf-8").write(HEAD.format(n="PortalStatus") + """namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Why a supplier portal call was refused.
/// </summary>
public enum PortalStatus
{
    /// <summary>The call succeeded.</summary>
    Ok,

    /// <summary>The token is unknown (HTTP 401).</summary>
    InvalidToken,

    /// <summary>The link expired or the request is closed (HTTP 410).</summary>
    Gone,
}
""")
# generic record filename must be PortalResult.cs
os.replace(root + "PortalResult<T>.cs", root + "PortalResult.cs") if os.path.exists(root + "PortalResult<T>.cs") else None
print("ok")
