<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Observability\Application\Commands\DeleteRunbookCommand;
use Modules\Observability\Application\Commands\DeleteRunbookHandler;
use Modules\Observability\Application\Commands\SaveRunbookCommand;
use Modules\Observability\Application\Commands\SaveRunbookHandler;
use Modules\Observability\Application\Queries\AlertingQueries;
use Modules\Observability\Http\Requests\NoInputRequest;
use Modules\Observability\Http\Requests\SaveRunbookRequest;
use Modules\Observability\Http\Resources\PayloadResource;
use OpenApi\Attributes as OA;

/**
 * Runbooks linked to alert rules: remediation steps, diagnostic checks, escalation policy and on-call rotation.
 */
final class RunbookController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => []]];

    #[OA\Get(path: '/api/v1/admin/observability/runbooks', operationId: 'observabilityRunbooksIndex', summary: 'Runbooks', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Runbooks')])]
    public function index(NoInputRequest $request, AlertingQueries $queries): JsonResponse
    {
        return $this->successResponse(PayloadResource::collection($queries->runbooks()), __('observability.messages.listed'));
    }

    #[OA\Post(path: '/api/v1/admin/observability/runbooks', operationId: 'observabilityRunbooksStore', summary: 'Creates a runbook', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 201, description: 'Created'), new OA\Response(response: 422, description: 'Validation error')])]
    public function store(SaveRunbookRequest $request, SaveRunbookHandler $handler, AlertingQueries $queries): JsonResponse
    {
        $id = (string) $handler->handle(new SaveRunbookCommand(null, $request->validated()));

        return $this->createdResponse(new PayloadResource($queries->runbookById($id)), __('observability.messages.created'));
    }

    #[OA\Get(path: '/api/v1/admin/observability/runbooks/{id}', operationId: 'observabilityRunbooksShow', summary: 'One runbook', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Runbook'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $id, NoInputRequest $request, AlertingQueries $queries): JsonResponse
    {
        $runbook = $queries->runbookById($id);

        return $runbook === null ? $this->notFound() : $this->successResponse(new PayloadResource($runbook), __('observability.messages.loaded'));
    }

    #[OA\Put(path: '/api/v1/admin/observability/runbooks/{id}', operationId: 'observabilityRunbooksUpdate', summary: 'Updates a runbook', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Updated'), new OA\Response(response: 404, description: 'Not found')])]
    public function update(string $id, SaveRunbookRequest $request, SaveRunbookHandler $handler, AlertingQueries $queries): JsonResponse
    {
        if ($handler->handle(new SaveRunbookCommand($id, $request->validated())) === null) {
            return $this->notFound();
        }

        return $this->successResponse(new PayloadResource($queries->runbookById($id)), __('observability.messages.saved'));
    }

    #[OA\Delete(path: '/api/v1/admin/observability/runbooks/{id}', operationId: 'observabilityRunbooksDestroy', summary: 'Deletes a runbook (rules and incidents are detached)', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Deleted'), new OA\Response(response: 404, description: 'Not found')])]
    public function destroy(string $id, NoInputRequest $request, DeleteRunbookHandler $handler): JsonResponse
    {
        return $handler->handle(new DeleteRunbookCommand($id)) ? $this->successResponse(null, __('observability.messages.deleted')) : $this->notFound();
    }

    private function notFound(): JsonResponse
    {
        return $this->problemDetailsResponse(__('observability.errors.not_found_title'), __('observability.errors.not_found'), 404);
    }
}
