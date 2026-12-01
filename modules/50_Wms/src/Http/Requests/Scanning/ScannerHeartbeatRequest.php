<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * The telemetry a device reports on a heartbeat.
 */
final class ScannerHeartbeatRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'battery_level' => ['nullable', 'integer', 'min:0', 'max:100'],
            'is_charging' => ['nullable', 'boolean'],
            'connectivity' => ['nullable', Rule::in(['wifi', 'cellular', 'ethernet', 'offline'])],
            'app_version' => ['nullable', 'string', 'max:40'],
            'telemetry' => ['nullable', 'array'],
            'telemetry.signal_dbm' => ['nullable', 'integer', 'min:-140', 'max:0'],
            'telemetry.queued_events' => ['nullable', 'integer', 'min:0'],
            'telemetry.free_storage_mb' => ['nullable', 'integer', 'min:0'],
            'telemetry.scanner_status' => ['nullable', 'string', 'max:40'],
        ];
    }
}
