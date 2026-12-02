<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Build the competence plan of a policy: optional total cost, rebuild of an unposted plan and the inception entry on the prepaid account.
 */
final class GenerateDeferralRequest extends FormRequest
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
            'total_cost' => ['nullable', 'numeric', 'gt:0', 'max:1000000000'],
            'regenerate' => ['nullable', 'boolean'],
            'book_inception' => ['nullable', 'boolean'],
        ];
    }
}
