<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Enums\VlmDeviceStatus;
use Modules\Wms\Vlm\Enums\VlmRequestStatus;
use Modules\Wms\Vlm\Exceptions\VlmGatewayException;

/**
 * Requests to a lift: a pick, put-away or inventory request is stored, sent to the gateway of the device and then followed to its
 * end by polling or by the callback of the gateway. The HTTP call to the gateway never runs inside a database transaction, and a
 * request that reached an end state (completed, failed, cancelled) never changes again, so a repeated callback is harmless.
 */
final class VlmRequestService
{
    public function __construct(private readonly VlmDriverManager $drivers) {}

    /**
     * Stores a request for the lift and sends it.
     *
     * @param  array<string, mixed>  $data  request_type, tray_code and, optionally, bay, position_code, stock_item_id, lot_id,
     *                                      quantity, picking_task_id, picking_task_line_id
     */
    public function submit(WmsVlmDevice $device, array $data, ?string $userId = null): WmsVlmRequest
    {
        if (! $device->is_active) {
            throw new BusinessRuleException(__('wms_vlm.errors.device_inactive'));
        }

        $request = WmsVlmRequest::create([
            'tenant_id' => $device->tenant_id,
            'vlm_device_id' => $device->id,
            'correlation_id' => (string) Str::uuid(),
            'request_type' => $data['request_type'],
            'status' => VlmRequestStatus::Queued->value,
            'tray_code' => $data['tray_code'],
            'bay' => $data['bay'] ?? 1,
            'position_code' => $data['position_code'] ?? null,
            'stock_item_id' => $data['stock_item_id'] ?? null,
            'lot_id' => $data['lot_id'] ?? null,
            'quantity' => $data['quantity'] ?? null,
            'picking_task_id' => $data['picking_task_id'] ?? null,
            'picking_task_line_id' => $data['picking_task_line_id'] ?? null,
            'payload' => $this->payloadOf($data),
            'attempts' => 0,
            'requested_by' => $userId,
        ]);

        return $this->send($request->setRelation('device', $device));
    }

    /**
     * Sends a queued request to the gateway; a failure is kept on the request, not thrown.
     */
    public function send(WmsVlmRequest $request): WmsVlmRequest
    {
        $device = $this->deviceOf($request);
        $attempts = $request->attempts + 1;

        try {
            $result = $this->drivers->for($device)->dispatch($device, $request, $this->callbackUrl($device));
        } catch (VlmGatewayException $exception) {
            $request->update(['attempts' => $attempts]);

            return $this->apply($request, VlmRequestStatus::Failed, null, $exception->getMessage(), [], VlmDeviceStatus::Error);
        }

        if (! $result->accepted) {
            $request->update(['attempts' => $attempts, 'response' => $result->response]);

            return $this->apply($request, VlmRequestStatus::Failed, null, $result->error, $result->response, VlmDeviceStatus::Error);
        }

        $request->update([
            'status' => VlmRequestStatus::Dispatched->value,
            'external_reference' => $result->externalReference,
            'response' => $result->response,
            'attempts' => $attempts,
            'error_message' => null,
            'dispatched_at' => Carbon::now(),
        ]);
        $device->update(['status' => VlmDeviceStatus::Busy->value, 'last_seen_at' => Carbon::now(), 'last_error' => null]);

        return $request->refresh();
    }

    /**
     * Sends a failed request again.
     */
    public function retry(WmsVlmRequest $request): WmsVlmRequest
    {
        if ($request->status !== VlmRequestStatus::Failed->value) {
            throw new BusinessRuleException(__('wms_vlm.errors.not_retryable', ['status' => $request->status]));
        }

        $request->update(['status' => VlmRequestStatus::Queued->value, 'error_message' => null, 'completed_at' => null]);

        return $this->send($request);
    }

    /**
     * Reads the state of the request from the gateway and applies it.
     */
    public function poll(WmsVlmRequest $request): WmsVlmRequest
    {
        if (VlmRequestStatus::from($request->status)->isTerminal() || $request->external_reference === null) {
            return $request;
        }

        $device = $this->deviceOf($request);

        try {
            $state = $this->drivers->for($device)->status($device, $request);
        } catch (VlmGatewayException $exception) {
            $device->update(['status' => VlmDeviceStatus::Error->value, 'last_error' => $exception->getMessage()]);

            throw new BusinessRuleException($exception->getMessage(), 0, $exception);
        }

        return $this->apply($request, $state->status, $state->quantity, $state->error, $state->raw);
    }

