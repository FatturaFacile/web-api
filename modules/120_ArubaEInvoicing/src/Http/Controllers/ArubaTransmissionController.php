<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Queries\ArubaTransmissionQueries;
use Modules\ArubaEInvoicing\Application\Services\ArubaDocumentService;
use Modules\ArubaEInvoicing\Application\Services\ArubaPassiveImporter;
use Modules\ArubaEInvoicing\Application\Services\ArubaSyncService;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\ListTransmissionsRequest;
use Modules\ArubaEInvoicing\Http\Requests\RemoteInvoiceSearchRequest;
use Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource;
use Modules\ArubaEInvoicing\Http\Resources\ArubaTransmissionResource;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Jobs\SyncArubaJob;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * Ledger of the invoices exchanged through Aruba: sent (out) and received (in), with search, SDI timeline, refresh and remote search.
 */
final class ArubaTransmissionController extends Controller
{
    use InteractsWithAruba;

    public function __construct(
        private readonly ArubaTransmissionQueries $queries,
        private readonly ArubaDocumentService $documents,
        private readonly ArubaSyncService $sync,
        private readonly ArubaPassiveImporter $importer,
        private readonly ArubaClient $client,
        private readonly TenantContext $tenantContext,
    ) {}

    public function index(ListTransmissionsRequest $request, string $direction): JsonResponse
    {
        return $this->paged($this->queries->list($direction, $request->validated(), $this->perPage()), ArubaTransmissionResource::class);
    }

    public function show(string $direction, string $id): JsonResponse
    {
        $transmission = ArubaTransmission::query()->where('direction', $direction)->with(['notifications' => fn ($q) => $q->orderBy('notified_at'), 'esiti'])->findOrFail($id);

        return $this->successResponse(new ArubaTransmissionResource($transmission), $this->message('shown'));
    }

    /**
     * Counters of the ledger for the dashboard badges.
     */
    public function summary(): JsonResponse
    {
        return $this->successResponse($this->queries->summary(), $this->message('summary'));
    }

    public function refresh(string $direction, string $id): JsonResponse|Response
    {
        return $this->guard(function () use ($direction, $id): JsonResponse {
            $transmission = ArubaTransmission::query()->where('direction', $direction)->findOrFail($id);
            $transmission = $this->documents->refresh($this->configuration(), $transmission);

            return $this->successResponse(new ArubaTransmissionResource($transmission), $this->message('refreshed'));
        });
    }

    public function notifications(string $direction, string $id): JsonResponse
    {
        $transmission = ArubaTransmission::query()->where('direction', $direction)->findOrFail($id);

        return $this->successResponse(
            ArubaNotificationResource::collection($transmission->notifications()->orderBy('notified_at')->get()),
            $this->message('listed'),
        );
    }

    public function syncNotifications(string $direction, string $id): JsonResponse|Response
    {
        return $this->guard(function () use ($direction, $id): JsonResponse {
            $transmission = ArubaTransmission::query()->where('direction', $direction)->findOrFail($id);
            $stored = $this->sync->syncNotifications($this->configuration(), $transmission);

            return $this->successResponse(['stored' => $stored, 'transmission' => new ArubaTransmissionResource($transmission->refresh()->load('notifications'))], $this->message('notifications_synced'));
        });
    }

    /**
     * Read again the XML of a received invoice and import it into the supplier invoices (after a failed import or a fixed configuration).
     */
    public function import(string $id): JsonResponse|Response
    {
        return $this->guard(function () use ($id): JsonResponse {
            $transmission = ArubaTransmission::query()->where('direction', ArubaTransmission::In)->findOrFail($id);
            $file = $this->documents->xml($this->configuration(), $transmission);
            $outcome = $this->importer->import($this->tenantContext->getTenant() ?? abort(403), $transmission, $file['content']);

            return $this->successResponse(['outcome' => $outcome, 'transmission' => new ArubaTransmissionResource($transmission->refresh())], $this->message('imported_'.$outcome));
        });
    }

    /**
     * Queue the reconciliation with Aruba (sent and received invoices).
     */
    public function sync(): JsonResponse|Response
    {
        return $this->guard(function (): JsonResponse {
            $this->configuration();
            SyncArubaJob::dispatch((string) $this->tenantContext->getTenantId());

            return $this->successResponse(null, $this->message('sync_queued'), Response::HTTP_ACCEPTED);
        });
    }

    /**
     * Search on Aruba itself (findInvoices): date range of at most two days, sender / receiver, status, document type, paging.
     */
    public function remote(RemoteInvoiceSearchRequest $request, string $direction): JsonResponse|Response
    {
        return $this->guard(function () use ($request, $direction): JsonResponse {
            $answer = $this->client->findInvoices($this->configuration(), $direction, $request->arubaFilters());

            return $this->successResponse($answer, $this->message('listed'));
        });
    }
}
