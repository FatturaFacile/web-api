<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PagoPaEbillHub\Application\Services\PagoPaConfigService;
use Modules\PagoPaEbillHub\Http\Controllers\Concerns\InteractsWithHub;
use Modules\PagoPaEbillHub\Http\Requests\SavePagoPaConfigRequest;
use Modules\PagoPaEbillHub\Http\Resources\PagoPaConfigResource;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use OpenApi\Attributes as OA;

/**
 * Creditor institutions (pagoPA intermediary configuration of a company).
 */
final class PagoPaConfigController extends Controller
{
    use ApiResponse;
    use InteractsWithHub;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fiscal/pagopa/configs', operationId: 'pagopaConfigsIndex', summary: 'Creditor institution configurations', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Configurations')])]
    public function index(PagoPaConfigService $service): JsonResponse
    {
        Gate::authorize('viewAny', PagoPaIntermediaryConfig::class);

        return $this->paged($service->paginate($this->perPage()), PagoPaConfigResource::class);
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/configs', operationId: 'pagopaConfigsStore', summary: 'Register a creditor institution', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 201, description: 'Configuration')])]
    public function store(SavePagoPaConfigRequest $request, PagoPaConfigService $service): JsonResponse
    {
        Gate::authorize('create', PagoPaIntermediaryConfig::class);

        return $this->createdResponse(new PagoPaConfigResource($service->create($request->validated(), $this->userId())), $this->message('config_saved'));
    }

    #[OA\Get(path: '/api/v1/fiscal/pagopa/configs/{id}', operationId: 'pagopaConfigsShow', summary: 'A creditor institution configuration', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Configuration')])]
    public function show(string $id, PagoPaConfigService $service): JsonResponse
    {
        $config = $service->find($id);
        Gate::authorize('view', $config);

        return $this->successResponse(new PagoPaConfigResource($config), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/fiscal/pagopa/configs/{id}', operationId: 'pagopaConfigsUpdate', summary: 'Change a creditor institution configuration (secrets are write-only)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Configuration')])]
    public function update(SavePagoPaConfigRequest $request, string $id, PagoPaConfigService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PagoPaConfigResource($service->update($id, $request->validated(), $this->userId())), $this->message('config_saved'));
    }

    #[OA\Delete(path: '/api/v1/fiscal/pagopa/configs/{id}', operationId: 'pagopaConfigsDestroy', summary: 'Remove a creditor institution without positions', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, PagoPaConfigService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('config_deleted'));
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/configs/{id}/test-connection', operationId: 'pagopaConfigsTestConnection', summary: 'Check the credentials and the reachability of the technical partner', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Result')])]
    public function testConnection(string $id, PagoPaConfigService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse($service->testConnection($id), $this->message('connection_tested'));
    }
}
