<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Services\ArubaSimulatorService;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaNotificationType;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\SimulateNotificationRequest;
use Modules\ArubaEInvoicing\Http\Requests\SimulateReceivedInvoiceRequest;
use Modules\ArubaEInvoicing\Jobs\SyncArubaJob;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * SDI simulator of the Aruba demo environment: a received invoice and a notification for a transmitted one. Refused in production.
 */
final class ArubaSimulatorController extends Controller
{
    use InteractsWithAruba;

    public function __construct(private readonly ArubaSimulatorService $simulator) {}

    public function types(): JsonResponse
    {
        return $this->successResponse(['notification_types' => ArubaNotificationType::simulable()], $this->message('listed'));
    }

    public function receivedInvoice(SimulateReceivedInvoiceRequest $request): JsonResponse|Response
    {
        return $this->guard(function () use ($request): JsonResponse {
            $configuration = $this->configuration();
            $answer = $this->simulator->simulateReceivedInvoice(
                $configuration,
                $request->validated('country_receiver'),
                $request->validated('vatcode_receiver'),
                $request->validated('fiscalcode_receiver'),
            );

            // The invoice reaches the account like a real one: the reconciliation reads it (Aruba also sends the callback).
            SyncArubaJob::dispatch((string) $configuration->tenant_id, 'in')->delay(now()->addSeconds(15));

            return $this->successResponse($answer, $this->message('simulated_invoice'), Response::HTTP_CREATED);
        });
    }

    public function notification(SimulateNotificationRequest $request): JsonResponse|Response
    {
        return $this->guard(function () use ($request): JsonResponse {
            $transmission = ArubaTransmission::query()->where('direction', ArubaTransmission::Out)->findOrFail((string) $request->validated('transmission_id'));
            $result = $this->simulator->simulateNotification($this->configuration(), $transmission, (string) $request->validated('notification_type'));

            return $this->successResponse($result, $this->message('simulated_notification'), Response::HTTP_CREATED);
        });
    }
}
