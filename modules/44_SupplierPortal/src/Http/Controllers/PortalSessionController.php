<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\PortalAccessToken;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Http\Requests\MagicLinkRedeemRequest;
use Modules\SupplierPortal\Http\Requests\ProfileChangeRequest;
use Modules\SupplierPortal\Http\Resources\ActivityLogResource;
use Modules\SupplierPortal\Http\Resources\ProfileChangeResource;
use Modules\SupplierPortal\Models\SupplierActivityLog;
use Modules\SupplierPortal\Models\SupplierProfileChange;
use Modules\SupplierPortal\Services\PortalComplianceService;
use Modules\SupplierPortal\Services\PortalDashboardService;
use Modules\SupplierPortal\Services\PortalProfileService;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use Modules\SupplierPortal\Services\SupplierMagicLinkService;
use OpenApi\Attributes as OA;

/**
 * Session, home page, compliance matrix, company data and own activity of the supplier on its portal. Everything is
 * read from the supplier behind the token, never from the request.
 */
final class PortalSessionController extends Controller
{
    public function __construct(
        private readonly SupplierMagicLinkService $links,
        private readonly PortalDashboardService $dashboard,
        private readonly PortalComplianceService $compliance,
        private readonly PortalProfileService $profile,
        private readonly SupplierActivityLogger $activity,
    ) {}

    #[OA\Post(path: '/api/v1/supplier-self-service/auth/exchange', operationId: 'supplierPortalExchangeMagicLink', description: 'Exchanges a single-use magic link for a session token (X-Supplier-Token of the following calls). The link works once and expires; the answer says which record the link was sent for so the portal can open it.', summary: 'Exchange a magic link for a session', requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [new OA\Property(property: 'token', type: 'string')])), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Session', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(response: 404, description: 'Unknown link'),
        new OA\Response(response: 410, description: 'Expired or already used'),
    ])]
    public function exchange(MagicLinkRedeemRequest $request): JsonResponse
    {
        return response()->json(['data' => $this->links->redeem((string) $request->validated('token'), $request)]);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/logout', operationId: 'supplierPortalLogout', description: 'Ends the session of the token.', summary: 'Sign out', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Signed out', content: new OA\JsonContent(properties: [new OA\Property(property: 'logged_out', type: 'boolean')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function logout(Request $request): JsonResponse
    {
        /** @var PortalAccessToken $access */
        $access = $request->attributes->get('portalAccess');
        $this->links->logout($access, $request, $this->supplier($request));

        return response()->json(['logged_out' => true]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/dashboard', operationId: 'supplierPortalDashboard', description: 'Open requests for quotation, orders waiting for confirmation, counter-proposals and shipments on their way, documents expiring or missing, and the invoices by processing and payment status.', summary: 'Home page numbers', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Numbers', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function dashboard(Request $request): JsonResponse
    {
        return response()->json(['data' => $this->dashboard->summary($this->supplier($request))]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/compliance', operationId: 'supplierPortalCompliance', description: 'Every document the buyer requires with the state of the latest one sent: missing, pending verification, valid, expiring, expired or rejected.', summary: 'Compliance matrix', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Matrix', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function compliance(Request $request): JsonResponse
    {
        return response()->json(['data' => $this->compliance->matrix($this->supplier($request))]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/profile', operationId: 'supplierPortalProfile', description: 'The company data the buyer holds for the supplier; the IBAN is masked.', summary: 'Company profile', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Profile', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function profile(Request $request): JsonResponse
    {
        return response()->json(['data' => $this->profile->current($this->supplier($request))]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/profile-changes', operationId: 'supplierPortalProfileChanges', description: 'The requests of the supplier to change its company data, newest first.', summary: 'My profile change requests', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Requests', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function profileChanges(Request $request): AnonymousResourceCollection
    {
        return ProfileChangeResource::collection(SupplierProfileChange::query()->where('supplier_id', $this->supplier($request)->id)->orderByDesc('created_at')->limit(100)->get());
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/profile-changes', operationId: 'supplierPortalRequestProfileChange', description: 'Asks to change the company name, e-mail, phone, PEC or SDI code. Nothing changes until the buyer approves; one request is open at a time. Bank details have their own request.', summary: 'Request a company data change', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 201, description: 'Request received', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function requestProfileChange(ProfileChangeRequest $request): JsonResponse
    {
        $supplier = $this->supplier($request);
        $change = $this->profile->request($supplier, $request->safe()->only(SupplierProfileChange::Fields), $request->validated('reason'));
        $this->activity->supplier($request, 'profile_change_requested', 'profile_change', (string) $change->id, $change->current_values, $change->requested_values);

        return (new ProfileChangeResource($change))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/activity', operationId: 'supplierPortalActivity', description: 'The activity log of the supplier: sign-ins, downloads, quotes, confirmations, shipments, documents, invoices and changes, newest first.', summary: 'My activity', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Entries', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function activity(Request $request): AnonymousResourceCollection
    {
        return ActivityLogResource::collection(SupplierActivityLog::query()->where('supplier_id', $this->supplier($request)->id)->where('actor_type', 'supplier')->orderByDesc('created_at')->limit(200)->get());
    }

    private function supplier(Request $request): Supplier
    {
        return $request->attributes->get('portalSupplier');
    }
}
