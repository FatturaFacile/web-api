import os, sys
ROOT = sys.argv[1]
H = '// <copyright file="{0}" company="Fattura Facile">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n'

def write(name, body):
    p = os.path.join(ROOT, "FatturaFacile.Domain", "Buying", name + ".cs")
    os.makedirs(os.path.dirname(p), exist_ok=True)
    open(p, "w", encoding="utf-8", newline="\n").write(H.format(name + ".cs") + "namespace FatturaFacile.Domain.Buying;\n\n" + body)

def consts(name, doc, items, extra=""):
    b = "/// <summary>\n/// " + doc + "\n/// </summary>\npublic static class " + name + "\n{\n"
    for (cname, value, d) in items:
        b += "    /// <summary>\n    /// " + d + "\n    /// </summary>\n    public const string " + cname + " = \"" + value + "\";\n\n"
    b += "    /// <summary>\n    /// Gets every accepted code.\n    /// </summary>\n    public static IReadOnlyList<string> All { get; } = [" + ", ".join(i[0] for i in items) + "];\n"
    b += extra + "}\n"
    write(name, b)

consts("BuyingRatings", "The rating tiers of a supplier (A is the best).", [
    ("A", "A", "The best tier."), ("B", "B", "The second tier."), ("C", "C", "The third tier."), ("D", "D", "The worst tier.")],
    "\n    /// <summary>\n    /// Maps a score from 0 to 100 to its tier: 90 and above is A, 75 B, 60 C, anything lower D.\n    /// </summary>\n    /// <param name=\"score\">The score.</param>\n    /// <returns>The tier.</returns>\n    public static string FromScore(decimal score) => score switch\n    {\n        >= 90m => A,\n        >= 75m => B,\n        >= 60m => C,\n        _ => D,\n    };\n")
consts("BuyingBudgetPolicies", "How a purchase document is checked against the budget.", [
    ("Warning", "warning", "The overrun is only reported."), ("HardBlock", "hard_block", "The overrun blocks the document.")])
consts("SupplierContractTypes", "The types of a supplier contract.", [
    ("Framework", "framework", "A framework agreement."), ("ServiceLevel", "service_level", "A service level agreement."),
    ("Standard", "standard", "A standard contract."), ("Blanket", "blanket", "A blanket agreement.")])
consts("SupplierContractStatuses", "The statuses of a supplier contract.", [
    ("Draft", "draft", "Being prepared."), ("Active", "active", "In force."), ("Suspended", "suspended", "Temporarily suspended."),
    ("Expired", "expired", "Past its end date."), ("Closed", "closed", "Closed."), ("Terminated", "terminated", "Terminated early.")])
consts("SupplierQualificationStatuses", "The qualification statuses of a supplier (Laravel \"SupplierQualificationStatus\").", [
    ("Prospect", "prospect", "Not yet assessed."), ("InQualification", "in_qualification", "Being assessed."), ("Qualified", "qualified", "Qualified."),
    ("Conditional", "conditional", "Qualified with conditions."), ("Preferred", "preferred", "A preferred supplier."), ("Expired", "expired", "The qualification expired."),
    ("Suspended", "suspended", "Suspended."), ("Disqualified", "disqualified", "Disqualified."), ("Blacklisted", "blacklisted", "Blacklisted.")],
    "\n    /// <summary>\n    /// Determines whether a supplier in the status may receive orders: qualified, conditional or preferred.\n    /// </summary>\n    /// <param name=\"status\">The status.</param>\n    /// <returns><see langword=\"true\"/> when orders are allowed.</returns>\n    public static bool CanOrder(string status) => string.Equals(status, Qualified, StringComparison.Ordinal) || string.Equals(status, Conditional, StringComparison.Ordinal) || string.Equals(status, Preferred, StringComparison.Ordinal);\n")
consts("ApprovalTargets", "The document types an approval matrix governs. The values are the Laravel class names that \"approval_matrixes.target_entity_type\" stores.", [
    ("PurchaseOrder", "Modules\\Procurement\\Models\\PurchaseOrder", "Purchase orders."),
    ("PurchaseRequisition", "Modules\\Procurement\\Models\\PurchaseRequisition", "Purchase requisitions."),
    ("PassiveInvoice", "App\\Models\\PassiveInvoice", "Supplier (passive) invoices.")],
    "\n    /// <summary>\n    /// Gets the request keys of the procurement matrix targets and the document type each one governs.\n    /// </summary>\n    public static IReadOnlyDictionary<string, string> ProcurementKeys { get; } = new Dictionary<string, string>(StringComparer.Ordinal)\n    {\n        [\"purchase_order\"] = PurchaseOrder,\n        [\"purchase_requisition\"] = PurchaseRequisition,\n    };\n")
consts("SupplierStatuses", "The statuses of a supplier.", [
    ("Draft", "draft", "Being registered."), ("Active", "active", "Active."), ("Approved", "approved", "Approved vendor."),
    ("Suspended", "suspended", "Suspended."), ("Blocked", "blocked", "Blocked.")])
consts("SrmSortFields", "The fields the SRM scorecards can be sorted by.", [
    ("Score", "score", "The composite score."), ("Name", "name", "The supplier name."), ("OnTimeDeliveryRate", "on_time_delivery_rate", "The on-time delivery rate."),
    ("QualityAcceptanceRate", "quality_acceptance_rate", "The quality acceptance rate."), ("PriceCompetitivenessScore", "price_competitiveness_score", "The price competitiveness score."),
    ("InvoiceAccuracyRate", "invoice_accuracy_rate", "The invoice accuracy rate."), ("RfqResponsivenessRate", "rfq_responsiveness_rate", "The quotation responsiveness rate.")])
