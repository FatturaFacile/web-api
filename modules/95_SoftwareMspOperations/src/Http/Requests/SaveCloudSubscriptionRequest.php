<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Domain\Enums\BillingCycle;
use Modules\SoftwareMspOperations\Domain\Enums\CloudVendor;
use Modules\SoftwareMspOperations\Domain\Enums\LicenseUnit;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Create or change a cloud / SaaS subscription of a customer.
 */
final class SaveCloudSubscriptionRequest extends FormRequest
{
    use MspRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->required();
        $create = $this->isMethod('POST');

        return [
            'customer_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'msp_contract_id' => ['nullable', 'uuid', $this->inTenant('msp_contracts')],
            'subscription_id' => ['nullable', 'uuid'],
            'vendor' => [$required, Rule::enum(CloudVendor::class)],
            'sku' => [$required, 'string', 'max:120'],
            'product_name' => [$required, 'string', 'max:200'],
            'distributor_ref' => ['nullable', 'string', 'max:160'],
            'unit' => [$required, Rule::enum(LicenseUnit::class)],
            'quantity' => [$create ? 'required' : 'prohibited', 'numeric', 'min:0', 'max:1000000'],
            'unit_price' => [$required, 'numeric', 'min:0', 'max:10000000'],
            'unit_cost' => [$required, 'numeric', 'min:0', 'max:10000000'],
            'billing_cycle' => [$required, Rule::enum(BillingCycle::class)],
            'billing_anchor' => [$create ? 'nullable' : 'prohibited', 'date'],
            'started_on' => [$create ? 'required' : 'prohibited', 'date'],
            'currency' => ['nullable', 'string', Rule::in(['EUR', 'CHF'])],
            'tax_rate' => ['nullable', 'numeric', 'between:0,100'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
