<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Controllers\PublicApi;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Integrations\Http\Requests\PublicApi\PublicTemplateIndexRequest;
use Modules\Integrations\Http\Resources\PublicApi\PublicTemplateResource;
use Modules\Integrations\Services\PublicApiQueries;
use OpenApi\Attributes as OA;

final class PublicTemplateController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly PublicApiQueries $queries) {}

    #[OA\Get(path: '/api/v1/public/templates', operationId: 'publicListTemplates', summary: 'List email and letter templates', description: 'Needs the templates:read scope. Active templates only.', security: [['apiKeyAuth' => []]], tags: ['Public API'], parameters: [
        new OA\Parameter(name: 'channel', in: 'query', schema: new OA\Schema(type: 'string')),
        new OA\Parameter(name: 'locale', in: 'query', schema: new OA\Schema(type: 'string')),
        new OA\Parameter(name: 'code', in: 'query', schema: new OA\Schema(type: 'string')),
    ], responses: [
        new OA\Response(response: 200, description: 'The templates', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 403, description: 'The key lacks the scope', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function index(PublicTemplateIndexRequest $request): JsonResponse
    {
        return $this->successResponse(PublicTemplateResource::collection($this->queries->templates($request->validated())), 'Templates retrieved');
    }
}
