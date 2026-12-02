<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TransferPricing\Domain\Enums\CostClassification;

/**
 * Period, scope and manual overrides of an allocation run (preview and simulation).
 */
final class RunRequest extends FormRequest
{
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
            'period_start' => ['required', 'date'],
            'period_end' => ['required', 'date', 'after_or_equal:period_start'],
            'period_kind' => ['nullable', Rule::in(['MONTHLY', 'QUARTERLY', 'ANNUAL', 'YEAR_END'])],
            'agreement_ids' => ['required', 'array', 'min:1'],
            'agreement_ids.*' => ['uuid'],
            'exchange_rate' => ['nullable', 'numeric', 'gt:0', 'max:100000'],
            'currency' => ['nullable', Rule::in(['CHF', 'EUR'])],
            'notes' => ['nullable', 'string', 'max:2000'],
            'overrides' => ['nullable', 'array', 'max:500'],
            'overrides.*.source_reference_id' => ['required', 'string', 'max:64'],
            'overrides.*.classification' => ['required', Rule::enum(CostClassification::class)],
            'overrides.*.note' => ['required', 'string', 'min:3', 'max:1000'],
        ];
    }
}
