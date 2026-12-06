final class InvoiceApprovalController extends Controller
{
    public function __construct(
        private readonly PassiveInvoiceApprovalService $approvals,
        private readonly TenantContext $tenantContext,
    ) {}
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new InvoiceApprovalResource(PassiveInvoice::query()->findOrFail($id)));
    }
    public function submit(SubmitInvoiceApprovalRequest $request, string $id): JsonResponse
    {
        $invoice = $this->approvals->submit(PassiveInvoice::query()->findOrFail($id), $request->validated('cost_center_id'), $request->user());
        return $this->successResponse(new InvoiceApprovalResource($invoice), 'Approval submitted');
    }
    public function matrices(): JsonResponse
    {
        return $this->successResponse(InvoiceApprovalMatrixResource::collection(
            ApprovalMatrix::query()->where('target_entity_type', PassiveInvoice::class)->where('is_active', true)->with(['rules', 'tiers'])->orderBy('name')->get()
        ));
    }
    public function storeMatrix(StoreInvoiceApprovalMatrixRequest $request): JsonResponse
    {
        $matrix = $this->approvals->createMatrix((string) $this->tenantContext->getTenantId(), $request->validated());
        return $this->successResponse(new InvoiceApprovalMatrixResource($matrix), 'Matrix created', Response::HTTP_CREATED);
    }
    public function destroyMatrix(Request $request, string $id): JsonResponse
    {
        ApprovalMatrix::query()->where('target_entity_type', PassiveInvoice::class)->findOrFail($id)->update(['is_active' => false]);
        return $this->successResponse(null, 'Matrix deactivated');
    }
}
