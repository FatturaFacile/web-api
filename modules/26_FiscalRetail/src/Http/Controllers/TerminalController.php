<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\PosSession;
use App\Models\PosTerminal;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Validation\ValidationException;
use Modules\FiscalRetail\Http\Requests\PosTerminalRequest;
use Modules\FiscalRetail\Http\Resources\PosTerminalResource;
use OpenApi\Attributes as OA;

/**
 * Configuration of the tills: branch, warehouse, price list, payment terminal, fiscal printer and accepted payment methods.
 */
final class TerminalController extends Controller
{
    #[OA\Get(path: '/api/v1/fiscal-retail/pos/terminals', operationId: 'listRetailTerminals', description: 'The tills of the company with their configuration.', summary: 'List the tills', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 200, description: 'Tills'),
    ])]
    public function index(): JsonResponse
    {
        $this->authorize('viewAny', PosTerminal::class);

        return response()->json(['data' => PosTerminalResource::collection(PosTerminal::query()->orderBy('terminal_code')->get())->resolve()]);
    }

    #[OA\Post(path: '/api/v1/fiscal-retail/pos/terminals', operationId: 'storeRetailTerminal', description: 'Registers a till with its configuration.', summary: 'Register a till', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 201, description: 'Till registered'),
        new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function store(PosTerminalRequest $request): JsonResponse
    {
        $this->authorize('create', PosTerminal::class);

        $terminal = PosTerminal::create($request->validated());

        return (new PosTerminalResource($terminal->refresh()))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/fiscal-retail/pos/terminals/{id}', operationId: 'showRetailTerminal', description: 'One till with its configuration.', summary: 'Show a till', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Till'),
        new OA\Response(response: 404, description: 'Not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function show(string $id): JsonResponse
    {
        $terminal = PosTerminal::query()->findOrFail($id);
        $this->authorize('view', $terminal);

        return response()->json(['data' => (new PosTerminalResource($terminal))->resolve()]);
    }

    #[OA\Put(path: '/api/v1/fiscal-retail/pos/terminals/{id}', operationId: 'updateRetailTerminal', description: 'Changes the configuration of a till.', summary: 'Update a till', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Till updated'),
        new OA\Response(response: 404, description: 'Not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function update(PosTerminalRequest $request, string $id): JsonResponse
    {
        $terminal = PosTerminal::query()->findOrFail($id);
        $this->authorize('update', $terminal);

        $terminal->update($request->validated());

        return response()->json(['data' => (new PosTerminalResource($terminal->refresh()))->resolve()]);
    }

    #[OA\Delete(path: '/api/v1/fiscal-retail/pos/terminals/{id}', operationId: 'deleteRetailTerminal', description: 'Removes a till that has no open session; its sales and sessions stay in the archive.', summary: 'Delete a till', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 204, description: 'Till deleted'),
        new OA\Response(response: 404, description: 'Not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 422, description: 'The till has an open session', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function destroy(string $id): Response
    {
        $terminal = PosTerminal::query()->findOrFail($id);
        $this->authorize('delete', $terminal);

        if (PosSession::query()->where('pos_terminal_id', $terminal->id)->where('status', 'open')->exists()) {
            throw ValidationException::withMessages(['id' => __('pos.terminal_has_open_session')]);
        }

        $terminal->delete();

        return response()->noContent();
    }
}
