<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\ServiceManagement\Models\Ticket;
use Modules\SoftwareMspOperations\Application\Services\AssetService;
use Modules\SoftwareMspOperations\Application\Services\ContractResolver;
use Modules\SoftwareMspOperations\Application\Services\HourLedgerService;
use Modules\SoftwareMspOperations\Application\Services\SlaService;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\SyncTicketAssetsRequest;
use Modules\SoftwareMspOperations\Http\Resources\AssetResource;
use Modules\SoftwareMspOperations\Http\Resources\ContractResource;
use Modules\SoftwareMspOperations\Http\Resources\TicketSlaResource;
use Modules\SoftwareMspOperations\Models\CustomerItAsset;
use OpenApi\Attributes as OA;

/**
 * The MSP view of a helpdesk ticket: the covering prepaid-hours contract, the SLA timers with the paused indicator, the linked configuration items and the
 * preview of the deduction a time entry would cause.
 */
final class TicketIntegrationController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/tickets/{ticketId}', operationId: 'mspTicketShow', summary: 'MSP contract, SLA and assets of a ticket', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Ticket MSP view')])]
    public function show(string $ticketId, ContractResolver $contracts, SlaService $sla, AssetService $assets): JsonResponse
    {
        Gate::authorize('viewAny', CustomerItAsset::class);
        $ticket = $this->ticket($ticketId);
        $contract = $contracts->forTicket($ticket, false);
        $timer = $sla->forTicketOrNull($ticketId);

        if ($timer !== null) {
            $sla->refresh($timer);
        }

        return $this->successResponse([
            'ticket_id' => (string) $ticket->id,
            'contract' => $contract !== null ? (new ContractResource($contract->loadMissing(['customer', 'slaMatrix'])))->resolve() : null,
            'sla' => $timer !== null ? (new TicketSlaResource($timer))->resolve() : null,
            'assets' => AssetResource::collection($assets->forTicket($ticketId))->resolve(),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/msp/tickets/{ticketId}/deduction-preview', operationId: 'mspTicketDeductionPreview', summary: 'Hours a time entry on the ticket would deduct', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Deduction preview')])]
    public function preview(string $ticketId, Request $request, ContractResolver $contracts, HourLedgerService $ledger): JsonResponse
    {
        Gate::authorize('viewAny', CustomerItAsset::class);
        $ticket = $this->ticket($ticketId);
        $contract = $contracts->forTicket($ticket);

        if ($contract === null) {
            return $this->successResponse(['covered' => false, 'contract_id' => null], $this->message('loaded'));
        }

        $priority = TicketPriority::tryFrom((string) $request->query('priority', '')) ?? TicketPriority::fromTicket($ticket->priority);
        $minutes = max(0, min(100000, (int) $request->query('minutes', 0)));

        return $this->successResponse($ledger->preview($contract, $minutes, CarbonImmutable::now(), $priority), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/msp/tickets/{ticketId}/assets', operationId: 'mspTicketAssetsSync', summary: 'Replace the IT assets linked to a ticket', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Assets')])]
    public function syncAssets(string $ticketId, SyncTicketAssetsRequest $request, AssetService $assets): JsonResponse
    {
        Gate::authorize('create', CustomerItAsset::class);
        $this->ticket($ticketId);

        return $this->successResponse(AssetResource::collection($assets->syncTicketAssets($ticketId, array_values($request->validated('asset_ids')), $this->userId()))->resolve(), $this->message('asset_linked'));
    }

    private function ticket(string $ticketId): Ticket
    {
        return Ticket::query()->find($ticketId) ?? throw MspException::because('ticket_not_found', [], 404);
    }
}
