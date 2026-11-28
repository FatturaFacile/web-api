<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\BuybackPurpose;
use Modules\ElectronicsRepair\Domain\Enums\DeviceCondition;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;
use Modules\ElectronicsRepair\Domain\Enums\FmiStatus;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Buy a used or broken device from a customer.
 */
final class RecordBuybackRequest extends FormRequest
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
            'contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'seller_name' => ['required', 'string', 'max:160'],
            'seller_tax_code' => ['nullable', 'string', 'max:40'],
            'seller_document' => ['nullable', 'string', 'max:80'],
            'seller_address' => ['nullable', 'string', 'max:255'],
            'device_type' => ['nullable', Rule::in(DeviceType::values())],
            'device_brand' => ['nullable', 'string', 'max:60'],
            'device_model' => ['nullable', 'string', 'max:120'],
            'imei_or_serial' => ['required', 'string', 'max:40'],
            'condition' => ['nullable', Rule::in(DeviceCondition::values())],
            'fmi_status' => ['nullable', Rule::in(FmiStatus::values())],
            'purchase_price' => ['required', 'numeric', 'gt:0', 'max:1000000'],
            'expected_resale_price' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'currency' => ['nullable', Rule::in(['EUR', 'CHF'])],
            'purpose' => ['nullable', Rule::in(BuybackPurpose::values())],
        ];
    }
}
