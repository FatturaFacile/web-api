<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Services\WmsCrudService;
use Modules\Wms\Vlm\Enums\VlmDeviceStatus;
use Modules\Wms\Vlm\Enums\VlmRequestStatus;
use Modules\Wms\Vlm\Exceptions\VlmGatewayException;

/**
 * Registered lifts: the device record with its gateway endpoint, token and callback secret. A lift with open requests cannot be
 * deleted.
 */
final class VlmDeviceService extends WmsCrudService
{
    public function __construct(private readonly VlmDriverManager $drivers) {}

    protected function modelClass(): string
    {
        return WmsVlmDevice::class;
    }

    protected function prepare(string $tenantId, array $data, ?Model $existing): array
    {
        if ($existing === null) {
            $data['callback_secret'] = Str::random(48);
            $data['status'] = VlmDeviceStatus::Offline->value;
        }

        return $data;
    }

    protected function assertDeletable(Model $record): void
    {
        $open = WmsVlmRequest::query()
            ->where('vlm_device_id', $record->getKey())
            ->whereIn('status', VlmRequestStatus::open())
            ->exists();

        if ($open) {
            throw ValidationException::withMessages(['id' => [__('wms_vlm.errors.device_in_use')]]);
        }
    }

    /**
     * Gives the device a new callback secret; the previous one stops working at once.
     */
    public function rotateSecret(WmsVlmDevice $device): string
    {
        $secret = Str::random(48);
        $device->update(['callback_secret' => $secret]);

        return $secret;
    }

    /**
     * Asks the gateway whether it answers and records the result on the device.
     */
    public function ping(WmsVlmDevice $device): WmsVlmDevice
    {
        try {
            $alive = $this->drivers->for($device)->ping($device);
            $error = $alive ? null : __('wms_vlm.errors.gateway_silent');
        } catch (VlmGatewayException $exception) {
            $alive = false;
            $error = $exception->getMessage();
        }

        $open = WmsVlmRequest::query()->where('vlm_device_id', $device->id)->whereIn('status', VlmRequestStatus::open())->exists();
        $device->update([
            'status' => $alive ? ($open ? VlmDeviceStatus::Busy->value : VlmDeviceStatus::Idle->value) : VlmDeviceStatus::Offline->value,
            'last_error' => $error,
            'last_seen_at' => $alive ? Carbon::now() : $device->last_seen_at,
        ]);

        return $device->refresh();
    }
}
