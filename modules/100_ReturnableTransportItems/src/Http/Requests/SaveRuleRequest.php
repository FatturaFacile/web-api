<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Create or change a free-days / demurrage rule. */
final class SaveRuleRequest extends FormRequest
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
            'rti_container_type_id' => $this->typeRule(false),
            'counterparty_type' => [$required, Rule::in(CounterpartyType::values())],
            'counterparty_id' => $this->contactRule(false),
            'free_days' => [$required, 'integer', 'min:0', 'max:3650'],
            'daily_demurrage_rate' => [$required, 'numeric', 'min:0', 'max:100000'],
            'grace_period_days' => ['sometimes', 'integer', 'min:0', 'max:365'],
            'buyout_threshold_days' => ['nullable', 'integer', 'min:1', 'max:3650'],
            'replacement_unit_price' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'currency' => ['sometimes', 'string', 'size:3'],
            'valid_from' => ['nullable', 'date'],
            'valid_to' => ['nullable', 'date'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
