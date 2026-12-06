final class FrameworkAgreementController extends Controller
{
    public function __construct(private readonly FrameworkAgreementService $agreements, private readonly BlanketAgreementBalanceService $balances) {}
    public function lines(string $id): AnonymousResourceCollection
    {
        return SupplierContractLineResource::collection(SupplierContract::query()->findOrFail($id)->lines()->orderBy('price_valid_from')->get());
    }
    public function balance(string $id): JsonResponse
    {
        $contract = SupplierContract::query()->findOrFail($id);
        return response()->json(['data' => $this->balances->balance($contract)]);
    }
    public function storeLine(StoreContractLineRequest $request, string $id): JsonResponse
    {
        $data = $request->validated();
        return (new SupplierContractLineResource($this->agreements->addLine(SupplierContract::query()->findOrFail($id), $data)))->response()->setStatusCode(201);
    }
    public function callOff(StoreCallOffRequest $request, string $id): JsonResponse
    {
        $data = $request->validated();
        $order = $this->agreements->callOff(SupplierContract::query()->findOrFail($id), $data, $this->actorId($request));
        return response()->json(new PurchaseOrderResource($order->load('lines')), 201);
    }
}
