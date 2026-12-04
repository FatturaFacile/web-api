<?php

declare(strict_types=1);

namespace Modules\Procurement\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Procurement\Http\Controllers\Concerns\ProcurementControllerHelpers;
use Modules\Procurement\Http\Requests\GrIrClosingPeriodRequest;
use Modules\Procurement\Http\Requests\ReverseGrIrClosingRequest;
use Modules\Procurement\Http\Resources\GrIrClosingRunResource;
use Modules\Procurement\Models\GrIrClosingRun;
use Modules\Procurement\Services\GrIrPeriodClosingService;
use OpenApi\Attributes as OA;

/**
 * Mod 048: month-end closing of GR/IR (fatture da ricevere): preview of the goods received not invoiced, the closing run
 * that posts the accrual, the history of the closings and the manual reversal.
 */
#[OA\Tag(name: 'Procurement GR/IR Closing', description: 'Month-end accrual of the goods received not invoiced and its reversal')]
final class GrIrPeriodClosingController extends Controller
{
    use ApiResponse;
    use ProcurementControllerHelpers;

    public function __construct(private readonly GrIrPeriodClosingService $closing) {}

    #[OA\Get(path: '/api/v1/procurement/grir-closings/preview', operationId: 'procurementGrIrClosingsPreview', summary: 'Preview the GR/IR closing of a month', description: 'Goods received not invoiced at the end of the month, valued at the order price in the accounting currency, with the accounts of the accounting standard of the company. Nothing is posted.', tags: ['Procurement GR/IR Closing'], security: [['bearerAuth' => [], 'tenantHeader' => []]], parameters: [new OA\Parameter(name: 'period', in: 'query', required: true, schema: new OA\Schema(type: 'string', example: '2028-11'))], responses: [new OA\Response(response: 200, description: 'Accrual preview'), new OA\Response(response: 422, description: 'Invalid period')])]
    public function preview(GrIrClosingPeriodRequest $request): JsonResponse
    {
        $preview = $this->closing->preview($this->tenantId(), $this->period($request));

        return $this->successResponse([
            'period_key' => $preview['period_key'],
            'period_end' => $preview['period_end'],
            'reversal_date' => $preview['reversal_date'],
            'accounts' => $preview['accounts']->toArray(),
            'currency' => $preview['currency'],
            'total_amount' => $preview['total_amount'],
            'line_count' => $preview['line_count'],
            'lines' => array_map(static fn ($line): array => $line->toArray(), $preview['lines']),
            'existing_run' => $preview['existing_run'] !== null ? (new GrIrClosingRunResource($preview['existing_run']))->resolve() : null,
        ], __('grir_closing.messages.preview_retrieved'));
    }

    #[OA\Post(path: '/api/v1/procurement/grir-closings', operationId: 'procurementGrIrClosingsRun', summary: 'Close the GR/IR of a month', description: 'Persists the closing with its lines and posts the accrual (debit clearing, credit accrued liability). Idempotent per month: a month already closed returns the existing closing with 200. The reversal is posted on the first day of the next month.', tags: ['Procurement GR/IR Closing'], security: [['bearerAuth' => [], 'tenantHeader' => []]], responses: [new OA\Response(response: 201, description: 'Closing posted'), new OA\Response(response: 200, description: 'Month already closed'), new OA\Response(response: 422, description: 'Invalid period or fiscal period closed')])]
    public function run(GrIrClosingPeriodRequest $request): JsonResponse
    {
        $result = $this->closing->run($this->tenantId(), $this->period($request), $this->actorId($request));
        $resource = new GrIrClosingRunResource($result['run']->loadMissing('lines'));

        return $result['created']
            ? $this->createdResponse($resource, __('grir_closing.messages.closed'))
            : $this->successResponse($resource, __('grir_closing.messages.already_closed'));
    }

    #[OA\Get(path: '/api/v1/procurement/grir-closings', operationId: 'procurementGrIrClosingsIndex', summary: 'GR/IR closings', tags: ['Procurement GR/IR Closing'], security: [['bearerAuth' => [], 'tenantHeader' => []]], responses: [new OA\Response(response: 200, description: 'Closings, newest period first')])]
    public function index(Request $request): JsonResponse
    {
        $page = GrIrClosingRun::query()->orderByDesc('period_key')->paginate($this->perPage($request));

        return $this->successResponse(GrIrClosingRunResource::collection($page->items()), __('grir_closing.messages.list_retrieved'), 200, [
            'total' => $page->total(),
            'per_page' => $page->perPage(),
            'current_page' => $page->currentPage(),
            'last_page' => $page->lastPage(),
        ]);
    }

    #[OA\Get(path: '/api/v1/procurement/grir-closings/{id}', operationId: 'procurementGrIrClosingsShow', summary: 'A GR/IR closing with its lines', tags: ['Procurement GR/IR Closing'], security: [['bearerAuth' => [], 'tenantHeader' => []]], responses: [new OA\Response(response: 200, description: 'Closing with lines'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new GrIrClosingRunResource(GrIrClosingRun::query()->with('lines')->findOrFail($id)), __('grir_closing.messages.retrieved'));
    }

    #[OA\Post(path: '/api/v1/procurement/grir-closings/{id}/reverse', operationId: 'procurementGrIrClosingsReverse', summary: 'Reverse the accrual of a closing', description: 'Posts the reversal entry now (or on reversal_date) when the automatic reversal of the first day of the next period is still pending.', tags: ['Procurement GR/IR Closing'], security: [['bearerAuth' => [], 'tenantHeader' => []]], responses: [new OA\Response(response: 200, description: 'Accrual reversed'), new OA\Response(response: 422, description: 'Nothing to reverse or already reversed')])]
    public function reverse(string $id, ReverseGrIrClosingRequest $request): JsonResponse
    {
        $run = GrIrClosingRun::query()->findOrFail($id);
        $validated = $request->validated();

        $reversed = $this->closing->reverse($run, $validated['reason'] ?? null, $this->actorId($request), $validated['reversal_date'] ?? null);

        return $this->successResponse(new GrIrClosingRunResource($reversed), __('grir_closing.messages.reversed'));
    }

    private function period(GrIrClosingPeriodRequest $request): CarbonImmutable
    {
        return CarbonImmutable::createFromFormat('!Y-m', (string) $request->validated('period'));
    }
}
