final class PurchaseRequisitionController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', PurchaseRequisition::class);
        $query = PurchaseRequisition::with(['requestor', 'lines']);
        if ($request->filled('status')) {
            $query->where('status', $request->input('status'));
        }
        if ($request->filled('urgency')) {
            $query->where('urgency', $request->input('urgency'));
        }
        if ($request->filled('search')) {
            $search = '%'.$request->string('search')->value().'%';
            $query->where(function ($q) use ($search): void {
                $q->where('title', 'like', $search)
                    ->orWhere('requisition_number', 'like', $search);
            });
        }
        $sort = $request->query('sort', '-created_at');
        $direction = str_starts_with((string) $sort, '-') ? 'desc' : 'asc';
        $column = ltrim((string) $sort, '-');
        if (in_array($column, ['created_at', 'requisition_number', 'total_estimated_amount', 'required_by_date'], true)) {
            $query->orderBy($column, $direction);
        } else {
            $query->orderBy('created_at', 'desc');
        }
        $requisitions = $query->gridPaginate((int) $request->query('per_page', 25));
        return response()->json(PurchaseRequisitionResource::collection($requisitions)->response()->getData(true));
    }
    public function store(StorePurchaseRequisitionRequest $request, CreatePurchaseRequisitionAction $action): JsonResponse
    {
        $this->authorize('create', PurchaseRequisition::class);
        $dto = new CreatePurchaseRequisitionDTO(
            title: $request->string('title')->value(),
            requestorUserId: (string) auth()->id(),
            requiredByDate: $request->string('required_by_date')->value(),
            lines: (array) $request->validated('lines'),
            urgency: $request->string('urgency', 'medium')->value(),
            projectId: $request->input('project_id'),
            costCenterId: $request->input('cost_center_id'),
            departmentId: $request->input('department_id'),
            branchId: $request->input('branch_id'),
            currency: $request->string('currency', 'EUR')->value(),
            notes: $request->input('notes')
        );
        $requisition = $action->execute($dto);
        return response()->json(new PurchaseRequisitionResource($requisition), 201);
    }
    public function show(string $id): JsonResponse
    {
        $requisition = PurchaseRequisition::with(['requestor', 'lines'])->findOrFail($id);
        $this->authorize('view', $requisition);
        return response()->json(new PurchaseRequisitionResource($requisition));
    }
    public function update(UpdatePurchaseRequisitionRequest $request, string $id): JsonResponse
    {
        $requisition = PurchaseRequisition::findOrFail($id);
        $this->authorize('update', $requisition);
        $updated = app(ProcurementService::class)->updateRequisition($requisition, $request->validated());
        return response()->json(new PurchaseRequisitionResource($updated->load(['requestor', 'lines'])));
    }
    public function destroy(string $id): JsonResponse
    {
        $requisition = PurchaseRequisition::findOrFail($id);
        $this->authorize('delete', $requisition);
        $requisition->delete();
        return response()->json(['message' => 'Purchase requisition deleted successfully']);
    }
    public function submitApproval(string $id, SubmitRequisitionForApprovalAction $action): JsonResponse
    {
        $requisition = PurchaseRequisition::findOrFail($id);
        $this->authorize('submitApproval', $requisition);
        $submitted = $action->execute($requisition);
        return response()->json(new PurchaseRequisitionResource($submitted));
    }
    public function approve(WorkflowActionRequest $request, string $id): JsonResponse
    {
        $requisition = PurchaseRequisition::findOrFail($id);
        $this->authorize('approve', $requisition);
        $decided = app(ProcurementApprovalService::class)->decideManually($requisition, $this->user($request), true);
        return response()->json(new PurchaseRequisitionResource($decided->load(['requestor', 'lines'])));
    }
    public function reject(WorkflowActionRequest $request, string $id): JsonResponse
    {
        $requisition = PurchaseRequisition::findOrFail($id);
        $this->authorize('reject', $requisition);
        $decided = app(ProcurementApprovalService::class)->decideManually($requisition, $this->user($request), false);
        return response()->json(new PurchaseRequisitionResource($decided->load(['requestor', 'lines'])));
    }
    public function cancel(string $id): JsonResponse
    {
        $requisition = PurchaseRequisition::findOrFail($id);
        $this->authorize('cancel', $requisition);
        return response()->json(new PurchaseRequisitionResource(app(ProcurementService::class)->cancelRequisition($requisition)->load(['requestor', 'lines'])));
    }
    private function user(Request $request): User
    {
        $user = $request->user();
        abort_unless($user instanceof User, 401);
        return $user;
    }
}
