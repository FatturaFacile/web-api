import re

R = "C:/Users/david/source/repos/FatturaFacile.Api.w2/FatturaFacile.Infrastructure/Buying/"


def rep(path, old, nw):
    t = open(path, encoding="utf-8").read()
    if old not in t:
        raise SystemExit("missing: " + old[:80])
    open(path, "w", encoding="utf-8", newline="\n").write(t.replace(old, nw, 1))


f = R + "EfBuyingFigures.cs"
rep(f, "var receiptIds = receipts.Select(r => r.Id).ToList();", "var receiptIds = receipts.ConvertAll(r => r.Id);")
rep(f, ".Select(i => i.MatchStatus!)", ".Select(i => i.MatchStatus)")
rep(f, "var ids = orders.Select(o => o.Id).ToList();", "var ids = orders.ConvertAll(o => o.Id);")
rep(f, """    public async Task<DocumentFlowRows?> FlowAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        Guid? orderId = type switch""", """    public Task<DocumentFlowRows?> FlowAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        return FlowCoreAsync(type, id, cancellationToken);
    }

    private async Task<DocumentFlowRows?> FlowCoreAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        var orderId = type switch""")
rep(f, """                o.ExchangeRate,
                null,
                null,
                [.. byOrder[o.Id].Select(i => new BuyingOrderLineFigure(i.Id, null, null, i.Description, i.Quantity, 0m, i.QuantityReceived, 0m, 0m, i.UnitPrice, null, i.QuantityReceived >= i.Quantity))])),""", """                o.ExchangeRate,
                SupplierContractId: null,
                CostCenterId: null,
                [.. byOrder[o.Id].Select(i => new BuyingOrderLineFigure(i.Id, SupplierCatalogId: null, SupplierContractLineId: null, i.Description, i.Quantity, QuantityCancelled: 0m, i.QuantityReceived, QuantityInvoiced: 0m, QuantityReturned: 0m, i.UnitPrice, ListUnitPrice: null, i.QuantityReceived >= i.Quantity))])),""")
rep(R + "EfSupplierInvoiceApprovals.cs", "i.CostCenterId, i.ApprovalWorkflowInstanceId, i.ApprovalDecidedAt, false))", "i.CostCenterId, i.ApprovalWorkflowInstanceId, i.ApprovalDecidedAt, IsPaymentBlocked: false))")
print("ok")
