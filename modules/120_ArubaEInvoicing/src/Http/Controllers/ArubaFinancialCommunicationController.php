<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Services\ArubaFinancialCommunicationService;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\SubmitFinancialCommunicationRequest;
use Modules\ArubaEInvoicing\Http\Resources\ArubaFinancialCommunicationResource;
use Modules\ArubaEInvoicing\Jobs\PollArubaComfinJob;
use Modules\ArubaEInvoicing\Models\ArubaFinancialCommunication;

/**
 * Financial communications through Aruba: LI (periodic VAT settlements) and DF (invoice data), their outcome and the PDD receipt.
 */
final class ArubaFinancialCommunicationController extends Controller
{
    use InteractsWithAruba;

    public function __construct(private readonly ArubaFinancialCommunicationService $communications) {}

    public function index(): JsonResponse
    {
        return $this->paged(ArubaFinancialCommunication::query()->orderByDesc('submitted_at')->paginate($this->perPage()), ArubaFinancialCommunicationResource::class);
    }

    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new ArubaFinancialCommunicationResource(ArubaFinancialCommunication::query()->findOrFail($id)), $this->message('shown'));
    }

    public function store(SubmitFinancialCommunicationRequest $request): JsonResponse|Response
    {
        return $this->guard(function () use ($request): JsonResponse {
            $configuration = $this->configuration();
            $communication = $this->communications->submit(
                $configuration,
                (string) $request->validated('comunication_type'),
                $request->fileName(),
                $request->content(),
                $request->validated('aruba_user_id'),
                $this->userId(),
            );
            PollArubaComfinJob::dispatch((string) $configuration->tenant_id, $communication->id)->delay(now()->addMinutes(1));

            return $this->successResponse(new ArubaFinancialCommunicationResource($communication), $this->message('comfin_submitted'), Response::HTTP_CREATED);
        });
    }

    public function refresh(string $id): JsonResponse|Response
    {
        return $this->guard(fn (): JsonResponse => $this->successResponse(
            new ArubaFinancialCommunicationResource($this->communications->refresh($this->configuration(), ArubaFinancialCommunication::query()->findOrFail($id))),
            $this->message('refreshed'),
        ));
    }

    public function pdd(string $id): JsonResponse|Response
    {
        return $this->guard(fn (): Response => $this->download(
            $this->communications->pdd($this->configuration(), ArubaFinancialCommunication::query()->findOrFail($id)),
            'application/zip',
        ));
    }
}
