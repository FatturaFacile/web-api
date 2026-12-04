<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Vlm;

use Closure;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Vlm\Enums\VlmVendor;

/**
 * Payload to register or change a vertical lift module.
 */
final class VlmDeviceRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'warehouse_zone_id' => ['nullable', 'uuid', $this->ownRow('warehouse_zones'), $this->zoneInWarehouse()],
            'code' => ['required', 'string', 'max:40', $this->uniqueIn('wms_vlm_devices', 'code', ['warehouse_id'])],
            'name' => ['required', 'string', 'max:120'],
            'vendor' => ['required', Rule::in(VlmVendor::values())],
            'endpoint_url' => ['nullable', 'url:http,https', 'max:255'],
            'auth_token' => ['nullable', 'string', 'max:500'],
            'is_active' => ['sometimes', 'boolean'],
            'settings' => ['nullable', 'array'],
            'settings.dispatch_path' => ['nullable', 'string', 'max:200'],
            'settings.status_path' => ['nullable', 'string', 'max:200'],
            'settings.cancel_path' => ['nullable', 'string', 'max:200'],
            'settings.ping_path' => ['nullable', 'string', 'max:200'],
            'settings.operations' => ['nullable', 'array'],
            'settings.operations.*' => ['string', 'max:40'],
            'settings.statuses' => ['nullable', 'array'],
            'settings.statuses.*' => ['string', Rule::in(['dispatched', 'in_progress', 'completed', 'failed', 'cancelled'])],
            'notes' => ['nullable', 'string', 'max:5000'],
        ]);

        return $this->isMethod('POST') ? [
            'warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')],
            ...$rules,
        ] : $rules;
    }

    /**
     * The zone must belong to the warehouse of the lift.
     */
    private function zoneInWarehouse(): Closure
    {
        return function (string $attribute, mixed $value, Closure $fail): void {
            if ($value === null) {
                return;
            }

            $warehouseId = $this->valueOf('warehouse_id', 'wms_vlm_devices');
            $zoneWarehouse = DB::table('warehouse_zones')->where('id', (string) $value)->value('warehouse_id');

            if ($warehouseId === null || (string) $zoneWarehouse !== (string) $warehouseId) {
                $fail(__('wms_vlm.errors.zone_other_warehouse'));
            }
        };
    }
}
