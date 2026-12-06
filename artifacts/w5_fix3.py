base = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\Buying" + "\\"


def edit(path, pairs):
    p = base + path
    s = open(p, encoding="utf-8").read()
    for a, b in pairs:
        if a not in s:
            print("MISSING", path, a[:70])
        s = s.replace(a, b)
    open(p, "w", encoding="utf-8").write(s)


edit(r"Requisitions\SaveRequisitionCommandHandler.cs", [
    ("""        requisition.Revise(
            command.Title.HasValue ? command.Title.Value : requisition.Title,
            command.DepartmentId.HasValue ? command.DepartmentId.Value : requisition.DepartmentId,
            command.CostCenterId.HasValue ? command.CostCenterId.Value : requisition.CostCenterId,
            command.ProjectId.HasValue ? command.ProjectId.Value : requisition.ProjectId,
            command.Urgency.Value ?? requisition.Urgency,
            command.RequestedDeliveryDate.HasValue ? command.RequestedDeliveryDate.Value ?? requisition.RequestedDeliveryDate : requisition.RequestedDeliveryDate ?? fallbackDelivery,
            command.EconomicJustification.HasValue ? command.EconomicJustification.Value : requisition.EconomicJustification,
            command.Currency.Value ?? requisition.Currency,
            command.Notes.HasValue ? command.Notes.Value : requisition.Notes);""",
     """        requisition.Revise(new RequisitionHeader(
            command.Title.HasValue ? command.Title.Value : requisition.Title,
            command.DepartmentId.HasValue ? command.DepartmentId.Value : requisition.DepartmentId,
            command.CostCenterId.HasValue ? command.CostCenterId.Value : requisition.CostCenterId,
            command.ProjectId.HasValue ? command.ProjectId.Value : requisition.ProjectId,
            command.Urgency.Value ?? requisition.Urgency,
            command.RequestedDeliveryDate.HasValue ? command.RequestedDeliveryDate.Value ?? requisition.RequestedDeliveryDate : requisition.RequestedDeliveryDate ?? fallbackDelivery,
            command.EconomicJustification.HasValue ? command.EconomicJustification.Value : requisition.EconomicJustification,
            command.Currency.Value ?? requisition.Currency,
            command.Notes.HasValue ? command.Notes.Value : requisition.Notes));"""),
])

edit(r"Requisitions\RequisitionLineWriter.cs", [
    ("""            line.SetDetails(
                itemType,
                input.CatalogItemId,
                input.SupplierCatalogId ?? resolved?.SupplierCatalogId,
                input.SuggestedSupplierId ?? resolved?.SuggestedSupplierId,
                !string.IsNullOrWhiteSpace(input.UnitOfMeasure) ? input.UnitOfMeasure.Trim() : resolved?.UnitOfMeasure ?? "PCS",
                unitPrice,
                lineTotal,
                input.CostCenterId,
                input.ProjectId);""",
     """            line.SetDetails(new RequisitionLineDetails(
                itemType,
                input.CatalogItemId,
                input.SupplierCatalogId ?? resolved?.SupplierCatalogId,
                input.SuggestedSupplierId ?? resolved?.SuggestedSupplierId,
                !string.IsNullOrWhiteSpace(input.UnitOfMeasure) ? input.UnitOfMeasure.Trim() : resolved?.UnitOfMeasure ?? "PCS",
                unitPrice,
                lineTotal,
                input.CostCenterId,
                input.ProjectId));"""),
])

edit(r"Requisitions\DeleteRequisitionCommandHandler.cs", [
    ("requisition.Status != RequisitionStatuses.Draft", "!StatusMatch.Is(requisition.Status, RequisitionStatuses.Draft)"),
    ("using FatturaFacile.Domain.Buying.Requisitions;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Buying.Requisitions;"),
])
edit(r"Requisitions\DecideRequisitionCommandHandler.cs", [
    ("requisition.Status != RequisitionStatuses.PendingApproval", "!StatusMatch.Is(requisition.Status, RequisitionStatuses.PendingApproval)"),
    ("l.Action == RequisitionApprovalLog.Approved && l.ApproverUserId == actor", "StatusMatch.Is(l.Action, RequisitionApprovalLog.Approved) && l.ApproverUserId == actor"),
    ("using FatturaFacile.Domain.Buying.Requisitions;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Buying.Requisitions;"),
])
edit(r"Requisitions\CancelRequisitionCommandHandler.cs", [
    ("requisition.Status is RequisitionStatuses.Converted or RequisitionStatuses.Ordered or RequisitionStatuses.Cancelled", "StatusMatch.In(requisition.Status, RequisitionStatuses.Converted, RequisitionStatuses.Ordered, RequisitionStatuses.Cancelled)"),
    ("using FatturaFacile.Domain.Buying.Requisitions;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Buying.Requisitions;"),
])
edit(r"Requisitions\ListRequisitionsQueryHandler.cs", [
    ("r.Status == RequisitionStatuses.PendingApproval", "r.Status == RequisitionStatuses.PendingApproval"),
    ("l.Action == RequisitionApprovalLog.Approved && l.ApproverUserId == actor", "l.Action == RequisitionApprovalLog.Approved && l.ApproverUserId == actor"),
])
