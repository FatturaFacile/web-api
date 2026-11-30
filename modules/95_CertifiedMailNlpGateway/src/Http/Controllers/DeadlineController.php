<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CertifiedMailNlpGateway\Application\Services\DashboardService;
use Modules\CertifiedMailNlpGateway\Application\Services\DeadlineService;
use Modules\CertifiedMailNlpGateway\Application\Services\MessageQueries;
use Modules\CertifiedMailNlpGateway\Http\Controllers\Concerns\InteractsWithCertifiedMail;
use Modules\CertifiedMailNlpGateway\Http\Requests\ResolveDeadlineRequest;
use Modules\CertifiedMailNlpGateway\Http\Resources\DeadlineResource;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;
use OpenApi\Attributes as OA;

/**
 * Peremptory deadlines extracted from the acts, and the KPIs of the command center.
 */
final class DeadlineController extends Controller
{
    use ApiResponse;
    use InteractsWithCertifiedMail;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/certified-mail/deadlines', operationId: 'certifiedMailDeadlinesIndex', summary: 'Peremptory deadlines (filter by urgency_level, status, message_id, due_from, due_to)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Deadlines')])]
    public function index(MessageQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ExtractedLegalDeadline::class);

        return $this->paged($queries->deadlines($this->filters(), $this->perPage()), DeadlineResource::class);
    }

    #[OA\Post(path: '/api/v1/certified-mail/deadlines/{id}/resolve', operationId: 'certifiedMailDeadlinesResolve', summary: 'Mark a deadline as resolved and close its task', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Deadline')])]
    public function resolve(ResolveDeadlineRequest $request, string $id, DeadlineService $deadlines): JsonResponse
    {
        Gate::authorize('update', ExtractedLegalDeadline::query()->findOrFail($id));

        return $this->successResponse(new DeadlineResource($deadlines->resolve($id, $this->userId(), $request->validated('resolution_note'))), $this->message('deadline_resolved'));
    }

    #[OA\Get(path: '/api/v1/certified-mail/dashboard-stats', operationId: 'certifiedMailDashboardStats', summary: 'KPIs: deadlines by traffic light, escalations, unverified signatures, pending preservation', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Stats')])]
    public function stats(DashboardService $dashboard, DeadlineService $deadlines): JsonResponse
    {
        Gate::authorize('viewAny', ExtractedLegalDeadline::class);
        $deadlines->refreshAll();

        return $this->successResponse($dashboard->stats(), $this->message('loaded'));
    }
}
