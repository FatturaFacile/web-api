final class SupplierQualificationController extends Controller
{
    public function __construct(
        private readonly SupplierQualificationService $qualification,
        private readonly SupplierPerformanceService $performance,
    ) {}
    public function updateQualification(UpdateSupplierQualificationRequest $request, string $id): SupplierResource
    {
        $supplier = Supplier::query()->findOrFail($id);
        $data = $request->validated();
        $supplier->update(array_intersect_key($data, array_flip(['over_receipt_tolerance_percent', 'price_tolerance_percent'])));
        $updated = $this->qualification->setStatus($supplier, SupplierQualificationStatus::from($data['qualification_status']), $data['review_date'] ?? null, $data['notes'] ?? null);
        return new SupplierResource($updated);
    }
    public function documents(string $id): AnonymousResourceCollection
    {
        $supplier = Supplier::query()->findOrFail($id);
        return SupplierDocumentResource::collection($supplier->documents()->orderByRaw('expires_at IS NULL')->orderBy('expires_at')->get());
    }
    public function storeDocument(StoreSupplierDocumentRequest $request, string $id): JsonResponse
    {
        $data = $request->validated();
        $document = $this->qualification->addDocument(Supplier::query()->findOrFail($id), $data, $this->actorId($request));
        return (new SupplierDocumentResource($document))->response()->setStatusCode(201);
    }
    public function destroyDocument(string $id): Response
    {
        SupplierDocument::query()->findOrFail($id)->delete();
        return response()->noContent();
    }
    public function expiring(Request $request): AnonymousResourceCollection
    {
        $days = (int) ($request->validate(['days' => ['nullable', 'integer', 'min:0', 'max:365']])['days'] ?? 30);
        return SupplierDocumentResource::collection($this->qualification->expiringDocuments($days));
    }
    public function expire(): JsonResponse
    {
        return response()->json(['data' => ['expired' => $this->qualification->expireQualifications()]]);
    }
    public function performance(ProcurementPeriodRequest $request, string $id): JsonResponse
    {
        return response()->json(['data' => $this->performance->metrics(Supplier::query()->findOrFail($id), $request->from(), $request->to())]);
    }
    public function computeEvaluation(ProcurementPeriodRequest $request, string $id): JsonResponse
    {
        $evaluation = $this->performance->evaluate(Supplier::query()->findOrFail($id), $request->from(), $request->to(), (string) $this->actorId($request), $request->validated('comments'));
        return response()->json(['data' => [
            'id' => (string) $evaluation->id,
            'supplier_id' => (string) $evaluation->supplier_id,
            'evaluation_period_start' => $request->from(),
            'evaluation_period_end' => $request->to(),
            'on_time_delivery_rate' => (string) $evaluation->on_time_delivery_rate,
            'quality_acceptance_rate' => (string) $evaluation->quality_acceptance_rate,
            'price_competitiveness_score' => (string) $evaluation->price_competitiveness_score,
            'overall_rating' => $evaluation->overall_rating,
        ]], 201);
    }
}
