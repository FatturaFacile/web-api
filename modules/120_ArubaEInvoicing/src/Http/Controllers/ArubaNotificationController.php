<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Queries\ArubaTransmissionQueries;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\ListNotificationsRequest;
use Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Models\ArubaNotification;

/**
 * SDI notifications (NS, RC, MC, NE, DT, AT, MT) of the sent and received invoices stored in the ledger, and the detail read from Aruba.
 */
final class ArubaNotificationController extends Controller
{
    use InteractsWithAruba;

    public function __construct(private readonly ArubaTransmissionQueries $queries, private readonly ArubaClient $client) {}

    public function index(ListNotificationsRequest $request): JsonResponse
    {
        return $this->paged($this->queries->notifications($request->validated(), $this->perPage()), ArubaNotificationResource::class);
    }

    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new ArubaNotificationResource(ArubaNotification::query()->findOrFail($id)), $this->message('shown'));
    }

    /**
     * Read the notification from Aruba (getNotificationDetail), with the XML of the SDI.
     */
    public function remote(string $id): JsonResponse|Response
    {
        return $this->guard(function () use ($id): JsonResponse {
            $notification = ArubaNotification::query()->findOrFail($id);
            $detail = $this->client->notificationDetail($this->configuration(), $notification->direction === 'in' ? 'in' : 'out', $notification->filename);

            if (! empty($detail['file']) && $notification->xml_content === null) {
                $xml = base64_decode((string) $detail['file'], true);
                $notification->forceFill(['xml_content' => $xml === false ? null : $xml])->save();
            }

            return $this->successResponse(array_diff_key($detail, ['file' => true]) + ['xml' => $notification->xml_content], $this->message('shown'));
        });
    }
}
