<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSecurityVigilance\Application\Services\AlertService;
use Modules\PrivateSecurityVigilance\Http\Controllers\Concerns\InteractsWithPrivateSecurity;
use Modules\PrivateSecurityVigilance\Http\Requests\AcknowledgeRequest;
use Modules\PrivateSecurityVigilance\Http\Resources\AlertResource;
use Modules\PrivateSecurityVigilance\Models\OperationalAlert;
use OpenApi\Attributes as OA;

/**
 * Alert feed of the central operations room.
 */
final class AlertController extends Controller
{
    use ApiResponse;
    use InteractsWithPrivateSecurity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/private-security/alerts', operationId: 'privateSecurityAlertsIndex', summary: 'Alerts, most severe first (filters: status open|acknowledged, alert_type, severity)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alerts')])]
    public function index(AlertService $alerts): JsonResponse
    {
        Gate::authorize('viewAny', OperationalAlert::class);

        return $this->paged($alerts->list($this->filters(), $this->perPage()), AlertResource::class);
    }

    #[OA\Post(path: '/api/v1/private-security/alerts/{id}/acknowledge', operationId: 'privateSecurityAlertsAcknowledge', summary: 'Acknowledge an alert with the resolution notes', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alert')])]
    public function acknowledge(AcknowledgeRequest $request, string $id, AlertService $alerts): JsonResponse
    {
        Gate::authorize('update', OperationalAlert::query()->findOrFail($id));

        return $this->successResponse(new AlertResource($alerts->acknowledge($id, $this->userId(), $request->validated('resolution_notes'))), $this->message('alert_acknowledged'));
    }
}
