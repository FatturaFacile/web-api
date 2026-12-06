final class InvoiceMatchingController extends Controller
{
    public function __construct(
        private readonly InvoiceMatchingService $matching,
        private readonly InvoiceMatchingQueryService $queries,
        private readonly GrIrAccountingService $grIr,
    ) {}
    public function index(InvoiceMatchRunIndexRequest $request): JsonResponse
    {
        $page = $this->queries->paginate($request->safe()->only(['status', 'match_type', 'supplier_id', 'search', 'queue']), $this->perPage($request));
        return $this->successResponse(InvoiceMatchRunResource::collection($page->items()), __('invoice_matching.messages.runs_retrieved'), 200, [
            'current_page' => $page->currentPage(),
            'per_page' => $page->perPage(),
            'total' => $page->total(),
            'last_page' => $page->lastPage(),
        ]);
    }
    public function summary(): JsonResponse
    {
        return $this->successResponse($this->queries->summary(), __('invoice_matching.messages.summary_retrieved'));
    }
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new InvoiceMatchRunResource($this->queries->find($id)), __('invoice_matching.messages.run_retrieved'));
    }
    public function history(string $id): JsonResponse
    {
        return $this->successResponse(InvoiceMatchRunResource::collection($this->queries->historyOf($id)), __('invoice_matching.messages.history_retrieved'));
    }
    public function grIr(string $id): JsonResponse
    {
        return $this->successResponse($this->grIr->forRun($this->queries->find($id)), __('invoice_matching.messages.gr_ir_retrieved'));
    }
    public function run(RunInvoiceMatchRequest $request): JsonResponse
    {
        $run = $this->matching->run(
            (string) $request->validated('passive_invoice_id'),
            $request->validated('purchase_order_id'),
            MatchTrigger::Manual,
            $this->actorId($request),
        );
        return $this->successResponse(new InvoiceMatchRunResource($this->queries->find((string) $run->id)), __('invoice_matching.messages.run_completed'), 201);
    }
    public function batch(RunInvoiceMatchBatchRequest $request): JsonResponse
    {
        $summary = $this->matching->runBatch(
            $request->validated('supplier_id'),
            (int) ($request->validated('limit') ?? 100),
            (bool) ($request->validated('include_unreferenced') ?? false),
            $this->actorId($request),
        );
        return $this->successResponse($summary, __('invoice_matching.messages.batch_completed'));
    }
}
