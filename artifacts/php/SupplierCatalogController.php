final class SupplierCatalogController extends Controller
{
    public function __construct(private readonly SupplierPriceService $prices) {}
    public function index(Request $request): AnonymousResourceCollection
    {
        $query = SupplierCatalog::query()->with('priceLists')->orderBy('name');
        if ($request->filled('supplier_id')) {
            $query->where('supplier_id', (string) $request->query('supplier_id'));
        }
        if ($request->filled('internal_sku')) {
            $query->where('internal_sku', (string) $request->query('internal_sku'));
        }
        return SupplierCatalogResource::collection($query->gridPaginate($this->perPage($request)));
    }
    public function store(StoreSupplierCatalogRequest $request): JsonResponse
    {
        $catalog = SupplierCatalog::create([...$request->validated(), 'tenant_id' => $this->tenantId()]);
        return (new SupplierCatalogResource($catalog->load('priceLists')))->response()->setStatusCode(201);
    }
    public function show(string $id): SupplierCatalogResource
    {
        return new SupplierCatalogResource(SupplierCatalog::query()->with('priceLists')->findOrFail($id));
    }
    public function update(StoreSupplierCatalogRequest $request, string $id): SupplierCatalogResource
    {
        $catalog = SupplierCatalog::query()->findOrFail($id);
        $catalog->update($request->validated());
        return new SupplierCatalogResource($catalog->load('priceLists'));
    }
    public function storePrice(StoreSupplierPriceRequest $request, string $id): JsonResponse
    {
        $data = $request->validated();
        $price = $this->prices->addPrice(SupplierCatalog::query()->findOrFail($id), $data);
        return response()->json(['data' => SupplierCatalogResource::price($price)], 201);
    }
    public function price(Request $request, string $id): JsonResponse
    {
        $query = $request->validate(['quantity' => ['nullable', 'decimal:0,4', 'gt:0'], 'date' => ['nullable', 'date_format:Y-m-d']]);
        $price = $this->prices->priceFor(SupplierCatalog::query()->findOrFail($id), (string) ($query['quantity'] ?? '1'), (string) ($query['date'] ?? now()->toDateString()));
        return response()->json(['data' => $price !== null ? SupplierCatalogResource::price($price) : null]);
    }
    public function offers(Request $request): JsonResponse
    {
        $query = $request->validate(['sku' => ['required', 'string', 'max:100'], 'quantity' => ['nullable', 'decimal:0,4', 'gt:0']]);
        return response()->json(['data' => $this->prices->offersForSku((string) $query['sku'], (string) ($query['quantity'] ?? '1'), now()->toDateString())->all()]);
    }
}
