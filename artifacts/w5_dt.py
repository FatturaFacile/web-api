p = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Domain\Sales\DocumentTypes.cs"
s = open(p, encoding="utf-8").read()
s = s.replace('''    private static readonly Dictionary<string, string> DefaultPrefixes''', '''    /// <summary>
    /// The series (and the timeline type) of the purchase requisitions.
    /// </summary>
    public const string PurchaseRequisition = "purchase_requisition";

    /// <summary>
    /// The series (and the timeline type) of the requests for quotation.
    /// </summary>
    public const string Rfq = "rfq";

    private static readonly Dictionary<string, string> DefaultPrefixes''', 1)
s = s.replace('        [GoodsReceipt] = "GR-",\n', '        [GoodsReceipt] = "GR-",\n        [PurchaseRequisition] = "PR-",\n        [Rfq] = "RFQ-",\n', 1)
s = s.replace('        GoodsReceipt,\n    ];', '        GoodsReceipt,\n        PurchaseRequisition,\n        Rfq,\n    ];', 1)
open(p, "w", encoding="utf-8").write(s)
