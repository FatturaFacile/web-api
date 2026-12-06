final class ProcurementAnalyticsController extends Controller
{
    public function __construct(private readonly ProcurementAnalyticsService $analytics) {}
    public function spend(ProcurementPeriodRequest $request): JsonResponse
    {
        return response()->json(['data' => $this->analytics->spend($this->tenantId(), $request->from(), $request->to(), (string) ($request->validated('dimension') ?? 'supplier'))]);
    }
    public function openOrders(): JsonResponse
    {
        return response()->json(['data' => $this->analytics->openOrders($this->tenantId())]);
    }
    public function priceVariance(ProcurementPeriodRequest $request): JsonResponse
    {
        return response()->json(['data' => $this->analytics->priceVariance($this->tenantId(), $request->from(), $request->to())]);
    }
}
