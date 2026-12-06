import os
import re
import sys

ROOT = sys.argv[1]
HEADER = "// <copyright file=\"{0}\" company=\"Fattura Facile\">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n"


def words(name):
    return re.sub(r"(?<!^)(?=[A-Z])", " ", name).lower()


# (name, ns, doc, params)  param: "Type Name" optionally prefixed by "@2 " scale for FixedScaleDecimal
DTOS = [
    ("SupplierDto", "Suppliers", "A supplier as the procurement API answers it (Laravel \"SupplierResource\").",
     ["Guid Id", "string SupplierCode", "string CompanyName", "string? VatNumber", "string? FiscalCode", "string Status", "bool IsApprovedVendor", "string Rating",
      "decimal CreditLimit", "string Currency", "string? PaymentTermsCode", "string? Incoterms", "bool IsLocked", "Guid? ContactId", "Guid? SupplierCategoryId", "string QualificationStatus",
      "DateOnly? QualifiedAt", "DateOnly? QualificationReviewDate", "@2 decimal? OverReceiptTolerancePercent", "@2 decimal? PriceTolerancePercent", "DateTime? CreatedAt"]),
    ("SupplierPriceDto", "Catalogs", "A price break of a catalogue entry.",
     ["Guid Id", "string Currency", "@4 decimal MinQuantity", "@4 decimal UnitPrice", "DateOnly ValidFrom", "DateOnly? ValidTo"]),
    ("SupplierCatalogDto", "Catalogs", "A supplier catalogue entry with its price breaks (Laravel \"SupplierCatalogResource\").",
     ["Guid Id", "Guid SupplierId", "string SupplierPartNumber", "string? InternalSku", "string Name", "string? Description", "string Uom", "int LeadTimeDays",
      "@4 decimal MinimumOrderQuantity", "bool IsActive", "IReadOnlyList<SupplierPriceDto>? Prices"]),
    ("SupplierOfferDto", "Catalogs", "The best price of a supplier for a SKU at a quantity.",
     ["Guid SupplierId", "Guid SupplierCatalogId", "@4 decimal UnitPrice", "string Currency", "int LeadTimeDays", "@4 decimal MinQuantity"]),
    ("SupplierContractDto", "Contracts", "A supplier contract (Laravel \"SupplierContractResource\").",
     ["Guid Id", "string ContractNumber", "string Title", "string ContractType", "decimal TotalCommittedAmount", "decimal ConsumedAmount", "decimal? MinimumSpendAmount",
      "decimal AlertThresholdPercent", "string Currency", "DateOnly StartsAt", "DateOnly EndsAt", "string Status", "bool IsLocked", "Guid SupplierId", "DateTime? CreatedAt"]),
    ("SupplierContractLineDto", "Contracts", "A priced line of a framework agreement (Laravel \"SupplierContractLineResource\").",
     ["Guid Id", "Guid SupplierContractId", "Guid? SupplierCatalogId", "string Description", "string Uom", "@4 decimal UnitPrice", "@2 decimal TaxRate",
      "@4 decimal? CommittedQuantity", "@4 decimal ReleasedQuantity", "@4 decimal? RemainingQuantity", "DateOnly PriceValidFrom", "DateOnly? PriceValidTo"]),
    ("ContractBalanceAlertDto", "Contracts", "An alert on the balance of a framework agreement.", ["string Code", "string Severity"]),
    ("ContractBalanceLineDto", "Contracts", "The balance of a line of a framework agreement.",
     ["Guid LineId", "string Description", "@4 decimal UnitPrice", "@4 decimal? CommittedQuantity", "@4 decimal ReleasedQuantity", "@4 decimal? RemainingQuantity", "@2 decimal OrderedAmount"]),
    ("ContractBalanceDto", "Contracts", "The balance of a framework agreement: ceiling, ordered, received and invoiced amounts and the alerts.",
     ["Guid ContractId", "string Currency", "string Status", "@2 decimal CeilingAmount", "@2 decimal? MinimumSpendAmount", "@2 decimal OrderedAmount", "@2 decimal ReceivedAmount",
      "@2 decimal InvoicedAmount", "@2 decimal? RemainingCeiling", "@2 decimal? CeilingUsedPercent", "@2 decimal? MinimumShortfall", "@2 decimal? MinimumReachedPercent",
      "@2 decimal AlertThresholdPercent", "IReadOnlyList<ContractBalanceLineDto> Lines", "IReadOnlyList<ContractBalanceAlertDto> Alerts"]),
    ("CallOffResultDto", "Contracts", "The purchase order that a call-off of a framework agreement created.",
     ["Guid PurchaseOrderId", "string OrderNumber", "string Status", "Guid SupplierId", "string Currency", "@2 decimal TotalNet", "@2 decimal TotalGross", "Guid ContractId"]),
    ("SupplierDocumentDto", "Qualification", "A qualification document of a supplier (Laravel \"SupplierDocumentResource\").",
     ["Guid Id", "Guid SupplierId", "string DocumentType", "string? Reference", "DateOnly? IssuedAt", "DateOnly? ExpiresAt", "bool IsMandatory", "bool IsExpired", "Guid? AttachmentId", "string? Notes"]),
    ("SupplierPerformanceDto", "Qualification", "The performance metrics of a supplier over a period; a metric without data is null.",
     ["@2 decimal? OnTimeDeliveryRate", "@2 decimal? QualityAcceptanceRate", "@2 decimal? PriceCompetitivenessScore", "@2 decimal? OverallScore", "string? OverallRating", "int ReceiptLines", "int OrderLines"]),
    ("ComputedEvaluationDto", "Qualification", "The evaluation computed from the receipts and orders of a supplier.",
     ["Guid Id", "Guid SupplierId", "DateOnly EvaluationPeriodStart", "DateOnly EvaluationPeriodEnd", "@2 decimal OnTimeDeliveryRate", "@2 decimal QualityAcceptanceRate", "@2 decimal PriceCompetitivenessScore", "string OverallRating"]),
    ("SupplierEvaluationDto", "Qualification", "A supplier evaluation.",
     ["Guid Id", "Guid SupplierId", "DateOnly EvaluationPeriodStart", "DateOnly EvaluationPeriodEnd", "@2 decimal OnTimeDeliveryRate", "@2 decimal QualityAcceptanceRate", "@2 decimal PriceCompetitivenessScore",
      "string OverallRating", "bool IsApprovedVendor", "Guid EvaluatorUserId", "string? Comments", "DateTime? CreatedAt"]),
    ("SupplierScorecardDto", "Qualification", "A quarterly scorecard of a supplier (Laravel \"SupplierScorecardResource\").",
     ["Guid Id", "Guid SupplierId", "int Year", "int Quarter", "decimal OtifPercentage", "int DefectPpm", "decimal CostSavingsAmount", "decimal ComplianceScore", "string RiskLevel", "bool IsAvlActive",
      "[RawJson] string ScorecardData"]),
    ("ProcurementSettingsDto", "Settings", "The procurement settings of the tenant.",
     ["@2 decimal OverReceiptTolerancePercent", "@2 decimal UnderReceiptTolerancePercent", "@2 decimal PriceTolerancePercent", "@2 decimal PriceToleranceAmount", "bool BlockInvoiceOnMismatch",
      "string LandedCostClearingAccountCode", "string BudgetEnforcementPolicy", "bool AutoGeneratePurchaseSuggestions", "bool AutoConvertSuggestionsToDraftPo", "bool UseForecastDemand",
      "int ForecastExtraCoverDays", "int NcrPenaltyMinor", "int NcrPenaltyMajor", "int NcrPenaltyCritical"]),
    ("ApprovalTierDto", "Approvals", "An approval tier of a procurement approval matrix.",
     ["int TierLevel", "string ApproverType", "string ApproverValue", "@4 decimal? ThresholdMin", "@4 decimal? ThresholdMax", "string? Currency"]),
    ("ProcurementApprovalMatrixDto", "Approvals", "A procurement approval matrix with its tiers.",
     ["Guid Id", "string Name", "string? Target", "bool IsActive", "Guid? CostCenterId", "IReadOnlyList<ApprovalTierDto> Tiers"]),
    ("InvoiceApprovalTierDto", "Approvals", "An approval tier of a supplier invoice approval matrix.",
     ["int TierLevel", "string ApproverType", "string ApproverValue", "@4 decimal? ThresholdMin", "@4 decimal? ThresholdMax"]),
    ("InvoiceApprovalMatrixDto", "Approvals", "A supplier invoice approval matrix with its tiers.",
     ["Guid Id", "string Name", "bool IsActive", "Guid? CostCenterId", "IReadOnlyList<InvoiceApprovalTierDto> Tiers"]),
    ("SupplierInvoiceApprovalDto", "Approvals", "The approval state of a supplier invoice (Laravel \"InvoiceApprovalResource\").",
     ["Guid InvoiceId", "string ApprovalStatus", "bool IsPaymentBlocked", "Guid? CostCenterId", "Guid? WorkflowInstanceId", "DateTime? DecidedAt", "IReadOnlyList<ApprovalStepDto> Steps"]),
    ("ApprovalStepDto", "Approvals", "A step of the approval workflow of a supplier invoice.",
     ["Guid Id", "int TierLevel", "string? AssignedRole", "Guid? AssignedUserId", "string Status"]),
    ("SpendRowDto", "Analytics", "The spend of a supplier, category or cost center.",
     ["Guid? Key", "string? Label", "int Orders", "@2 decimal Spend"]),
    ("OpenOrderDto", "Analytics", "A purchase order with open quantities.",
     ["Guid PurchaseOrderId", "string? PoNumber", "Guid SupplierId", "string Status", "DateOnly? ExpectedDeliveryDate", "string Currency", "@2 decimal OpenValue", "bool IsOverdue"]),
    ("PriceVarianceDto", "Analytics", "The ordered value of a catalogue entry against its list price.",
     ["Guid SupplierCatalogId", "Guid SupplierId", "string? Description", "@4 decimal Quantity", "@2 decimal OrderedValue", "@2 decimal ListValue", "@2 decimal VarianceAmount", "@2 decimal VariancePercent"]),
    ("DocumentFlowNodeDto", "DocumentFlow", "A document of a procurement document flow.",
     ["string Key", "string Type", "Guid Id", "string? Number", "string? Status", "DateOnly? Date", "@2 decimal? Amount", "string? Currency", "Guid? SupplierId", "Guid? RunId", "bool IsAnchor"]),
    ("DocumentFlowEdgeDto", "DocumentFlow", "A link between two documents of a procurement document flow.", ["string From", "string To", "string Relation"]),
    ("DocumentFlowQuantitiesDto", "DocumentFlow", "The quantities of a document flow.",
     ["@4 decimal Ordered", "@4 decimal Received", "@4 decimal Invoiced", "@4 decimal Returned", "@4 decimal Remaining"]),
    ("DocumentFlowOrderDto", "DocumentFlow", "The quantities of a purchase order of a document flow.",
     ["Guid PurchaseOrderId", "string? PoNumber", "@4 decimal Ordered", "@4 decimal Received", "@4 decimal Invoiced", "@4 decimal Returned", "@4 decimal Remaining"]),
    ("DocumentFlowDto", "DocumentFlow", "The chain of documents around a purchase document.",
     ["DocumentFlowAnchorDto Anchor", "IReadOnlyList<DocumentFlowNodeDto> Nodes", "IReadOnlyList<DocumentFlowEdgeDto> Edges", "DocumentFlowQuantitiesDto Quantities", "IReadOnlyList<DocumentFlowOrderDto> Orders"]),
    ("DocumentFlowAnchorDto", "DocumentFlow", "The document a flow starts from.", ["string Type", "Guid Id"]),
    ("PriceCheckLineDto", "Analytics", "The price comparison of a supplier invoice line against its purchase order line.",
     ["string? Code", "string? Description", "@4 decimal? Quantity", "@4 decimal InvoicedUnitPrice", "Guid? PurchaseOrderLineId", "@4 decimal? OrderedUnitPrice", "@4 decimal? ListUnitPrice", "@4 decimal? VarianceAmount", "@2 decimal? VariancePercent", "string Status"]),
    ("PriceCheckDto", "Analytics", "The result of the price check of a supplier invoice against a purchase order.",
     ["Guid PurchaseOrderId", "@2 decimal TolerancePercent", "bool HasDifferences", "IReadOnlyList<PriceCheckLineDto> Lines"]),
]

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from dtos2 import DTOS2
DTOS = DTOS + DTOS2
for (name, ns, doc, params) in DTOS:
    out = HEADER.format(name + ".cs")
    uses = []
    body = []
    pdocs = []
    for p in params:
        attr = ""
        if p.startswith("@"):
            scale, p = p[1:].split(" ", 1)
            attr = "[property: FixedScaleDecimal(" + scale + ")] "
            uses.append("FatturaFacile.Application.Responses")
        elif p.startswith("[RawJson]"):
            p = p[len("[RawJson] "):]
            attr = "[property: JsonConverter(typeof(RawJsonStringConverter))] "
            uses.append("FatturaFacile.Application.Responses")
            uses.append("System.Text.Json.Serialization")
        typ, pname = p.rsplit(" ", 1)
        body.append("    " + attr + typ + " " + pname)
        pdocs.append("/// <param name=\"" + pname + "\">The " + words(pname) + ".</param>")
    uses += {"SrmSpendDto": ["FatturaFacile.Application.Buying.Analytics"], "SrmDashboardDto": [], "SrmRatingSampleDto": []}.get(name, [])
    uses = sorted(set(uses), key=lambda x: (not x.startswith("System"), x))
    out += "".join("using " + u + ";\n" for u in uses) + ("\n" if uses else "") + "namespace FatturaFacile.Application.Buying." + ns + ";\n\n"
    out += "/// <summary>\n/// " + doc + "\n/// </summary>\n" + "\n".join(pdocs) + "\n"
    out += "public sealed record " + name + "(\n" + ",\n".join(body) + ");\n"
    path = os.path.join(ROOT, "FatturaFacile.Application", "Buying", ns, name + ".cs")
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, "w", encoding="utf-8", newline="\n").write(out)
print(len(DTOS))
