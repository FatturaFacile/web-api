<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ElectronicsRepair\Application\Commands\CompletePostRepairDiagnosticsNotifyCustomerAndWipePasscodeCommand;
use Modules\ElectronicsRepair\Application\Commands\CreateExpressRepairIntakeAndEncryptPasscodeCommand;
use Modules\ElectronicsRepair\Application\Commands\DeliverDeviceAndZeroWipeCredentialsCommand;
use Modules\ElectronicsRepair\Application\Commands\SendMicroscopeQuoteApprovalCommand;
use Modules\ElectronicsRepair\Application\Handlers\DeliveryHandler;
use Modules\ElectronicsRepair\Application\Handlers\IntakeHandler;
use Modules\ElectronicsRepair\Application\Handlers\PostRepairHandler;
use Modules\ElectronicsRepair\Application\Handlers\QuoteHandler;
use Modules\ElectronicsRepair\Application\Handlers\TicketHandler;
use Modules\ElectronicsRepair\Application\Queries\RepairQueries;
use Modules\ElectronicsRepair\Application\Services\LabelBuilder;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Http\Controllers\Concerns\InteractsWithRepair;
use Modules\ElectronicsRepair\Http\Requests\AssignLoanerRequest;
use Modules\ElectronicsRepair\Http\Requests\AttachInvoiceRequest;
use Modules\ElectronicsRepair\Http\Requests\CompleteRepairRequest;
use Modules\ElectronicsRepair\Http\Requests\DeliverRequest;
use Modules\ElectronicsRepair\Http\Requests\EmptyActionRequest;
use Modules\ElectronicsRepair\Http\Requests\IntakeRequest;
use Modules\ElectronicsRepair\Http\Requests\MoveTicketRequest;
use Modules\ElectronicsRepair\Http\Requests\SendQuoteRequest;
use Modules\ElectronicsRepair\Http\Requests\UpdateTicketRequest;
use Modules\ElectronicsRepair\Http\Resources\QuoteUpdateResource;
use Modules\ElectronicsRepair\Http\Resources\TicketResource;
use Modules\ElectronicsRepair\Http\Resources\WipeLogResource;
use Modules\ElectronicsRepair\Models\RepairTicket;
use OpenApi\Attributes as OA;

/**
 * Repair tickets: the express intake, the technician board, the quote update, the post repair completion, the delivery with the credential
 * wipe and the technician-only reveal of the unlock credentials.
 */
