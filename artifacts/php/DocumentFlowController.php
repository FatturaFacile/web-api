final class DocumentFlowController extends Controller
{
    public function __construct(private readonly DocumentFlowService $flow) {}
    public function show(string $type, string $id): JsonResponse
    {
        return response()->json(['data' => $this->flow->flow($this->tenantId(), $type, $id)]);
    }
}
