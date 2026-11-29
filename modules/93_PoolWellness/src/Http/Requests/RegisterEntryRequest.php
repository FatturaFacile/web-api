<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\CorrectiveAction;
use Modules\PoolWellness\Domain\Enums\RegisterEntryType;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Enter a backwash, a make-up, a sanitization, a corrective action or an inspection in the self-control register.
 */
final class RegisterEntryRequest extends FormRequest
{
    use PoolRules;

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
            'installation_id' => ['required', 'uuid', $this->inTenant('pool_installations')],
            'entry_type' => ['required', Rule::enum(RegisterEntryType::class)->except([RegisterEntryType::WATER_TEST])],
            'recorded_at' => ['required', 'date'],
            'quantity_m3' => ['nullable', 'required_if:entry_type,'.RegisterEntryType::WATER_MAKEUP->value, 'numeric', 'gt:0', 'max:100000'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'corrective_action_code' => ['nullable', Rule::enum(CorrectiveAction::class)],
        ];
    }
}
