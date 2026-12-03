<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\CollaborationWorkspace\Application\Queries\ListApprovalCardDeliveriesQuery;
use Modules\CollaborationWorkspace\Http\Resources\DeliveryResource;
use OpenApi\Attributes as OA;

/**
 * The audit log of the approval cards sent into Teams and Slack: where, to whom, in which state and when it was actioned. Managers only.
 */
final class DeliveryController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/collaboration/deliveries', operationId: 'collaborationDeliveryList', summary: 'Approval cards sent to Teams and Slack, filterable by platform, card state, recipient and period', security: self::SECURITY, tags: ['Collaboration'], responses: [new OA\Response(response: 200, description: 'Page of deliveries')])]
    public function index(Request $request, ListApprovalCardDeliveriesQuery $query): JsonResponse
    {
        $page = $query->handle($request->query(), max(1, min(100, (int) $request->query('per_page', 25))));

        return $this->successResponse(DeliveryResource::collection($page->getCollection())->resolve(), 'OK', 200, [
            'current_page' => $page->currentPage(),
            'last_page' => $page->lastPage(),
            'per_page' => $page->perPage(),
            'total' => $page->total(),
        ]);
    }
}
