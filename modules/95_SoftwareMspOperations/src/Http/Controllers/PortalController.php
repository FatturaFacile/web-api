<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\Contact;
use App\Models\PortalAccessToken;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Modules\SoftwareMspOperations\Application\Services\PortalService;
use Modules\SoftwareMspOperations\Application\Services\ReleaseNoteService;
use Modules\SoftwareMspOperations\Application\Services\TicketLookup;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\ActionRequest;
use Modules\SoftwareMspOperations\Http\Requests\PortalSeatRequestRequest;
use Modules\SoftwareMspOperations\Http\Requests\PortalTicketRequest;
use Modules\SoftwareMspOperations\Http\Resources\AssetResource;
use Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource;
use Modules\SoftwareMspOperations\Http\Resources\ContractResource;
use Modules\SoftwareMspOperations\Http\Resources\DeductionResource;
use Modules\SoftwareMspOperations\Http\Resources\ReleaseNoteResource;
use Modules\SoftwareMspOperations\Http\Resources\SeatEventResource;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;
use OpenApi\Attributes as OA;

/**
 * The MSP views of the customer portal (session of one customer): prepaid-hours balance and ledger, IT assets, cloud licenses with the pro-rata of a seat
 * change, release notes, and support requests linked to the assets.
 */
final class PortalController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['portalBearer' => []]];

    #[OA\Get(path: '/api/v1/portal/msp/overview', operationId: 'mspPortalOverview', summary: 'My hours, licenses and assets', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Overview')])]
    public function overview(Request $request, PortalService $portal): JsonResponse
    {
        $data = $portal->overview($this->customerId($request));

        return $this->successResponse([
            'contracts' => ContractResource::collection($data['contracts'])->resolve(),
            'subscriptions' => CloudSubscriptionResource::collection($data['subscriptions'])->resolve(),
            'assets_count' => $data['assets_count'],
            'open_tickets' => $data['open_tickets'],
            'pending_seat_requests' => SeatEventResource::collection($data['pending_seat_requests'])->resolve(),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/portal/msp/contracts/{id}/ledger', operationId: 'mspPortalLedger', summary: 'Consumption ledger of one of my contracts', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Ledger')])]
    public function ledger(string $id, Request $request, PortalService $portal, TicketLookup $tickets): JsonResponse
    {
        $page = $portal->ledger($this->customerId($request), $id, $this->perPage());
        $tickets->preload(array_values(array_filter(array_map(static fn (TicketTimeDeduction $entry): ?string => $entry->ticket_id !== null ? (string) $entry->ticket_id : null, $page->items()))));

        return $this->listed(DeductionResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Get(path: '/api/v1/portal/msp/assets', operationId: 'mspPortalAssets', summary: 'My IT assets', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Assets')])]
    public function assets(Request $request, PortalService $portal): JsonResponse
    {
        return $this->listed(AssetResource::collection($portal->assetsOf($this->customerId($request)))->resolve());
    }

    #[OA\Get(path: '/api/v1/portal/msp/cloud-subscriptions', operationId: 'mspPortalSubscriptions', summary: 'My cloud licenses', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Subscriptions')])]
    public function subscriptions(Request $request, PortalService $portal): JsonResponse
    {
        return $this->listed(CloudSubscriptionResource::collection($portal->subscriptionsOf($this->customerId($request)))->resolve());
    }

    #[OA\Get(path: '/api/v1/portal/msp/cloud-subscriptions/{id}/seat-preview', operationId: 'mspPortalSeatPreview', summary: 'Pro-rata cost of a seat change', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function seatPreview(string $id, Request $request, PortalService $portal): JsonResponse
    {
        $effective = CarbonImmutable::parse((string) $request->query('effective_date', now()->toDateString()));

        return $this->successResponse($portal->seatPreview($this->customerId($request), $id, (string) $request->query('new_quantity', ''), $effective), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/portal/msp/cloud-subscriptions/{id}/seat-requests', operationId: 'mspPortalSeatRequest', summary: 'Ask for more or fewer seats', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 201, description: 'Seat request')])]
    public function requestSeats(string $id, PortalSeatRequestRequest $request, PortalService $portal): JsonResponse
    {
        $data = $request->validated();
        $event = $portal->requestSeatChange($this->customerId($request), $id, (string) $data['new_quantity'], CarbonImmutable::parse((string) $data['effective_date']), $data['reason'] ?? null);

        return $this->createdResponse(new SeatEventResource($event->load('subscription.customer')), $this->message('seat_request_sent'));
    }

    #[OA\Get(path: '/api/v1/portal/msp/seat-requests', operationId: 'mspPortalSeatRequests', summary: 'Seat changes proposed to me', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Seat requests')])]
    public function seatRequests(Request $request, PortalService $portal): JsonResponse
    {
        return $this->listed(SeatEventResource::collection($portal->seatRequests($this->customerId($request)))->resolve());
    }

    #[OA\Post(path: '/api/v1/portal/msp/seat-requests/{id}/approve', operationId: 'mspPortalSeatApprove', summary: 'Approve a proposed seat change', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Seat event')])]
    public function approve(string $id, ActionRequest $request, PortalService $portal): JsonResponse
    {
        return $this->successResponse(new SeatEventResource($portal->decideSeatRequest($this->customerId($request), $id, true)->load('subscription.customer')), $this->message('seat_change_approved'));
    }

    #[OA\Post(path: '/api/v1/portal/msp/seat-requests/{id}/reject', operationId: 'mspPortalSeatReject', summary: 'Reject a proposed seat change', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Seat event')])]
    public function reject(string $id, ActionRequest $request, PortalService $portal): JsonResponse
    {
        return $this->successResponse(new SeatEventResource($portal->decideSeatRequest($this->customerId($request), $id, false)->load('subscription.customer')), $this->message('seat_change_rejected'));
    }

    #[OA\Get(path: '/api/v1/portal/msp/release-notes', operationId: 'mspPortalReleaseNotes', summary: 'Release notes published for me', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Notes')])]
    public function releaseNotes(Request $request, PortalService $portal): JsonResponse
    {
        return $this->listed(ReleaseNoteResource::collection($portal->releaseNotes($this->customerId($request)))->resolve());
    }

    #[OA\Get(path: '/api/v1/portal/msp/release-notes/{id}/download', operationId: 'mspPortalReleaseNoteDownload', summary: 'Download a release note as markdown', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'Markdown file')])]
    public function download(string $id, Request $request, PortalService $portal, ReleaseNoteService $notes): Response
    {
        $note = $portal->releaseNote($this->customerId($request), $id);
        $name = preg_replace('/[^A-Za-z0-9._-]+/', '-', $note->product_name.'-'.$note->version) ?: 'release-note';

        return response($notes->markdown($note), 200, [
            'Content-Type' => 'text/markdown; charset=UTF-8',
            'Content-Disposition' => 'attachment; filename="'.$name.'.md"',
        ]);
    }

    #[OA\Post(path: '/api/v1/portal/msp/tickets', operationId: 'mspPortalTicketStore', summary: 'Open a support request linked to my assets', security: self::SECURITY, tags: ['Customer Portal'], responses: [new OA\Response(response: 201, description: 'Ticket')])]
    public function openTicket(PortalTicketRequest $request, PortalService $portal): JsonResponse
    {
        $session = $this->session($request);
        $contact = Contact::query()->findOrFail($session->contact_id);
        $ticket = $portal->openTicket($contact, (string) $session->tenant_id, $request->validated());

        return $this->createdResponse(['id' => (string) $ticket->id, 'ticket_number' => (string) $ticket->ticket_number], $this->message('portal_ticket_created'));
    }

    private function session(Request $request): PortalAccessToken
    {
        /** @var PortalAccessToken */
        return $request->attributes->get('portal_token');
    }

    private function customerId(Request $request): string
    {
        return (string) $this->session($request)->contact_id;
    }
}