    /**
     * Withdraws an open request at the gateway and closes it here.
     */
    public function cancel(WmsVlmRequest $request): WmsVlmRequest
    {
        if (VlmRequestStatus::from($request->status)->isTerminal()) {
            throw new BusinessRuleException(__('wms_vlm.errors.already_closed', ['status' => $request->status]));
        }

        if ($request->external_reference !== null) {
            $device = $this->deviceOf($request);

            try {
                $withdrawn = $this->drivers->for($device)->cancel($device, $request);
            } catch (VlmGatewayException $exception) {
                throw new BusinessRuleException($exception->getMessage(), 0, $exception);
            }

            if (! $withdrawn) {
                throw new BusinessRuleException(__('wms_vlm.errors.cancel_refused'));
            }
        }

        return $this->apply($request, VlmRequestStatus::Cancelled);
    }

    /**
     * Applies what the gateway told about a request (a callback of the gateway).
     *
     * @param  array<string, mixed>  $payload  correlation_id, status and, optionally, quantity and error
     */
    public function handleCallback(WmsVlmDevice $device, array $payload): WmsVlmRequest
    {
        $request = WmsVlmRequest::query()
            ->where('vlm_device_id', $device->id)
            ->where('correlation_id', (string) $payload['correlation_id'])
            ->firstOrFail();

        $device->update(['last_seen_at' => Carbon::now()]);

        return $this->apply(
            $request,
            VlmRequestStatus::from((string) $payload['status']),
            isset($payload['quantity']) ? (string) $payload['quantity'] : null,
            isset($payload['error']) ? (string) $payload['error'] : null,
            $payload,
        );
    }

    /**
     * Moves the request to a new status. An end state is final, so applying anything to a closed request changes nothing.
     *
     * @param  array<string, mixed>  $raw
     */
    private function apply(WmsVlmRequest $request, VlmRequestStatus $status, ?string $quantity = null, ?string $error = null, array $raw = [], ?VlmDeviceStatus $deviceStatus = null): WmsVlmRequest
    {
        return DB::transaction(function () use ($request, $status, $quantity, $error, $raw, $deviceStatus): WmsVlmRequest {
            /** @var WmsVlmRequest $locked */
            $locked = WmsVlmRequest::query()->whereKey($request->id)->lockForUpdate()->firstOrFail();

            if (VlmRequestStatus::from($locked->status)->isTerminal()) {
                return $locked;
            }

            $closing = $status->isTerminal();
            $locked->update([
                'status' => $status->value,
                'quantity_confirmed' => $status === VlmRequestStatus::Completed ? ($quantity ?? $locked->quantity) : $locked->quantity_confirmed,
                'error_message' => $status === VlmRequestStatus::Failed ? ($error ?? __('wms_vlm.errors.gateway_failed')) : null,
                'response' => $raw !== [] ? $raw : $locked->response,
                'completed_at' => $closing ? Carbon::now() : null,
            ]);

            $this->refreshDevice((string) $locked->vlm_device_id, $deviceStatus, $status === VlmRequestStatus::Failed ? $locked->error_message : null);

            return $locked->refresh();
        });
    }

    private function refreshDevice(string $deviceId, ?VlmDeviceStatus $forced, ?string $error): void
    {
        $device = WmsVlmDevice::query()->find($deviceId);

        if ($device === null) {
            return;
        }

        $open = WmsVlmRequest::query()->where('vlm_device_id', $deviceId)->whereIn('status', VlmRequestStatus::open())->exists();
        $status = $forced ?? ($open ? VlmDeviceStatus::Busy : VlmDeviceStatus::Idle);

        $device->update(['status' => $status->value, 'last_error' => $forced === VlmDeviceStatus::Error ? $error : $device->last_error]);
    }

    private function deviceOf(WmsVlmRequest $request): WmsVlmDevice
    {
        return $request->relationLoaded('device') ? $request->device : WmsVlmDevice::query()->findOrFail($request->vlm_device_id);
    }

    private function callbackUrl(WmsVlmDevice $device): string
    {
        return route('api.v1.wms.vlm.callback', ['deviceId' => $device->id]);
    }

    /**
     * What the gateway needs to know about the goods, copied so the request stays readable if the item changes.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function payloadOf(array $data): array
    {
        $payload = [];

        if (isset($data['stock_item_id'])) {
            $payload['sku'] = StockItem::query()->whereKey($data['stock_item_id'])->value('sku');
        }

        if (isset($data['lot_id'])) {
            $payload['lot_code'] = StockLot::query()->whereKey($data['lot_id'])->value('lot_number');
        }

        return $payload;
    }
}
