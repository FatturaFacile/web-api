<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BillsPortfolio\Domain\Enums\EffectType;

/**
 * Live stamp duty calculator of the registration form.
 */
final class StampCalculationRequest extends FormRequest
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
            'effect_type' => ['required', Rule::enum(EffectType::class)],
            'amount' => ['required', 'numeric', 'min:0', 'max:9999999999'],
            'stamp_duty_declared' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'issue_date' => ['nullable', 'date_format:Y-m-d'],
            'country' => ['nullable', 'string', 'size:2', 'alpha'],
        ];
    }
}
