final class ProcurementOperationsController extends Controller
{
    public function sendOrder(string $id, PurchaseOrderLifecycleService $lifecycle): JsonResponse
    {
        return response()->json(new PurchaseOrderResource($lifecycle->markSent(PurchaseOrder::query()->findOrFail($id))));
    }
    public function inspect(InspectGoodsReceiptRequest $request, string $id, QualityInspectionService $inspections): JsonResponse
    {
        $results = $request->validated('results');
        $receipt = $inspections->inspect(PurchaseReceipt::query()->findOrFail($id), $results, (string) $this->actorId($request));
        return response()->json(new PurchaseReceiptResource($receipt->load('lines')));
    }
    public function creditNote(ProcurementDecisionRequest $request, string $id, ProcurementService $procurement): JsonResponse
    {
        $data = $request->validated();
        $return = $procurement->recordReturnCreditNote(PurchaseReturn::query()->findOrFail($id), $data['passive_invoice_id'] ?? null, $data['credit_note_reference'] ?? null);
        return response()->json(new PurchaseReturnResource($return->load('lines')));
    }
    public function approveVariance(ApproveThreeWayMatchVarianceRequest $request, string $id, ThreeWayMatchingService $matching): JsonResponse
    {
        $reason = (string) ($request->validated('reason') ?? '');
        if ($reason === '') {
            throw new ProcurementRuleViolation('Give the reason of the approval.', 'reason');
        }
        $user = $request->user();
        $log = $matching->approveVariance(ThreeWayMatchLog::query()->findOrFail($id), $user instanceof User ? $user : null, $reason);
        return response()->json(new ThreeWayMatchLogResource($log));
    }
}
