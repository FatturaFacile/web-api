<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Appraisal of the loss adjuster: the amount recognised, the date and the adjuster.
 */
final class AppraiseClaimRequest extends FormRequest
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
            'recognized_amount' => ['required', 'numeric', 'min:0', 'max:1000000000'],
            'appraisal_date' => ['nullable', 'date', 'before_or_equal:today'],
            'loss_adjuster_name' => ['nullable', 'string', 'max:160'],
        ];
    }
}
