<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\PriceTier;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Create or change a B2B partner shop account.
 */
final class SaveDealerRequest extends FormRequest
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
            'name' => ['required', 'string', 'max:160', $this->uniqueInTenant('erepair_b2b_dealer_accounts', 'name', $this->route('id'))],
            'vat_number' => ['nullable', 'string', 'max:40'],
            'email' => ['nullable', 'email', 'max:160'],
            'phone' => ['nullable', 'string', 'max:40'],
            'price_tier' => ['nullable', Rule::in(PriceTier::values())],
            'discount_percent' => ['nullable', 'numeric', 'between:0,100'],
            'currency' => ['nullable', Rule::in(['EUR', 'CHF'])],
            'is_active' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
