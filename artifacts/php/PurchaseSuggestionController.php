final class PurchaseSuggestionController extends Controller
{
    public function __construct(private readonly PurchaseSuggestionService $suggestions) {}
    public function index(Request $request): AnonymousResourceCollection
    {
        $query = PurchaseSuggestion::query()->orderBy('required_by_date');
        if ($request->filled('status')) {
            $query->where('status', (string) $request->query('status'));
        }
        return PurchaseSuggestionResource::collection($query->gridPaginate($this->perPage($request)));
    }
    public function generate(): AnonymousResourceCollection
    {
        return PurchaseSuggestionResource::collection($this->suggestions->generate($this->tenantId()));
    }
    public function convert(ConvertPurchaseSuggestionsRequest $request): JsonResponse
    {
        $ids = $request->validated('suggestion_ids') ?? [];
        if ($ids === []) {
            throw new ProcurementRuleViolation('Give the suggestions to order.', 'suggestion_ids');
        }
        $orders = $this->suggestions->convert($this->tenantId(), $ids, $this->actorId($request));
        return response()->json(['data' => $orders->map(static fn (PurchaseOrder $order): PurchaseOrderResource => new PurchaseOrderResource($order->load('lines')))->all()], 201);
    }
    public function dismiss(string $id): PurchaseSuggestionResource
    {
        return new PurchaseSuggestionResource($this->suggestions->dismiss(PurchaseSuggestion::query()->findOrFail($id)));
    }
}
