<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Controllers\PublicApi;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Integrations\Http\Requests\PublicApi\PublicF24DeadlineRequest;
use Modules\Integrations\Http\Resources\PublicApi\PublicF24DeadlineResource;
use Modules\Integrations\Services\PublicApiQueries;
use OpenApi\Attributes as OA;

final class PublicF24Controller extends Controller
{
    use ApiResponse;

    public function __construct(private readonly PublicApiQueries $queries) {}

    #[OA\Get(path: '/api/v1/public/f24/deadlines', operationId: 'publicListF24Deadlines', summary: 'Upcoming F24 deadlines', description: 'Needs the f24:read scope. Unpaid F24 forms with payment date and amount due.', security: [['apiKeyAuth' => []]], tags: ['Public API'], parameters: [
        new OA\Parameter(name: 'days_ahead', in: 'query', schema: new OA\Schema(type: 'integer', minimum: 1, maximum: 365, default: 60)),
        new OA\Parameter(name: 'include_overdue', in: 'query', schema: new OA\Schema(type: 'boolean', default: true)),
    ], responses: [
        new OA\Response(response: 200, description: 'The deadlines', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 403, description: 'The key lacks the scope', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function deadlines(PublicF24DeadlineRequest $request): JsonResponse
    {
        $forms = $this->queries->f24Deadlines((int) $request->validated('days_ahead', 60), $request->boolean('include_overdue', true));

        return $this->successResponse(PublicF24DeadlineResource::collection($forms), 'F24 deadlines retrieved', meta: [
            'total_payable' => number_format((float) $forms->sum('total_payable'), 2, '.', ''),
        ]);
    }
}
