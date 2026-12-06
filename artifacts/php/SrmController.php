final class SrmController extends Controller
{
    public function __construct(
        private readonly SrmDashboardService $dashboard,
        private readonly SupplierRatingService $ratings,
    ) {}
    public function dashboard(ProcurementPeriodRequest $request): JsonResponse
    {
        return response()->json(['data' => $this->dashboard->overview($this->tenantId(), $request->from(), $request->to())]);
    }
    public function scorecards(SrmScorecardsRequest $request): JsonResponse
    {
        return response()->json($this->ratings->page($this->tenantId(), $request->from(), $request->to(), $request->listing()));
    }
    public function supplierScorecard(string $id, ProcurementPeriodRequest $request): JsonResponse
    {
        $supplier = Supplier::query()->findOrFail($id);
        return response()->json(['data' => $this->ratings->rate($supplier, $request->from(), $request->to())]);
    }
}
