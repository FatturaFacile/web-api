final class SupplierEvaluationController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $query = SupplierEvaluation::with(['supplier', 'evaluator'])
            ->orderBy('period_end', 'desc');
        if ($request->filled('supplier_id')) {
            $query->where('supplier_id', $request->input('supplier_id'));
        }
        $evaluations = $query->gridPaginate((int) $request->query('per_page', 25));
        return response()->json($evaluations);
    }
    public function store(string $supplierId, StoreSupplierEvaluationRequest $request, EvaluateSupplierPerformanceAction $action): JsonResponse
    {
        $dto = new EvaluateSupplierDTO(
            supplierId: $supplierId,
            evaluatorUserId: (string) auth()->id(),
            periodStart: $request->string('evaluation_period_start')->value(),
            periodEnd: $request->string('evaluation_period_end')->value(),
            onTimeDeliveryRate: (float) $request->input('on_time_delivery_rate'),
            qualityAcceptanceRate: (float) $request->input('quality_acceptance_rate'),
            priceCompetitivenessScore: (float) $request->input('price_competitiveness_score'),
            overallRating: $request->string('overall_rating', 'A')->value(),
            isApprovedVendor: $request->boolean('is_approved_vendor'),
            comments: $request->input('comments')
        );
        $evaluation = $action->execute($dto);
        return response()->json($evaluation, 201);
    }
    public function scorecard(string $supplierId, Request $request, SupplierEvaluationServiceInterface $service): JsonResponse
    {
        $supplier = Supplier::findOrFail($supplierId);
        $year = (int) $request->query('year', now()->year);
        $quarter = (int) $request->query('quarter', now()->quarter);
        $scorecard = $service->generateQuarterlyScorecard($supplier, $year, $quarter);
        return response()->json(new SupplierScorecardResource($scorecard));
    }
}
