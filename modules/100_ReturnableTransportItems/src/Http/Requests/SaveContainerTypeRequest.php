<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ReturnableTransportItems\Domain\Enums\BillingCycle;
use Modules\ReturnableTransportItems\Domain\Enums\ContainerCategory;
use Modules\ReturnableTransportItems\Domain\Enums\TrackingMode;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Create or change a container type. */
final class SaveContainerTypeRequest extends FormRequest
{
    use RtiRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'code' => [$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('rti_container_types', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'name' => [$required, 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'category' => [$required, Rule::in(ContainerCategory::values())],
            'tracking_mode' => [$required, Rule::in(TrackingMode::values())],
            'pool_provider' => ['nullable', 'string', 'max:40'],
            'tare_weight_kg' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'capacity_liters' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'dimensions_cm' => ['nullable', 'string', 'max:60'],
            'replacement_value' => ['sometimes', 'numeric', 'min:0', 'max:100000000'],
            'deposit_amount' => ['sometimes', 'numeric', 'min:0', 'max:100000000'],
            'currency' => ['sometimes', 'string', 'size:3', Rule::in(['EUR', 'CHF', 'USD', 'GBP', 'eur', 'chf', 'usd', 'gbp'])],
            'default_free_days' => ['sometimes', 'integer', 'min:0', 'max:3650'],
            'default_daily_demurrage_rate' => ['sometimes', 'numeric', 'min:0', 'max:100000'],
            'billing_cycle' => ['sometimes', Rule::in(BillingCycle::values())],
            'requires_sanitation_on_return' => ['sometimes', 'boolean'],
            'max_uses_before_sanitation' => ['sometimes', 'integer', 'min:0', 'max:10000'],
            'requires_periodic_inspection' => ['sometimes', 'boolean'],
            'inspection_interval_months' => ['nullable', 'integer', 'min:1', 'max:240'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
