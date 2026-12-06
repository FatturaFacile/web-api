final class SupplierContractController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', SupplierContract::class);
        $query = SupplierContract::with('supplier')
            ->orderBy('ends_at', 'asc');
        if ($request->filled('supplier_id')) {
            $query->where('supplier_id', $request->input('supplier_id'));
        }
        if ($request->filled('status')) {
            $query->where('status', $request->input('status'));
        }
        $contracts = $query->gridPaginate((int) $request->query('per_page', 25));
        return response()->json(SupplierContractResource::collection($contracts)->response()->getData(true));
    }
    public function store(StoreSupplierContractRequest $request): JsonResponse
    {
        $this->authorize('create', SupplierContract::class);
        $contract = SupplierContract::create(array_merge($request->validated(), [
            'status' => $request->input('status', 'draft'),
            'created_by' => auth()->id(),
        ]));
        return response()->json(new SupplierContractResource($contract->fresh('supplier')), 201);
    }
    public function show(string $id): JsonResponse
    {
        $contract = SupplierContract::with(['supplier', 'purchaseOrders'])->findOrFail($id);
        $this->authorize('view', $contract);
        return response()->json(new SupplierContractResource($contract));
    }
    public function update(UpdateSupplierContractRequest $request, string $id): JsonResponse
    {
        $contract = SupplierContract::findOrFail($id);
        $this->authorize('update', $contract);
        $contract->update($request->validated());
        return response()->json(new SupplierContractResource($contract->fresh('supplier')));
    }
    public function destroy(string $id): JsonResponse
    {
        $contract = SupplierContract::findOrFail($id);
        $this->authorize('delete', $contract);
        $contract->delete();
        return response()->json(['message' => 'Supplier contract deleted successfully']);
    }
}
