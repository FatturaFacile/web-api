<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Services\ArubaEsitoCommittenteService;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\SendEsitoCommittenteRequest;
use Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource;
use Modules\ArubaEInvoicing\Jobs\PollArubaEsitoJob;
use Modules\ArubaEInvoicing\Models\ArubaEsitoCommittente;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * Buyer outcome of the received invoices: EC01 accepts, EC02 refuses (with the reason); the status is followed until the SDI is done.
 */
final class ArubaEsitoCommittenteController extends Controller
{
    use InteractsWithAruba;

    public function __construct(private readonly ArubaEsitoCommittenteService $esiti) {}

    public function index(): JsonResponse
    {
        return $this->paged(ArubaEsitoCommittente::query()->orderByDesc('created_at')->paginate($this->perPage()), ArubaEsitoResource::class);
    }

    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new ArubaEsitoResource(ArubaEsitoCommittente::query()->findOrFail($id)), $this->message('shown'));
    }

    public function store(SendEsitoCommittenteRequest $request, string $id): JsonResponse|Response
    {
        return $this->guard(function () use ($request, $id): JsonResponse {
            $configuration = $this->configuration();
            $transmission = ArubaTransmission::query()->where('direction', ArubaTransmission::In)->findOrFail($id);

            $esito = $this->esiti->send($configuration, $transmission, (string) $request->validated('esito'), $request->validated('description'), $this->userId());
            PollArubaEsitoJob::dispatch((string) $configuration->tenant_id, $esito->id)->delay(now()->addSeconds(30));

            return $this->successResponse(new ArubaEsitoResource($esito), $this->message('esito_sent'), Response::HTTP_CREATED);
        });
    }

    public function refresh(string $id): JsonResponse|Response
    {
        return $this->guard(fn (): JsonResponse => $this->successResponse(
            new ArubaEsitoResource($this->esiti->refresh($this->configuration(), ArubaEsitoCommittente::query()->findOrFail($id))),
            $this->message('refreshed'),
        ));
    }
}
