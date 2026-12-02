<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Decision of the insurer on a claim: the approval date of an approval, the reason of a rejection.
 */
final class ClaimDecisionRequest extends FormRequest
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
            'approved_on' => ['nullable', 'date', 'before_or_equal:today'],
            'rejection_reason' => [$this->routeIs('corporate-insurance.claims.reject') ? 'required' : 'nullable', 'string', 'max:255'],
        ];
    }
}
