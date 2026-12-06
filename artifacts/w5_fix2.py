base = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Domain\Buying" + "\\"


def rd(p):
    return open(base + p, encoding="utf-8").read()


def wr(p, s):
    open(base + p, "w", encoding="utf-8").write(s)


def cut(s, start_marker, end_marker, replacement):
    i = s.index(start_marker)
    j = s.index(end_marker, i)
    return s[:i] + replacement + s[j:]


p = r"Requisitions\PurchaseRequisition.cs"
s = rd(p)
s = cut(s, "    /// <summary>\n    /// Replaces the header fields.", "    /// <summary>\n    /// Stores the estimated total.", """    /// <summary>
    /// Replaces the header fields (a blocked or rejected requisition goes back to draft).
    /// </summary>
    /// <param name="header">The header fields.</param>
    public void Revise(RequisitionHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        EconomicJustification = CatalogText.Optional(header.Justification, TextMaxLength, nameof(header));
        var trimmed = (header.Title ?? string.Empty).Trim();
        if (trimmed.Length == 0)
        {
            trimmed = EconomicJustification is { Length: > 0 } text ? text[..Math.Min(120, text.Length)] : RequisitionNumber;
        }

        Title = CatalogText.Required(trimmed, TitleMaxLength, nameof(header));
        DepartmentId = header.DepartmentId;
        CostCenterId = header.CostCenterId;
        ProjectId = header.ProjectId;
        Urgency = CatalogText.Required(header.Urgency, 50, nameof(header));
        RequestedDeliveryDate = header.DeliveryDate;
        Currency = CatalogText.Required(header.Currency, 3, nameof(header)).ToUpperInvariant();
        Notes = CatalogText.Optional(header.Notes, TextMaxLength, nameof(header));
        if (StatusMatch.In(Status, RequisitionStatuses.BudgetExceededBlocked, RequisitionStatuses.Rejected))
        {
            Status = RequisitionStatuses.Draft;
            BudgetCheckSnapshot = null;
            BudgetWarningAcknowledged = false;
        }
    }

""")
s = s.replace("if (status == RequisitionStatuses.Converted)", "if (StatusMatch.Is(status, RequisitionStatuses.Converted))")
wr(p, s)

p = r"Requisitions\PurchaseRequisitionLine.cs"
s = rd(p)
s = cut(s, "    /// <summary>\n    /// Sets the item and pricing details.", "    /// <summary>\n    /// Adds a converted quantity", """    /// <summary>
    /// Sets the item and pricing details.
    /// </summary>
    /// <param name="details">The details.</param>
    public void SetDetails(RequisitionLineDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        ItemType = details.ItemType;
        CatalogItemId = details.CatalogItemId;
        SupplierCatalogId = details.SupplierCatalogId;
        SuggestedSupplierId = details.SuggestedSupplierId;
        UnitOfMeasure = CatalogText.Required(details.UnitOfMeasure, 32, nameof(details));
        EstimatedUnitPrice = details.UnitPrice;
        EstimatedLineTotal = details.LineTotal;
        CostCenterId = details.CostCenterId;
        ProjectId = details.ProjectId;
    }

""")
s = s.replace("SourcingStatus = ConversionStatus == RequisitionLineStatuses.FullyConverted ? RequisitionLineStatuses.Ordered : RequisitionLineStatuses.PartiallyOrdered;",
              "SourcingStatus = StatusMatch.Is(ConversionStatus, RequisitionLineStatuses.FullyConverted) ? RequisitionLineStatuses.Ordered : RequisitionLineStatuses.PartiallyOrdered;")
s = cut(s, "        QuantityQuoted = Math.Max(0m, QuantityQuoted - quantity);", "    }\n\n    /// <summary>\n    /// Marks the quoted", """        QuantityQuoted = Math.Max(0m, QuantityQuoted - quantity);
        if (QuantityOrdered >= Quantity)
        {
            SourcingStatus = RequisitionLineStatuses.Ordered;
        }
        else
        {
            SourcingStatus = QuantityQuoted > 0m ? RequisitionLineStatuses.InQuotation : RequisitionLineStatuses.Open;
        }
""")
wr(p, s)

