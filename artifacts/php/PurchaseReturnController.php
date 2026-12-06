final class PurchaseReturnController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $returns = PurchaseReturn::with(['purchaseOrder', 'supplier', 'returner', 'lines'])
            ->orderBy('return_date', 'desc')
            ->gridPaginate((int) $request->query('per_page', 25));
        return response()->json(PurchaseReturnResource::collection($returns)->response()->getData(true));
    }
    public function store(string $orderId, ProcessPurchaseReturnRequest $request, ProcessPurchaseReturnAction $action): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($orderId);
        $dto = new ProcessPurchaseReturnDTO(
            purchaseOrderId: $order->id,
            supplierId: $request->string('supplier_id')->value(),
            returnDate: $request->string('return_date')->value(),
            returnedByUserId: (string) auth()->id(),
            lines: (array) $request->validated('lines'),
            purchaseReceiptId: $request->input('purchase_receipt_id'),
            reason: $request->input('reason'),
            notes: $request->input('notes'),
            returnType: $request->string('return_type', 'credit')->value()
        );
        $return = $action->execute($dto);
        return response()->json(new PurchaseReturnResource($return), 201);
    }
    public function show(string $id): JsonResponse
    {
        $return = PurchaseReturn::with(['purchaseOrder', 'supplier', 'returner', 'lines'])->findOrFail($id);
        return response()->json(new PurchaseReturnResource($return));
    }
}
