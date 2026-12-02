<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PagoPaEbillHub\Application\Commands\DispatchEbillWithQrFallbackCommand;
use Modules\PagoPaEbillHub\Application\Commands\DispatchEbillWithQrFallbackHandler;
use Modules\PagoPaEbillHub\Application\Queries\EbillTransmissionQueries;
use Modules\PagoPaEbillHub\Application\Services\EbillHubSyncService;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Http\Controllers\Concerns\InteractsWithHub;
use Modules\PagoPaEbillHub\Http\Requests\DispatchEbillRequest;
use Modules\PagoPaEbillHub\Http\Resources\EbillTransmissionResource;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Models\EbillTransmission;
use OpenApi\Attributes as OA;

/**
 * The eBill transmission monitor: dispatch with QR-bill fallback, manual re-dispatch and fallback, status synchronisation.
 */
final class EbillTransmissionController extends Controller
{
    use ApiResponse;
    use InteractsWithHub;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    /**
     * A transmission of the hub is authorised through its biller profile (the Mod 283 policy of the transmission knows no hub abilities).
     *
     * @throws HubException transmission_not_found (404)
     */
    private function authorizeTransmission(string $ability, EbillTransmission $transmission): void
    {
        $profile = $transmission->billerProfile ?? throw HubException::because('transmission_not_found', [], 404);
        Gate::authorize($ability, $profile);
    }

    #[OA\Get(path: '/api/v1/fiscal/ebill/transmissions', operationId: 'ebillHubTransmissionsIndex', summary: 'Transmissions of the biller profiles (filter by biller_profile_id, status, invoice_id, customer_id)', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Transmissions')])]
    public function index(EbillTransmissionQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', EbillBillerProfile::class);

        return $this->paged($queries->paginate($this->filters(), $this->perPage()), EbillTransmissionResource::class);
    }

    #[OA\Post(path: '/api/v1/fiscal/ebill/transmissions/dispatch', operationId: 'ebillHubTransmissionsDispatch', summary: 'Send an invoice as eBill (with the QR-bill fallback when the recipient does not take eBills)', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 201, description: 'Transmission')])]
    public function dispatch(DispatchEbillRequest $request, DispatchEbillWithQrFallbackHandler $handler, EbillTransmissionQueries $queries): JsonResponse
    {
        Gate::authorize('create', EbillBillerProfile::class);
        $data = $request->validated();

        $result = $handler->handle(new DispatchEbillWithQrFallbackCommand((string) $data['invoice_id'], $data['biller_profile_id'] ?? null, (bool) ($data['force_fallback'] ?? false), $this->userId()));

        return $this->createdResponse([
            'channel' => $result['channel'],
            'fallback' => $result['fallback'],
            'transmission' => new EbillTransmissionResource($queries->find($result['transmission']->id)),
        ], $this->message($result['channel'] === 'ebill' ? 'ebill_dispatched' : 'fallback_executed'));
    }

    #[OA\Post(path: '/api/v1/fiscal/ebill/transmissions/sync', operationId: 'ebillHubTransmissionsSync', summary: 'Poll the status of the in-flight transmissions and run the stalled fallbacks', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Counters')])]
    public function sync(EbillHubSyncService $sync): JsonResponse
    {
        Gate::authorize('create', EbillBillerProfile::class);

        return $this->successResponse($sync->syncCurrentTenant(), $this->message('synced'));
    }

    #[OA\Get(path: '/api/v1/fiscal/ebill/transmissions/by-invoice/{invoiceId}', operationId: 'ebillHubTransmissionsByInvoice', summary: 'The latest hub transmission of an invoice (404 when none)', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Transmission'), new OA\Response(response: 404, description: 'None')])]
    public function byInvoice(string $invoiceId, EbillTransmissionQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', EbillBillerProfile::class);
        $transmission = $queries->latestForInvoice($invoiceId) ?? throw HubException::because('transmission_not_found', [], 404);

        return $this->successResponse(new EbillTransmissionResource($transmission), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/fiscal/ebill/transmissions/{id}', operationId: 'ebillHubTransmissionsShow', summary: 'A transmission with its timeline', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Transmission')])]
    public function show(string $id, EbillTransmissionQueries $queries): JsonResponse
    {
        $transmission = $queries->find($id);
        $this->authorizeTransmission('view', $transmission);

        return $this->successResponse(new EbillTransmissionResource($transmission), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/fiscal/ebill/transmissions/{id}/fallback', operationId: 'ebillHubTransmissionsFallback', summary: 'Run the QR-bill fallback of a transmission now', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Transmission')])]
    public function fallback(string $id, EbillTransmissionQueries $queries, EbillHubSyncService $sync): JsonResponse
    {
        $transmission = $queries->find($id);
        $this->authorizeTransmission('update', $transmission);
        $sync->triggerFallback($transmission);

        return $this->successResponse(new EbillTransmissionResource($queries->find($id)), $this->message('fallback_executed'));
    }

    #[OA\Post(path: '/api/v1/fiscal/ebill/transmissions/{id}/redispatch', operationId: 'ebillHubTransmissionsRedispatch', summary: 'Send the invoice of a rejected, failed or cancelled transmission again', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Transmission')])]
    public function redispatch(string $id, EbillTransmissionQueries $queries, DispatchEbillWithQrFallbackHandler $handler): JsonResponse
    {
        $transmission = $queries->find($id);
        $this->authorizeTransmission('update', $transmission);

        if (! in_array($transmission->status, [EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::FailedTechnical, EbillTransmissionStatus::Cancelled], true)) {
            throw HubException::because('redispatch_not_allowed', [], 409);
        }

        $result = $handler->handle(new DispatchEbillWithQrFallbackCommand((string) $transmission->invoice_id, $transmission->biller_profile_id, false, $this->userId()));

        return $this->successResponse(new EbillTransmissionResource($queries->find($result['transmission']->id)), $this->message('ebill_dispatched'));
    }
}
