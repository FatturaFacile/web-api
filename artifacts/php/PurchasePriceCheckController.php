final class PurchasePriceCheckController extends Controller
{
    public function __invoke(Request $request, PurchasePriceCheckService $checks, TenantContext $tenantContext): JsonResponse
    {
        $tenantId = $tenantContext->getTenantId();
        $validated = $request->validate([
            'purchase_order_id' => ['required', 'uuid', Rule::exists('purchase_orders', 'id')->where(fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))],
            'passive_invoice_id' => ['nullable', 'required_without:lines', 'uuid', Rule::exists('passive_invoices', 'id')->where(fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))],
            'date' => ['nullable', 'date'],
            'tolerance_percent' => ['nullable', 'numeric', 'min:0'],
            'lines' => ['nullable', 'array', 'min:1'],
            'lines.*.code' => ['nullable', 'string', 'max:100'],
            'lines.*.description' => ['nullable', 'string', 'max:1000'],
            'lines.*.quantity' => ['nullable', 'numeric'],
            'lines.*.unit_price' => ['required', 'numeric'],
        ]);
        $lines = $validated['lines'] ?? null;
        if ($lines !== null) {
            ksort($lines);
        }
        return response()->json($checks->check(
            PurchaseOrder::findOrFail($validated['purchase_order_id']),
            $lines === null ? null : array_values($lines),
            isset($validated['passive_invoice_id']) ? PassiveInvoice::findOrFail($validated['passive_invoice_id']) : null,
            bcadd((string) ($validated['tolerance_percent'] ?? '0'), '0', 2),
            $validated['date'] ?? null,
        ));
    }
}
