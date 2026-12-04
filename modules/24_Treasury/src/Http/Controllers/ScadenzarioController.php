<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Treasury\Http\Requests\ScadenzarioRequest;
use Modules\Treasury\Services\ScadenzarioService;
use OpenApi\Attributes as OA;

/**
 * The unified scadenzario: receivables, payables and F24 payments of a period on one calendar.
 */
final class ScadenzarioController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly ScadenzarioService $scadenzario) {}

    #[OA\Get(path: '/api/v1/treasury/scadenzario', operationId: 'getTreasuryScadenzario', summary: 'Unified scadenzario', description: 'What falls due in a period: customer receivables, supplier payables and F24 payments, in date order, with totals per currency. Default period: the last 30 and the next 60 days; at most 400 days.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Treasury'], parameters: [
        new OA\Parameter(name: 'from', in: 'query', schema: new OA\Schema(type: 'string', format: 'date')),
        new OA\Parameter(name: 'to', in: 'query', schema: new OA\Schema(type: 'string', format: 'date')),
        new OA\Parameter(name: 'sources[]', in: 'query', description: 'receivables, payables, f24 (all when omitted)', schema: new OA\Schema(type: 'array', items: new OA\Items(type: 'string'))),
    ], responses: [
        new OA\Response(response: 200, description: 'Entries and totals', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Invalid period', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
    ])]
    public function index(ScadenzarioRequest $request): JsonResponse
    {
        $result = $this->scadenzario->between($request->from(), $request->to(), $request->sources());

        return $this->successResponse($result['entries'], __('scadenzario.messages.listed'), meta: [
            'from' => $request->from()->toDateString(), 'to' => $request->to()->toDateString(), 'summary' => $result['summary'], 'truncated' => $result['truncated'],
        ]);
    }
}
