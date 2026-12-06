final class GrIrPeriodClosingController extends Controller
{
    public function __construct(private readonly GrIrPeriodClosingService $closing) {}
    public function preview(GrIrClosingPeriodRequest $request): JsonResponse
    {
        $preview = $this->closing->preview($this->tenantId(), $this->period($request));
        return $this->successResponse([
            'period_key' => $preview['period_key'],
            'period_end' => $preview['period_end'],
            'reversal_date' => $preview['reversal_date'],
            'accounts' => $preview['accounts']->toArray(),
            'currency' => $preview['currency'],
            'total_amount' => $preview['total_amount'],
            'line_count' => $preview['line_count'],
            'lines' => array_map(static fn ($line): array => $line->toArray(), $preview['lines']),
            'existing_run' => $preview['existing_run'] !== null ? (new GrIrClosingRunResource($preview['existing_run']))->resolve() : null,
        ], __('grir_closing.messages.preview_retrieved'));
    }
    public function run(GrIrClosingPeriodRequest $request): JsonResponse
    {
        $result = $this->closing->run($this->tenantId(), $this->period($request), $this->actorId($request));
        $resource = new GrIrClosingRunResource($result['run']->loadMissing('lines'));
        return $result['created']
            ? $this->createdResponse($resource, __('grir_closing.messages.closed'))
            : $this->successResponse($resource, __('grir_closing.messages.already_closed'));
    }
    public function index(Request $request): JsonResponse
    {
        $page = GrIrClosingRun::query()->orderByDesc('period_key')->paginate($this->perPage($request));
        return $this->successResponse(GrIrClosingRunResource::collection($page->items()), __('grir_closing.messages.list_retrieved'), 200, [
            'total' => $page->total(),
            'per_page' => $page->perPage(),
            'current_page' => $page->currentPage(),
            'last_page' => $page->lastPage(),
        ]);
    }
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new GrIrClosingRunResource(GrIrClosingRun::query()->with('lines')->findOrFail($id)), __('grir_closing.messages.retrieved'));
    }
    public function reverse(string $id, ReverseGrIrClosingRequest $request): JsonResponse
    {
        $run = GrIrClosingRun::query()->findOrFail($id);
        $validated = $request->validated();
        $reversed = $this->closing->reverse($run, $validated['reason'] ?? null, $this->actorId($request), $validated['reversal_date'] ?? null);
        return $this->successResponse(new GrIrClosingRunResource($reversed), __('grir_closing.messages.reversed'));
    }
    private function period(GrIrClosingPeriodRequest $request): CarbonImmutable
    {
        return CarbonImmutable::createFromFormat('!Y-m', (string) $request->validated('period'));
    }
}
