final class PurchaseReceiptController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', PurchaseReceipt::class);
        $query = PurchaseReceipt::with(['purchaseOrder', 'receiver', 'lines'])
            ->orderBy('received_date', 'desc');
        if ($request->filled('purchase_order_id')) {
            $query->where('purchase_order_id', $request->input('purchase_order_id'));
        }
        $receipts = $query->gridPaginate((int) $request->query('per_page', 25));
        return response()->json(PurchaseReceiptResource::collection($receipts)->response()->getData(true));
    }
    public function store(string $orderId, ProcessGoodsReceiptRequest $request, ProcessGoodsReceiptAction $action): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($orderId);
        $this->authorize('receive', $order);
        $dto = new ProcessGoodsReceiptDTO(
            purchaseOrderId: $order->id,
            supplierDeliveryNoteRef: $request->string('supplier_delivery_note_ref')->value(),
            receivedDate: $request->string('received_date')->value(),
            receivedByUserId: (string) auth()->id(),
            lines: (array) $request->validated('lines'),
            warehouseId: $request->input('warehouse_id'),
            inspectionStatus: $request->string('inspection_status', 'passed')->value(),
            notes: $request->input('notes'),
            inspectionRequired: $request->boolean('inspection_required')
        );
        $receipt = $action->execute($dto);
        return response()->json(new PurchaseReceiptResource($receipt), 201);
    }
    public function show(string $id): JsonResponse
    {
        $receipt = PurchaseReceipt::with(['purchaseOrder', 'receiver', 'lines'])->findOrFail($id);
        $this->authorize('view', $receipt);
        return response()->json(new PurchaseReceiptResource($receipt));
    }
}
