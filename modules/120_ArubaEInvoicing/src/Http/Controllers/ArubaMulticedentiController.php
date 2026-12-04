<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Services\ArubaMulticedentiService;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Resources\ArubaMulticedenteResource;
use Modules\ArubaEInvoicing\Jobs\SyncArubaMulticedentiJob;
use Modules\ArubaEInvoicing\Models\ArubaMulticedente;

/**
 * Companies linked to the Aruba account (multicedenti): list, detail, synchronisation and usage report.
 */
final class ArubaMulticedentiController extends Controller
{
    use InteractsWithAruba;

    public function __construct(private readonly ArubaMulticedentiService $multicedenti, private readonly TenantContext $tenantContext) {}

    public function index(): JsonResponse
    {
        return $this->paged(ArubaMulticedente::query()->orderBy('description')->paginate($this->perPage()), ArubaMulticedenteResource::class);
    }

    public function show(string $id): JsonResponse|Response
    {
        return $this->guard(fn (): JsonResponse => $this->successResponse(
            new ArubaMulticedenteResource($this->multicedenti->refresh($this->configuration(), ArubaMulticedente::query()->findOrFail($id))),
            $this->message('shown'),
        ));
    }

    /**
     * Read the list from Aruba now and ask for the report in the background.
     */
    public function sync(): JsonResponse|Response
    {
        return $this->guard(function (): JsonResponse {
            $configuration = $this->configuration();
            $count = $this->multicedenti->sync($configuration);
            SyncArubaMulticedentiJob::dispatch((string) $this->tenantContext->getTenantId())->delay(now()->addSeconds(5));

            return $this->successResponse(['synced' => $count], $this->message('multicedenti_synced'));
        });
    }

    /**
     * Report of the usage of the companies. Aruba answers "not ready" at first: the client asks again after retry_after seconds.
     */
    public function report(): JsonResponse|Response
    {
        return $this->guard(function (): JsonResponse {
            $result = $this->multicedenti->report($this->configuration());

            return $this->successResponse($result, $this->message($result['ready'] ? 'report_ready' : 'report_pending'), $result['ready'] ? Response::HTTP_OK : Response::HTTP_ACCEPTED);
        });
    }
}
