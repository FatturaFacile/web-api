final class ThreeWayMatchController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $query = ThreeWayMatchLog::with(['purchaseOrder', 'receipt'])
            ->orderBy('evaluated_at', 'desc');
        if ($request->filled('match_status')) {
            $query->where('match_status', $request->input('match_status'));
        }
        $logs = $query->gridPaginate((int) $request->query('per_page', 25));
        return response()->json(ThreeWayMatchLogResource::collection($logs)->response()->getData(true));
    }
    public function execute(ExecuteThreeWayMatchRequest $request, ExecuteThreeWayMatchAction $action): JsonResponse
    {
        $dto = new ExecuteThreeWayMatchDTO(
            purchaseOrderId: $request->string('purchase_order_id')->value(),
            purchaseReceiptId: $request->string('purchase_receipt_id')->value(),
            passiveInvoiceId: $request->string('passive_invoice_id')->value(),
            invoiceTotalAmount: (float) $request->input('invoice_total_amount'),
            approvedByUserId: (string) auth()->id()
        );
        $log = $action->execute($dto);
        return response()->json(new ThreeWayMatchLogResource($log), 201);
    }
}
