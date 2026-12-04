<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Scanning\Enums\FeedbackSignal;
use Modules\Wms\Scanning\Enums\ScannerDriver;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Enums\SyncStatus;

/**
 * Filters of the scan activity log, the device list and the sync log.
 */
final class ScanEventFilterRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'device_id' => ['nullable', 'uuid'],
            'warehouse_id' => ['nullable', 'uuid'],
            'user_id' => ['nullable', 'uuid'],
            'workflow' => ['nullable', Rule::in(ScanWorkflow::values())],
            'signal' => ['nullable', Rule::in(array_map(static fn (FeedbackSignal $signal): string => $signal->value, FeedbackSignal::cases()))],
            'vendor_driver' => ['nullable', Rule::in(ScannerDriver::values())],
            'status' => ['nullable', 'string', 'max:20'],
            'sync_status' => ['nullable', Rule::in(SyncStatus::values())],
            'search' => ['nullable', 'string', 'max:100'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
            'page' => ['nullable', 'integer', 'min:1'],
        ];
    }
}
