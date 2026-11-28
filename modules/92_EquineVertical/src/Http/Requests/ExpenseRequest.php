<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Add a manual unbilled expense of a horse (for example the monthly box boarding).
 */
final class ExpenseRequest extends FormRequest
{
    use EquineRules;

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
            'dossier_id' => ['required', 'uuid', $this->inTenant('equine_patient_dossiers')],
            'source' => ['required', Rule::enum(ExpenseSource::class)],
            'description' => ['required', 'string', 'max:255'],
            'expense_date' => ['required', 'date'],
            'amount_net' => ['required', 'numeric', 'gt:0', 'max:9999999'],
            'vat_rate' => ['nullable', 'numeric', 'between:0,100'],
        ];
    }
}
