<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Enums\ScannerDriver;
use Modules\Wms\Scanning\Services\ScannerProvisioningBuilder;

/**
 * Payload to create or change a scanner hardware profile: the vendor driver, its intent / SDK settings, the enabled
 * symbologies, the feedback rules and the keyboard wedge settings.
 */
final class ScannerProfileRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->forMethod([
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_scanner_profiles', 'code')],
            'name' => ['required', 'string', 'max:120'],
            'vendor_driver' => ['required', Rule::in(ScannerDriver::values())],
            'description' => ['nullable', 'string', 'max:1000'],
            'config' => ['nullable', 'array'],
            'config.action' => ['nullable', 'string', 'max:200'],
            'config.category' => ['nullable', 'string', 'max:200'],
            'config.data_extra' => ['nullable', 'string', 'max:200'],
            'config.intent_delivery' => ['nullable', 'integer', 'between:0,2'],
            'config.scanner_selection' => ['nullable', 'string', 'max:40'],
            'config.antenna_power_dbm' => ['nullable', 'integer', 'between:0,33'],
            'config.session' => ['nullable', Rule::in(['S0', 'S1', 'S2', 'S3'])],
            'config.rssi_threshold_dbm' => ['nullable', 'integer', 'between:-100,0'],
            'config.dedup_window_ms' => ['nullable', 'integer', 'between:0,60000'],
            'config.torch' => ['nullable', 'boolean'],
            'config.scan_interval_ms' => ['nullable', 'integer', 'between:50,5000'],
            'symbologies' => ['nullable', 'array', 'max:30'],
            'symbologies.*' => ['string', Rule::in([...array_keys(ScannerProvisioningBuilder::DATAWEDGE_DECODERS), 'code39', 'code93'])],
            'feedback_rules' => ['nullable', 'array'],
            'feedback_rules.*.beep' => ['nullable', 'string', 'max:40'],
            'feedback_rules.*.vibrate_ms' => ['nullable', 'array', 'max:10'],
            'feedback_rules.*.vibrate_ms.*' => ['integer', 'min:10', 'max:2000'],
            'feedback_rules.*.led' => ['nullable', Rule::in(['green', 'amber', 'red', 'off'])],
            'feedback_rules.*.duration_ms' => ['nullable', 'integer', 'between:0,5000'],
            'wedge' => ['nullable', 'array'],
            'wedge.prefix' => ['nullable', 'string', 'max:10'],
            'wedge.suffix' => ['nullable', 'string', 'max:10'],
            'wedge.inter_char_ms' => ['nullable', 'integer', 'between:5,500'],
            'wedge.min_length' => ['nullable', 'integer', 'between:1,50'],
            'conflict_policy' => ['nullable', 'string', Rule::in(ConflictPolicy::values())],
            'is_default' => ['boolean'],
            'is_active' => ['boolean'],
        ]);
    }
}
