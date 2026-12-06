final class SupplierController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', Supplier::class);
        $query = Supplier::with(['category', 'contacts']);
        if ($request->filled('search')) {
            $search = '%'.$request->string('search')->value().'%';
            $query->where(function ($q) use ($search): void {
                $q->where('company_name', 'like', $search)
                    ->orWhere('supplier_code', 'like', $search)
                    ->orWhere('vat_number', 'like', $search);
            });
        }
        if ($request->boolean('avl_only')) {
            $query->where('is_approved_vendor', true);
        }
        if ($request->filled('category_id')) {
            $query->where('supplier_category_id', $request->input('category_id'));
        }
        $sort = $request->query('sort', 'company_name');
        $direction = str_starts_with((string) $sort, '-') ? 'desc' : 'asc';
        $column = ltrim((string) $sort, '-');
        if (in_array($column, ['company_name', 'supplier_code', 'created_at', 'rating', 'credit_limit'], true)) {
            $query->orderBy($column, $direction);
        } else {
            $query->orderBy('company_name', 'asc');
        }
        $suppliers = $query->gridPaginate((int) $request->query('per_page', 25));
        return response()->json(SupplierResource::collection($suppliers)->response()->getData(true));
    }
    public function store(StoreSupplierRequest $request, CreateSupplierAction $action): JsonResponse
    {
        $this->authorize('create', Supplier::class);
        $dto = new CreateSupplierDTO(
            supplierCode: $request->string('supplier_code')->value(),
            companyName: $request->string('company_name')->value(),
            vatNumber: $request->input('vat_number'),
            fiscalCode: $request->input('fiscal_code'),
            categoryId: $request->input('supplier_category_id'),
            contactId: $request->input('contact_id'),
            currency: $request->string('currency', 'EUR')->value(),
            paymentTermsCode: $request->input('payment_terms_code'),
            incoterms: $request->input('incoterms'),
            creditLimit: (float) $request->input('credit_limit', 0.0),
            rating: $request->string('rating', 'B')->value(),
            isApprovedVendor: $request->boolean('is_approved_vendor'),
            metadata: (array) $request->input('metadata', []),
            creatorUserId: (string) auth()->id()
        );
        $supplier = $action->execute($dto);
        return response()->json(new SupplierResource($supplier), 201);
    }
    public function show(string $id): JsonResponse
    {
        $supplier = Supplier::with(['category', 'contacts', 'catalogs', 'contracts', 'evaluations', 'scorecards'])->findOrFail($id);
        $this->authorize('view', $supplier);
        return response()->json(new SupplierResource($supplier));
    }
    public function update(UpdateSupplierRequest $request, string $id): JsonResponse
    {
        $supplier = Supplier::findOrFail($id);
        $this->authorize('update', $supplier);
        $supplier->update($request->safe()->except('suspension_reason'));
        if ($supplier->wasChanged('status') && in_array($supplier->status, ['suspended', 'blocked'], true)) {
            app(EventBusInterface::class)->publishAndDispatch(new SupplierSuspendedEvent(
                supplierId: (string) $supplier->id,
                supplierCode: (string) $supplier->supplier_code,
                reason: (string) ($request->input('suspension_reason') ?? "Supplier {$supplier->status}"),
                tenantId: (string) $supplier->tenant_id,
                companyId: (string) ($supplier->company_id ?? '')
            ));
        }
        return response()->json(new SupplierResource($supplier->fresh(['category', 'contacts'])));
    }
    public function destroy(string $id): JsonResponse
    {
        $supplier = Supplier::findOrFail($id);
        $this->authorize('delete', $supplier);
        $supplier->delete();
        return response()->json(['message' => 'Supplier deleted successfully']);
    }
}
