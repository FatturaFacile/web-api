<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Observability\Application\Commands\DeleteAlertRuleCommand;
use Modules\Observability\Application\Commands\DeleteAlertRuleHandler;
use Modules\Observability\Application\Commands\SaveAlertRuleCommand;
use Modules\Observability\Application\Commands\SaveAlertRuleHandler;
use Modules\Observability\Application\Queries\AlertingQueries;
use Modules\Observability\Http\Requests\NoInputRequest;
use Modules\Observability\Http\Requests\SaveAlertRuleRequest;
use Modules\Observability\Http\Resources\PayloadResource;
use OpenApi\Attributes as OA;

/**
 * Alert rules (latency, errors, queue, database, connectors, health) with severity, window, cooldown and notification channels.
 */
final class AlertRuleController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => []]];

    #[OA\Get(path: '/api/v1/admin/observability/alert-rules', operationId: 'observabilityAlertRulesIndex', summary: 'Alert rules with their open incident count', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function index(NoInputRequest $request, AlertingQueries $queries): JsonResponse
    {
        return $this->successResponse(PayloadResource::collection($queries->rules()), __('observability.messages.listed'));
    }

    #[OA\Post(path: '/api/v1/admin/observability/alert-rules', operationId: 'observabilityAlertRulesStore', summary: 'Creates an alert rule', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 201, description: 'Created'), new OA\Response(response: 422, description: 'Validation error')])]
    public function store(SaveAlertRuleRequest $request, SaveAlertRuleHandler $handler, AlertingQueries $queries): JsonResponse
    {
        $id = (string) $handler->handle(new SaveAlertRuleCommand(null, $request->validated()));

        return $this->createdResponse(new PayloadResource($queries->rule($id)), __('observability.messages.created'));
    }

    #[OA\Get(path: '/api/v1/admin/observability/alert-rules/{id}', operationId: 'observabilityAlertRulesShow', summary: 'One alert rule', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Rule'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $id, NoInputRequest $request, AlertingQueries $queries): JsonResponse
    {
        $rule = $queries->rule($id);

        return $rule === null ? $this->notFound() : $this->successResponse(new PayloadResource($rule), __('observability.messages.loaded'));
    }

    #[OA\Put(path: '/api/v1/admin/observability/alert-rules/{id}', operationId: 'observabilityAlertRulesUpdate', summary: 'Updates an alert rule', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Updated'), new OA\Response(response: 404, description: 'Not found')])]
    public function update(string $id, SaveAlertRuleRequest $request, SaveAlertRuleHandler $handler, AlertingQueries $queries): JsonResponse
    {
        if ($handler->handle(new SaveAlertRuleCommand($id, $request->validated())) === null) {
            return $this->notFound();
        }

        return $this->successResponse(new PayloadResource($queries->rule($id)), __('observability.messages.saved'));
    }

    #[OA\Delete(path: '/api/v1/admin/observability/alert-rules/{id}', operationId: 'observabilityAlertRulesDestroy', summary: 'Deletes an alert rule and resolves its open incidents', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Deleted'), new OA\Response(response: 404, description: 'Not found')])]
    public function destroy(string $id, NoInputRequest $request, DeleteAlertRuleHandler $handler): JsonResponse
    {
        return $handler->handle(new DeleteAlertRuleCommand($id)) ? $this->successResponse(null, __('observability.messages.deleted')) : $this->notFound();
    }

    private function notFound(): JsonResponse
    {
        return $this->problemDetailsResponse(__('observability.errors.not_found_title'), __('observability.errors.not_found'), 404);
    }
}
