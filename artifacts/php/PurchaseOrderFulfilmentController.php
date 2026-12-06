final class PurchaseOrderFulfilmentController extends Controller
{
    public function dispatchOrder(string $id, DispatchPurchaseOrderRequest $request, PurchaseOrderDispatchService $service): JsonResponse
    {
        $order = PurchaseOrder::query()->findOrFail($id);
        $this->authorize('dispatch', $order);
        $validated = $request->validated();
        $dispatch = $service->dispatch($order, PurchaseOrderDispatchChannel::from($validated['channel']), $validated['recipient'] ?? null, $this->actorId($request));
        return response()->json(new PurchaseOrderDispatchResource($dispatch), 201);
    }
    public function dispatches(string $id): AnonymousResourceCollection
    {
        $order = PurchaseOrder::query()->findOrFail($id);
        $this->authorize('view', $order);
        return PurchaseOrderDispatchResource::collection($order->dispatches()->orderByDesc('dispatched_at')->get());
    }
    public function storeConfirmation(string $id, StorePurchaseOrderConfirmationRequest $request, SupplierConfirmationService $service): JsonResponse
    {
        $order = PurchaseOrder::query()->findOrFail($id);
        $this->authorize('confirm', $order);
        return response()->json(new PurchaseOrderConfirmationResource($service->record($order, $request->validated(), $this->actorId($request))), 201);
    }
    public function confirmations(string $id): AnonymousResourceCollection
    {
        $order = PurchaseOrder::query()->findOrFail($id);
        $this->authorize('view', $order);
        return PurchaseOrderConfirmationResource::collection($order->confirmations()->with('lines')->orderByDesc('created_at')->get());
    }
    public function approveConfirmation(string $id, string $confirmationId, ApprovePurchaseOrderConfirmationRequest $request, SupplierConfirmationService $service): JsonResponse
    {
        $order = PurchaseOrder::query()->findOrFail($id);
        $this->authorize('reviewConfirmation', $order);
        $confirmation = PurchaseOrderConfirmation::query()->where('purchase_order_id', $order->id)->findOrFail($confirmationId);
        $validated = $request->validated();
        return response()->json(new PurchaseOrderConfirmationResource($service->approve($confirmation, (bool) ($validated['apply_price'] ?? false), $validated['notes'] ?? null, $this->actorId($request))));
    }
    public function rejectConfirmation(string $id, string $confirmationId, RejectPurchaseOrderConfirmationRequest $request, SupplierConfirmationService $service): JsonResponse
    {
        $order = PurchaseOrder::query()->findOrFail($id);
        $this->authorize('reviewConfirmation', $order);
        $confirmation = PurchaseOrderConfirmation::query()->where('purchase_order_id', $order->id)->findOrFail($confirmationId);
        return response()->json(new PurchaseOrderConfirmationResource($service->reject($confirmation, (string) $request->validated('reason'), $this->actorId($request))));
    }
    public function overdue(OverdueOrderReminderService $service): JsonResponse
    {
        $this->authorize('viewAny', PurchaseOrder::class);
        $rows = $service->overdue($this->tenantId())->map(static fn (array $row): array => [
            'order' => (new PurchaseOrderResource($row['order']))->resolve(),
            'days_overdue' => $row['days_overdue'],
            'overdue_line_ids' => $row['overdue_line_ids'],
            'reminder_count' => (int) $row['order']->reminder_count,
            'last_reminder_at' => $row['order']->last_reminder_at?->toIso8601String(),
            'next_reminder_due' => $row['next_reminder_due'],
        ])->all();
        return response()->json(['data' => $rows]);
    }
    public function remind(string $id, Request $request, OverdueOrderReminderService $service): JsonResponse
    {
        $order = PurchaseOrder::query()->findOrFail($id);
        $this->authorize('remind', $order);
        return response()->json(new PurchaseOrderReminderResource($service->remindOrder($order, $this->actorId($request))), 201);
    }
    public function reminders(string $id): AnonymousResourceCollection
    {
        $order = PurchaseOrder::query()->findOrFail($id);
        $this->authorize('view', $order);
        return PurchaseOrderReminderResource::collection($order->reminders()->orderByDesc('sent_at')->get());
    }
    public function runReminders(OverdueOrderReminderService $service): JsonResponse
    {
        $this->authorize('create', PurchaseOrder::class);
        return response()->json(['sent' => $service->sendDue($this->tenantId())]);
    }
    public function pricingPreview(PurchasePricingPreviewRequest $request, PurchasePricingService $pricing): JsonResponse
    {
        $this->authorize('viewAny', PurchaseOrder::class);
        $data = $request->validated();
        $quantity = Decimal::of($data['quantity'], 4);
        $price = Decimal::of($data['unit_price'], 4);
        $steps = $pricing->normalizeCascade($data['discount_cascade'] ?? null);
        $factor = $pricing->conversionFactor($data['uom_conversion_factor'] ?? null);
        $rate = Decimal::of($data['exchange_rate'] ?? '1', 6);
        $net = $pricing->lineNet($quantity, $price, $steps);
        $tax = Decimal::round(bcdiv(bcmul($net, Decimal::of($data['tax_rate'] ?? '0', 2), 8), '100', 8), 2);
        $netUnit = $pricing->netUnitPrice($price, $steps);
        return response()->json(['data' => [
            'discount_cascade' => $steps,
            'effective_discount_percent' => $pricing->effectivePercent($steps),
            'net_unit_price' => $netUnit,
            'line_net_amount' => $net,
            'line_tax_amount' => $tax,
            'line_total_amount' => Decimal::add($net, $tax, 2),
            'quantity_base' => $pricing->toBase($quantity, $factor),
            'net_price_per_base_unit' => $pricing->pricePerBaseUnit($netUnit, $factor),
            'line_net_amount_company_currency' => $pricing->toBaseCurrency($net, $rate),
        ]]);
    }
    public function dropshipments(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PurchaseOrder::class);
        $query = PurchaseOrderDropship::query()->orderByDesc('created_at');
        if ($request->filled('status')) {
            $query->where('status', (string) $request->query('status'));
        }
        if ($request->filled('sales_order_id')) {
            $query->where('sales_order_id', (string) $request->query('sales_order_id'));
        }
        return PurchaseOrderDropshipResource::collection($query->paginate($this->perPage($request)));
    }
    public function showDropship(string $id): JsonResponse
    {
        $this->authorize('viewAny', PurchaseOrder::class);
        return response()->json(new PurchaseOrderDropshipResource(PurchaseOrderDropship::query()->with('movements')->findOrFail($id)));
    }
    public function storeDropship(CreateDropshipmentRequest $request, DropshipmentService $service): JsonResponse
    {
        $this->authorize('create', PurchaseOrder::class);
        $data = $request->validated();
        $dropship = $service->createFromSalesOrder($data['sales_order_id'], $data['supplier_id'], $data, $this->actorId($request));
        return response()->json(new PurchaseOrderDropshipResource($dropship), 201);
    }
    public function issueDdt(string $id, IssueDropshipmentDdtRequest $request, DropshipmentService $service): JsonResponse
    {
        $dropship = PurchaseOrderDropship::query()->findOrFail($id);
        $this->authorize('dispatch', PurchaseOrder::query()->findOrFail($dropship->purchase_order_id));
        return response()->json(new PurchaseOrderDropshipResource($service->issueDdt($dropship, $request->validated())));
    }
    public function recordDelivery(string $id, RecordDropshipmentDeliveryRequest $request, DropshipmentService $service): JsonResponse
    {
        $dropship = PurchaseOrderDropship::query()->findOrFail($id);
        $this->authorize('dispatch', PurchaseOrder::query()->findOrFail($dropship->purchase_order_id));
        return response()->json(new PurchaseOrderDropshipResource($service->recordDelivery($dropship, $request->validated())));
    }
    public function recomputeVatScheme(string $id, DropshipmentService $service): JsonResponse
    {
        $dropship = PurchaseOrderDropship::query()->findOrFail($id);
        $this->authorize('overrideVatScheme', PurchaseOrder::query()->findOrFail($dropship->purchase_order_id));
        return response()->json(new PurchaseOrderDropshipResource($service->recomputeVatScheme($dropship)));
    }
    public function overrideVatScheme(string $id, OverrideDropshipmentVatSchemeRequest $request, DropshipmentService $service): JsonResponse
    {
        $dropship = PurchaseOrderDropship::query()->findOrFail($id);
        $this->authorize('overrideVatScheme', PurchaseOrder::query()->findOrFail($dropship->purchase_order_id));
        $data = $request->validated();
        return response()->json(new PurchaseOrderDropshipResource($service->overrideVatScheme($dropship, $data['vat_scheme'], $data['reason'], $this->actorId($request))));
    }
}
