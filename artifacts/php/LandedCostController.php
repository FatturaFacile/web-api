final class LandedCostController extends Controller
{
    public function __construct(private readonly LandedCostService $landedCosts) {}
    public function index(Request $request): AnonymousResourceCollection
    {
        $query = LandedCost::query()->orderByDesc('cost_date');
        if ($request->filled('status')) {
            $query->where('status', (string) $request->query('status'));
        }
        return LandedCostResource::collection($query->gridPaginate($this->perPage($request)));
    }
    public function store(StoreLandedCostRequest $request): JsonResponse
    {
        $data = $request->validated();
        return (new LandedCostResource($this->landedCosts->create($this->tenantId(), $data, $this->actorId($request))))->response()->setStatusCode(201);
    }
    public function show(string $id): LandedCostResource
    {
        return new LandedCostResource(LandedCost::query()->with('allocations')->findOrFail($id));
    }
    public function post(string $id): LandedCostResource
    {
        return new LandedCostResource($this->landedCosts->post(LandedCost::query()->findOrFail($id)));
    }
    public function cancel(string $id): LandedCostResource
    {
        return new LandedCostResource($this->landedCosts->cancel(LandedCost::query()->findOrFail($id)));
    }
}
