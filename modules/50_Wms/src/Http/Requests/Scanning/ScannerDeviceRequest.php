<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Scanning\Enums\ScannerDriver;

/**
 * Payload to register a scanning device (POST, by its unique device id) or to change its record (PUT).
 */
final class ScannerDeviceRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'name' => ['required', 'string', 'max:120'],
            'vendor_driver' => ['required', Rule::in(ScannerDriver::values())],
            'model' => ['nullable', 'string', 'max:80'],
            'os_version' => ['nullable', 'string', 'max:40'],
            'app_version' => ['nullable', 'string', 'max:40'],
            'warehouse_id' => ['nullable', 'uuid', $this->ownRow('warehouses')],
            'warehouse_zone_id' => ['nullable', 'uuid', $this->ownRow('warehouse_zones')],
            'profile_id' => ['nullable', 'uuid', $this->ownRow('wms_scanner_profiles')],
            'assigned_user_id' => ['nullable', 'uuid'],
        ]);

        if ($this->isMethod('PUT')) {
            return $rules + ['status' => ['sometimes', Rule::in(['active', 'inactive', 'retired'])]];
        }

        return ['device_uid' => ['required', 'string', 'max:80', 'regex:/^[A-Za-z0-9._:-]+$/'], ...$rules, 'name' => ['nullable', 'string', 'max:120']];
    }
}
