final class InvoiceMatchToleranceRuleController extends Controller
{
    public function __construct(private readonly InvoiceMatchToleranceRuleService $rules) {}
    public function index(): JsonResponse
    {
        return $this->successResponse(InvoiceMatchToleranceRuleResource::collection($this->rules->all()), __('procurement.invoice_matching.messages.rules_retrieved'));
    }
    public function store(InvoiceMatchToleranceRuleRequest $request): JsonResponse
    {
        $rule = $this->rules->create($this->tenantId(), $request->validated());
        return $this->successResponse(new InvoiceMatchToleranceRuleResource($rule), __('procurement.invoice_matching.messages.rule_created'), 201);
    }
    public function update(InvoiceMatchToleranceRuleRequest $request, string $id): JsonResponse
    {
        $rule = $this->rules->update(InvoiceMatchToleranceRule::query()->findOrFail($id), $request->validated());
        return $this->successResponse(new InvoiceMatchToleranceRuleResource($rule), __('procurement.invoice_matching.messages.rule_updated'));
    }
    public function destroy(string $id): JsonResponse
    {
        $this->rules->delete(InvoiceMatchToleranceRule::query()->findOrFail($id));
        return $this->successResponse(null, __('procurement.invoice_matching.messages.rule_deleted'));
    }
}
