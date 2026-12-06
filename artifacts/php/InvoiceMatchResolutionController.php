final class InvoiceMatchResolutionController extends Controller
{
    public function __construct(
        private readonly InvoiceMatchResolutionService $resolutions,
        private readonly InvoiceMatchingQueryService $queries,
    ) {}
    public function requestCreditNote(RequestCreditNoteRequest $request, string $id): JsonResponse
    {
        $run = $this->resolutions->requestCreditNote(
            $this->run($id),
            $this->actorId($request),
            (string) $request->validated('reason'),
            $request->validated('expected_credit_amount') !== null ? (string) $request->validated('expected_credit_amount') : null,
        );
        return $this->respond($run, 'credit_note_requested');
    }
    public function rematch(RematchInvoiceRequest $request, string $id): JsonResponse
    {
        $run = $this->resolutions->rematch($this->run($id), $this->actorId($request), $request->validated('reason'));
        return $this->respond($run, 'rematched');
    }
    public function partialResolution(PartialInvoiceResolutionRequest $request, string $id): JsonResponse
    {
        $run = $this->resolutions->resolvePartially($this->run($id), $this->actorId($request), (string) $request->validated('reason'), array_values($request->validated('line_ids')));
        return $this->respond($run, 'partially_resolved');
    }
    public function override(OverrideInvoiceMatchRequest $request, string $id): JsonResponse
    {
        $run = $this->resolutions->override($this->run($id), $this->actorId($request), (string) $request->validated('reason'));
        return $this->respond($run, 'overridden');
    }
    private function run(string $id): InvoiceMatchingRun
    {
        return InvoiceMatchingRun::query()->findOrFail($id);
    }
    private function respond(InvoiceMatchingRun $run, string $message): JsonResponse
    {
        return $this->successResponse(new InvoiceMatchRunResource($this->queries->find((string) $run->id)), __("procurement.invoice_matching.messages.{$message}"));
    }
}
