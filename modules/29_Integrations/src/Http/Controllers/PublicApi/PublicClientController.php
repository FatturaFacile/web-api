<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Controllers\PublicApi;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Support\Http\RequestedPerPage;
use Illuminate\Http\JsonResponse;
use Modules\Integrations\Http\Requests\PublicApi\PublicClientIndexRequest;
use Modules\Integrations\Http\Resources\PublicApi\PublicClientResource;
use Modules\Integrations\Services\PublicApiQueries;
use OpenApi\Attributes as OA;

final class PublicClientController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly PublicApiQueries $queries) {}

    #[OA\Get(path: '/api/v1/public/clients', operationId: 'publicListClients', summary: 'List clients', description: 'Needs the clients:read scope.', security: [['apiKeyAuth' => []]], tags: ['Public API'], parameters: [
        new OA\Parameter(name: 'search', in: 'query', schema: new OA\Schema(type: 'string', minLength: 2), description: 'Name, email, VAT number or fiscal code.'),
        new OA\Parameter(name: 'per_page', in: 'query', schema: new OA\Schema(type: 'integer', maximum: 200)),
    ], responses: [
        new OA\Response(response: 200, description: 'A page of clients', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 403, description: 'The key lacks the scope', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function index(PublicClientIndexRequest $request): JsonResponse
    {
        $page = $this->queries->clients($request->validated('search'), RequestedPerPage::resolve(25));

        return $this->successResponse(PublicClientResource::collection($page->items()), 'Clients retrieved', meta: [
            'current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total(),
        ]);
    }
}
