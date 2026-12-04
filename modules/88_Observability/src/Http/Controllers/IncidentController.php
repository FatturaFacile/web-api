<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Observability\Application\Commands\ChangeIncidentStatusCommand;
use Modules\Observability\Application\Commands\ChangeIncidentStatusHandler;
use Modules\Observability\Application\Commands\PublishIncidentCommand;
use Modules\Observability\Application\Commands\PublishIncidentHandler;
use Modules\Observability\Application\Queries\AlertingQueries;
use Modules\Observability\Domain\Enums\AlertSeverity;
use Modules\Observability\Http\Requests\NoInputRequest;
use Modules\Observability\Http\Requests\PublishIncidentRequest;
use Modules\Observability\Http\Resources\PayloadResource;
use OpenApi\Attributes as OA;

/**
 * Alert incidents: the list, acknowledgement, manual resolution and the publication on the public status page.
 */
final class IncidentController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => []]];

    #[OA\Get(path: '/api/v1/admin/observability/incidents', operationId: 'observabilityIncidentsIndex', summary: 'Alert incidents (status: active, open, acknowledged, resolved; severity: info, warning, critical)', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Incidents')])]
    public function index(NoInputRequest $request, AlertingQueries $queries): JsonResponse
    {
        $status = $request->query('status');
        $severity = $request->query('severity');
        $tenant = $request->query('tenant_id');

        return $this->successResponse(PayloadResource::collection($queries->incidents(
            is_string($status) && in_array($status, ['active', 'open', 'acknowledged', 'resolved'], true) ? $status : null,
            is_string($severity) && in_array($severity, AlertSeverity::values(), true) ? $severity : null,
            is_string($tenant) && preg_match('/^[0-9a-f-]{36}$/i', $tenant) === 1 ? $tenant : null,
        )), __('observability.messages.listed'));
    }

    #[OA\Post(path: '/api/v1/admin/observability/incidents/{id}/acknowledge', operationId: 'observabilityIncidentsAcknowledge', summary: 'Acknowledges an open incident', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Acknowledged'), new OA\Response(response: 409, description: 'Not possible in the current state')])]
    public function acknowledge(string $id, NoInputRequest $request, ChangeIncidentStatusHandler $handler): JsonResponse
    {
        return $this->change($id, 'acknowledge', $request, $handler);
    }

    #[OA\Post(path: '/api/v1/admin/observability/incidents/{id}/resolve', operationId: 'observabilityIncidentsResolve', summary: 'Resolves an incident by hand', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Resolved'), new OA\Response(response: 409, description: 'Not possible in the current state')])]
    public function resolve(string $id, NoInputRequest $request, ChangeIncidentStatusHandler $handler): JsonResponse
    {
        return $this->change($id, 'resolve', $request, $handler);
    }

    #[OA\Put(path: '/api/v1/admin/observability/incidents/{id}/publication', operationId: 'observabilityIncidentsPublish', summary: 'Shows or hides an incident on the public status page', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Saved'), new OA\Response(response: 409, description: 'Tenant incidents are never public')])]
    public function publish(string $id, PublishIncidentRequest $request, PublishIncidentHandler $handler, AlertingQueries $queries): JsonResponse
    {
        $title = $request->validated('title');
        $message = $request->validated('message');

        if (! $handler->handle(new PublishIncidentCommand($id, $request->boolean('public'), is_string($title) ? $title : null, is_string($message) ? $message : null))) {
            return $this->problemDetailsResponse(__('observability.errors.incident_conflict_title'), __('observability.errors.incident_not_publishable'), 409);
        }

        return $this->successResponse(PayloadResource::collection(collect($queries->incidents())->where('id', $id)->values()), __('observability.messages.saved'));
    }

    private function change(string $id, string $action, NoInputRequest $request, ChangeIncidentStatusHandler $handler): JsonResponse
    {
        $actor = $request->user()?->email;

        if (! $handler->handle(new ChangeIncidentStatusCommand($id, $action, is_string($actor) ? $actor : null))) {
            return $this->problemDetailsResponse(__('observability.errors.incident_conflict_title'), __('observability.errors.incident_transition'), 409);
        }

        return $this->successResponse(null, __('observability.messages.saved'));
    }
}