final class TicketController extends Controller
{
    use ApiResponse;
    use InteractsWithRepair;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/erepair/tickets', operationId: 'erepairTicketsIndex', summary: 'Tickets (filter by status, dealer, express, search)', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Tickets')])]
    public function index(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', RepairTicket::class);

        return $this->paged($queries->tickets($this->filters(), $this->perPage()), TicketResource::class);
    }

    #[OA\Get(path: '/api/v1/erepair/board', operationId: 'erepairBoard', summary: 'Open tickets grouped by status for the technician kanban', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Board columns')])]
    public function board(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', RepairTicket::class);
        $columns = array_map(static fn ($tickets) => TicketResource::collection($tickets), $queries->board());

        return $this->successResponse(['columns' => $columns], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets', operationId: 'erepairTicketsStore', summary: 'Express intake: validates the IMEI, stores the encrypted PIN / pattern, the checklist and the signature, returns the thermal labels', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'Ticket and labels'), new OA\Response(response: 422, description: 'Invalid IMEI, missing waiver or checklist')])]
    public function store(IntakeRequest $request, IntakeHandler $handler, LabelBuilder $labels): JsonResponse
    {
        Gate::authorize('create', RepairTicket::class);
        $ticket = $handler->handle(CreateExpressRepairIntakeAndEncryptPasscodeCommand::fromValidated($request->validated(), $this->userId(), $request->ip()));
        $ticket->load(['checklists', 'loaner']);

        return $this->createdResponse(['ticket' => new TicketResource($ticket), 'labels' => $labels->build($ticket)], $this->message('ticket_created'));
    }

    #[OA\Get(path: '/api/v1/erepair/tickets/{id}', operationId: 'erepairTicketsShow', summary: 'One ticket with checklists, parts and quote updates (never the credentials)', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Ticket')])]
    public function show(string $id, RepairQueries $queries): JsonResponse
    {
        $ticket = $queries->ticket($id);
        Gate::authorize('view', $ticket);

        return $this->successResponse(new TicketResource($ticket), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/erepair/tickets/{id}', operationId: 'erepairTicketsUpdate', summary: 'Change the quote, promised time, tray or dealer of an open ticket', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Ticket')])]
    public function update(UpdateTicketRequest $request, string $id, TicketHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));

        return $this->successResponse(new TicketResource($handler->update($id, $request->validated())), $this->message('ticket_saved'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets/{id}/move', operationId: 'erepairTicketsMove', summary: 'Move a ticket to another kanban column', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Ticket'), new OA\Response(response: 422, description: 'Move refused')])]
    public function move(MoveTicketRequest $request, string $id, TicketHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));

        return $this->successResponse(new TicketResource($handler->move($id, TicketStatus::from((string) $request->validated('status')))), $this->message('ticket_moved'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets/{id}/quote-updates', operationId: 'erepairQuoteUpdatesStore', summary: 'Attach a microscope photo and the extra cost and send the 1-click approval link to the customer', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'Quote update')])]
    public function sendQuote(SendQuoteRequest $request, string $id, QuoteHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));
        $quote = $handler->send(new SendMicroscopeQuoteApprovalCommand(
            $id,
            $request->file('photo'),
            $request->validated('finding'),
            (float) $request->validated('quote_delta'),
            $request->validated('channel'),
            $this->userId(),
        ));

        return $this->createdResponse(new QuoteUpdateResource($quote), $this->message('quote_sent'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets/{id}/complete', operationId: 'erepairTicketsComplete', summary: 'Post repair checklist, stock deduction and the ready for pickup message', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Ticket ready for pickup'), new OA\Response(response: 422, description: 'Checklist incomplete or stock missing')])]
    public function complete(CompleteRepairRequest $request, string $id, PostRepairHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));
        $override = $request->validated('override_reason');

        if ($override !== null && trim((string) $override) !== '') {
            Gate::authorize('overrideChecklist', RepairTicket::class);
        }

        $result = $handler->handle(new CompletePostRepairDiagnosticsNotifyCustomerAndWipePasscodeCommand(
            $id,
            (array) $request->validated('results'),
            $request->validated('battery_health_percent'),
            $request->validated('cosmetic_notes'),
            $override,
            $this->userId(),
        ));

        return $this->successResponse([
            'ticket' => new TicketResource($result['ticket']),
            'notified' => $result['notified'],
            'failed_points' => $result['failed_points'],
        ], $this->message('ticket_ready'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets/{id}/deliver', operationId: 'erepairTicketsDeliver', summary: 'Hand the device back: wipes the PIN and pattern for good, returns the loaner, closes the ticket', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Ticket delivered and wipe proof')])]
    public function deliver(DeliverRequest $request, string $id, DeliveryHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));
        $result = $handler->handle(new DeliverDeviceAndZeroWipeCredentialsCommand($id, $request->validated('invoice_id'), $this->userId()));

        return $this->successResponse([
            'ticket' => new TicketResource($result['ticket']),
            'wipe' => $result['wipe'] === null ? null : new WipeLogResource($result['wipe']),
        ], $this->message('ticket_delivered'));
    }

    #[OA\Put(path: '/api/v1/erepair/tickets/{id}/invoice', operationId: 'erepairTicketsInvoice', summary: 'Link the invoice of the repair; posting it wipes the credentials', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Ticket')])]
    public function attachInvoice(AttachInvoiceRequest $request, string $id, TicketHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));

        return $this->successResponse(new TicketResource($handler->attachInvoice($id, (string) $request->validated('invoice_id'))), $this->message('ticket_saved'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets/{id}/credentials/reveal', operationId: 'erepairTicketsCredentialsReveal', summary: 'Technician-only reveal of the PIN and pattern; every reveal is logged', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Credentials'), new OA\Response(response: 403, description: 'Not a technician')])]
    public function revealCredentials(EmptyActionRequest $request, string $id, TicketHandler $handler): JsonResponse
    {
        Gate::authorize('revealCredentials', RepairTicket::query()->findOrFail($id));

        return $this->successResponse($handler->revealCredentials($id, $this->userId()), $this->message('credentials_revealed'));
    }

    #[OA\Get(path: '/api/v1/erepair/tickets/{id}/wipe-logs', operationId: 'erepairTicketsWipeLogs', summary: 'Immutable audit trail of the wipes and reveals of the credentials of a ticket', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Audit trail')])]
    public function wipeLogs(string $id, RepairQueries $queries): JsonResponse
    {
        Gate::authorize('view', RepairTicket::query()->findOrFail($id));

        return $this->successResponse(WipeLogResource::collection($queries->wipeLogs($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets/{id}/loaner', operationId: 'erepairTicketsLoanerAssign', summary: 'Lend a courtesy device to the ticket', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Ticket')])]
    public function assignLoaner(AssignLoanerRequest $request, string $id, TicketHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));

        return $this->successResponse(new TicketResource($handler->assignLoaner($id, (string) $request->validated('loaner_device_id'))), $this->message('loaner_assigned'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets/{id}/loaner/return', operationId: 'erepairTicketsLoanerReturn', summary: 'The courtesy device came back', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Ticket')])]
    public function returnLoaner(EmptyActionRequest $request, string $id, TicketHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));

        return $this->successResponse(new TicketResource($handler->returnLoaner($id)), $this->message('loaner_returned'));
    }

    #[OA\Get(path: '/api/v1/erepair/tickets/{id}/labels', operationId: 'erepairTicketsLabels', summary: 'Thermal label payloads: the ESD tray label and the customer receipt with the tracking QR', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Labels')])]
    public function labels(string $id, LabelBuilder $labels): JsonResponse
    {
        $ticket = RepairTicket::query()->findOrFail($id);
        Gate::authorize('view', $ticket);

        return $this->successResponse($labels->build($ticket), $this->message('loaded'));
    }
}
