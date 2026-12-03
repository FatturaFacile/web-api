<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TransferPricing\Application\Services\AgreementService;

/**
 * Benefit test evidence of an agreement: the checklist and the description; the test is verified only with every point ticked.
 */
final class BenefitTestRequest extends FormRequest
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
            'verified' => ['required', 'boolean'],
            'description' => ['nullable', 'string', 'max:5000'],
            'checklist' => ['nullable', 'array'],
            'checklist.*.key' => ['required', 'string', Rule::in(AgreementService::BENEFIT_CHECKLIST)],
            'checklist.*.checked' => ['required', 'boolean'],
            'checklist.*.evidence_note' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