p = r"Requisitions\RequisitionLineStatuses.cs"
s = rd(p)
s = cut(s, "        if (converted <= 0m)", "    }\n}", "        return converted <= 0m ? Unconverted : converted >= requested ? FullyConverted : PartiallyConverted;\n")
wr(p, s)

p = r"Rfqs\EvaluationWeights.cs"
s = rd(p)
s = cut(s, "        if (string.IsNullOrWhiteSpace(json))", "        return map is null", "        var map = string.IsNullOrWhiteSpace(json) ? null : System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, int>>(json);\n")
wr(p, s)

p = r"Rfqs\Rfq.cs"
s = rd(p)
s = cut(s, "    /// <summary>\n    /// Replaces the header fields.", "    /// <summary>\n    /// Links the RFQ", """    /// <summary>
    /// Replaces the header fields.
    /// </summary>
    /// <param name="header">The header fields.</param>
    public void Revise(RfqHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        Title = CatalogText.Required(header.Title, 255, nameof(header));
        Description = CatalogText.Optional(header.Description, 5000, nameof(header));
        Currency = CatalogText.Required(header.Currency, 3, nameof(header)).ToUpperInvariant();
        Incoterms = CatalogText.Optional(header.Incoterms, 16, nameof(header));
        SubmissionDeadline = header.Deadline;
        ResponseDeadline = DateOnly.FromDateTime(header.Deadline);
        ExpectedDeliveryDate = header.ExpectedDelivery;
        EvaluationWeightsJson = header.Weights.ToJson();
        SealedBidding = header.SealedBidding;
        CostCenterId = header.CostCenterId;
        Notes = CatalogText.Optional(header.Notes, 2000, nameof(header));
    }

""")
s = s.replace("SealedBidding && Status is not (RfqStatuses.Draft or RfqStatuses.Awarded or RfqStatuses.Cancelled) && now < EffectiveDeadline();",
              "SealedBidding && !StatusMatch.In(Status, RfqStatuses.Draft, RfqStatuses.Awarded, RfqStatuses.Cancelled) && now < EffectiveDeadline();")
s = s.replace("if (Status is RfqStatuses.UnderEvaluation or RfqStatuses.Expired)", "if (StatusMatch.In(Status, RfqStatuses.UnderEvaluation, RfqStatuses.Expired))")
wr(p, s)

p = r"Rfqs\RfqLine.cs"
s = rd(p)
s = cut(s, "    /// <summary>\n    /// Sets the optional details.", "    /// <summary>\n    /// Records the award", """    /// <summary>
    /// Sets the optional details.
    /// </summary>
    /// <param name="details">The details.</param>
    public void SetDetails(RfqLineDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        PurchaseRequisitionLineId = details.RequisitionLineId;
        ItemId = details.ItemId;
        CustomItemCode = CatalogText.Optional(details.CustomItemCode, 100, nameof(details));
        InternalSku = CatalogText.Optional(details.Sku, 100, nameof(details)) ?? CustomItemCode;
        TechnicalSpecifications = CatalogText.Optional(details.Specifications, 5000, nameof(details));
        Uom = CatalogText.Required(details.Uom, 20, nameof(details));
        TargetUnitPrice = details.TargetUnitPrice;
        RequiredByDate = details.RequiredBy;
    }

""")
wr(p, s)

p = r"Rfqs\RfqInvitation.cs"
s = rd(p)
s = s.replace("if (Status is InvitationStatuses.Pending or InvitationStatuses.Sent or InvitationStatuses.Invited)", "if (StatusMatch.In(Status, InvitationStatuses.Pending, InvitationStatuses.Sent, InvitationStatuses.Invited))")
wr(p, s)
