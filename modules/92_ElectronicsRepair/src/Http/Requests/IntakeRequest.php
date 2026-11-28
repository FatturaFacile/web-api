<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\DamageType;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;
use Modules\ElectronicsRepair\Domain\Enums\FmiStatus;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Express intake of a device at the counter.
 */
final class IntakeRequest extends FormRequest
{
    use RepairRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'customer_name' => ['required', 'string', 'max:160'],
            'customer_phone' => ['nullable', 'string', 'max:40'],
            'customer_email' => ['nullable', 'email', 'max:160'],
            'customer_locale' => ['nullable', Rule::in(['it', 'de', 'fr', 'en'])],
            'contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'notify_channel' => ['nullable', Rule::in(NotifyChannel::values())],
            'device_type' => ['nullable', Rule::in(DeviceType::values())],
            'device_brand' => ['nullable', 'string', 'max:60'],
            'device_model' => ['nullable', 'string', 'max:120'],
            'imei_or_serial' => ['required', 'string', 'max:40'],
            'fmi_status' => ['nullable', Rule::in(FmiStatus::values())],
            'damage_type' => ['nullable', Rule::in(DamageType::values())],
            'problem_description' => ['nullable', 'string', 'max:2000'],
            'liquid_damage_no_warranty' => ['nullable', 'boolean'],
            'untestable_on_intake_blank_screen' => ['nullable', 'boolean'],
            'passcode' => ['nullable', 'string', 'max:64'],
            'pattern' => ['nullable', 'array', 'max:9'],
            'pattern.*' => ['integer', 'between:0,8'],
            'auto_wipe_on_pickup' => ['nullable', 'boolean'],
            'esd_tray_number' => ['nullable', 'string', 'max:20'],
            'loaner_device_id' => ['nullable', 'uuid', $this->inTenant('erepair_loaner_devices')],
            'signature_image' => ['required', 'string', 'starts_with:data:image/png;base64,', 'max:700000'],
            'promised_minutes' => ['nullable', 'integer', 'between:'.config('erepair.express_minutes.min').','.config('erepair.express_minutes.max')],
            'quoted_amount' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'currency' => ['nullable', Rule::in(['EUR', 'CHF'])],
            'b2b_dealer_account_id' => ['nullable', 'uuid', $this->inTenant('erepair_b2b_dealer_accounts')],
            'checklist' => ['nullable', 'array'],
            'checklist.*' => ['nullable', Rule::in(['ok', 'fail', 'na'])],
            'battery_health_percent' => ['nullable', 'integer', 'between:0,100'],
            'cosmetic_notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
