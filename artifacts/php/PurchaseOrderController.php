final class PurchaseOrderController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', PurchaseOrder::class);
        $query = PurchaseOrder::with(['supplier', 'lines', 'receipts']);
        if ($request->filled('status')) {
            $query->where('status', $request->input('status'));
        }
        if ($request->filled('supplier_id')) {
            $query->where('supplier_id', $request->input('supplier_id'));
        }
        if ($request->filled('search')) {
            $search = '%'.$request->string('search')->value().'%';
            $query->where(function ($q) use ($search): void {
                $q->where('po_number', 'like', $search)
                    ->orWhere('order_number', 'like', $search)
                    ->orWhere('notes', 'like', $search);
            });
        }
        $sort = $request->query('sort', '-created_at');
        $direction = str_starts_with((string) $sort, '-') ? 'desc' : 'asc';
        $column = ltrim((string) $sort, '-');
        if (in_array($column, ['created_at', 'po_number', 'total_amount', 'date', 'expected_delivery_date'], true)) {
            $query->orderBy($column, $direction);
        } else {
            $query->orderBy('created_at', 'desc');
        }
        $orders = $query->gridPaginate(max(1, min(100, (int) $request->query('per_page', '25'))));
        return response()->json(PurchaseOrderResource::collection($orders)->response()->getData(true));
    }
    public function store(StorePurchaseOrderRequest $request, CreatePurchaseOrderAction $action): JsonResponse
    {
        $this->authorize('create', PurchaseOrder::class);
        $dto = new CreatePurchaseOrderDTO(
            supplierId: $request->string('supplier_id')->value(),
            orderDate: $request->string('order_date')->value(),
            expectedDeliveryDate: $request->string('expected_delivery_date')->value(),
            lines: (array) $request->validated('lines'),
            requisitionId: $request->input('purchase_requisition_id'),
            contractId: $request->input('supplier_contract_id'),
            projectId: $request->input('project_id'),
            costCenterId: $request->input('cost_center_id'),
            departmentId: $request->input('department_id'),
            branchId: $request->input('branch_id'),
            orderType: $request->string('order_type', 'standard')->value(),
            currency: $request->string('currency', 'EUR')->value(),
            exchangeRate: (float) $request->input('exchange_rate', 1.0),
            paymentTermsCode: $request->input('payment_terms_code'),
            incoterms: $request->input('incoterms'),
            shippingAddress: (array) $request->input('shipping_address', []),
            notes: $request->input('notes'),
            creatorUserId: (string) auth()->id(),
            exchangeRateDate: $request->input('exchange_rate_date'),
            exchangeRateSource: $request->input('exchange_rate_source'),
        );
        $order = $action->execute($dto);
        return response()->json(new PurchaseOrderResource($order), 201);
    }
    public function show(string $id): JsonResponse
    {
        $order = PurchaseOrder::with(['supplier', 'lines', 'receipts', 'matchLogs', 'sourceRequisitionLinks.requisition'])->findOrFail($id);
        $this->authorize('view', $order);
        return response()->json(new PurchaseOrderResource($order));
    }
    public function update(UpdatePurchaseOrderRequest $request, string $id): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($id);
        $this->authorize('update', $order);
        return response()->json(new PurchaseOrderResource(app(PurchaseOrderLifecycleService::class)->updateDraft($order, $request->validated())));
    }
    public function destroy(string $id): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($id);
        $this->authorize('delete', $order);
        $order->delete();
        return response()->json(['message' => 'Purchase order deleted successfully']);
    }
    public function submitApproval(string $id, SubmitPurchaseOrderForApprovalAction $action): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($id);
        $this->authorize('submitApproval', $order);
        $submitted = $action->execute($order);
        return response()->json(new PurchaseOrderResource($submitted));
    }
    public function approve(WorkflowActionRequest $request, string $id): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($id);
        $this->authorize('approve', $order);
        $decided = app(ProcurementApprovalService::class)->decideManually($order, $this->user($request), true);
        return response()->json(new PurchaseOrderResource($decided->load(['supplier', 'lines', 'receipts'])));
    }
    public function reject(WorkflowActionRequest $request, string $id): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($id);
        $this->authorize('reject', $order);
        $decided = app(ProcurementApprovalService::class)->decideManually($order, $this->user($request), false);
        return response()->json(new PurchaseOrderResource($decided->load(['supplier', 'lines', 'receipts'])));
    }
    public function cancel(string $id, Request $request, ProcurementServiceInterface $service): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($id);
        $this->authorize('cancel', $order);
        $reason = $request->string('reason', 'Cancelled by authorized user')->value();
        $service->cancelPurchaseOrder($order, $reason);
        $order->refresh();
        return response()->json(new PurchaseOrderResource($order));
    }
    public function close(string $id): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($id);
        $this->authorize('close', $order);
        return response()->json(new PurchaseOrderResource(app(PurchaseOrderLifecycleService::class)->close($order)));
    }
    public function reopen(string $id): JsonResponse
    {
        $order = PurchaseOrder::findOrFail($id);
        $this->authorize('reopen', $order);
        return response()->json(new PurchaseOrderResource(app(PurchaseOrderLifecycleService::class)->reopen($order)));
    }
    private function user(Request $request): User
    {
        $user = $request->user();
        abort_unless($user instanceof User, 401);
        return $user;
    }
}
