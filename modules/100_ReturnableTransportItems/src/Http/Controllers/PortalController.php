<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\ReturnableTransportItems\Application\Services\PickupRequestService;
use Modules\ReturnableTransportItems\Application\Services\PortalService;
use Modules\ReturnableTransportItems\Application\Services\RtiDictionary;
use Modules\ReturnableTransportItems\Application\Services\StatementService;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Http\Requests\PortalPickupRequest;
use Modules\ReturnableTransportItems\Http\Resources\PickupResource;
use OpenApi\Attributes as OA;

/**
 * Account-less statement portal of customers and carriers: the unguessable token of the e-mailed link is the credential and selects the company and the
 * counterparty. The customer sees what it holds (free period left or overdue) and asks for an empty pickup on the next truck route.
 */
final class PortalController extends Controller
{
    use ApiResponse;

    #[OA\Get(path: '/api/v1/public/rti-portal/dictionary', operationId: 'rtiPortalDictionary', summary: 'Texts of the portal in the language of the request', tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Texts')])]
    public function dictionary(RtiDictionary $dictionary): JsonResponse
    {
        return $this->successResponse($dictionary->phrases(app()->getLocale(), 'RTI.PORTAL.'));
    }

    #[OA\Get(path: '/api/v1/public/rti-portal/{token}', operationId: 'rtiPortalStatement', summary: 'Custody statement of the counterparty behind the link', tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function statement(string $token, PortalService $portal, StatementService $statements): JsonResponse
    {
        return $this->successResponse($portal->withToken($token, fn (CounterpartyType $type, string $id): array => $statements->statement($type, $id)));
    }

    #[OA\Post(path: '/api/v1/public/rti-portal/{token}/pickup-requests', operationId: 'rtiPortalPickupStore', summary: 'Request the pickup of empty items on the next truck route', tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Pickup request')])]
    public function requestPickup(PortalPickupRequest $request, string $token, PortalService $portal, PickupRequestService $pickups): JsonResponse
    {
        $pickup = $portal->withToken($token, fn (CounterpartyType $type, string $id) => $pickups->create($type, $id, $request->validated(), 'portal'));

        return $this->createdResponse(new PickupResource($pickup), app(RtiDictionary::class)->text(app()->getLocale(), 'RTI.MSG.pickup_saved'));
    }

    #[OA\Get(path: '/api/v1/public/rti-portal/{token}/pickup-requests', operationId: 'rtiPortalPickupIndex', summary: 'Pickup requests of the counterparty behind the link', tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Pickup requests')])]
    public function pickups(string $token, PortalService $portal, PickupRequestService $pickups): JsonResponse
    {
        $page = $portal->withToken($token, fn (CounterpartyType $type, string $id) => $pickups->paginate(['counterparty_type' => $type->value, 'counterparty_id' => $id], 50));

        return $this->successResponse(PickupResource::collection($page->items()));
    }
}
