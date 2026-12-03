<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Cash payment to an academic research partner.
 */
final class PartnerPaymentRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'milestone_id' => ['nullable', 'uuid'],
            'partner_code' => ['required', 'string', 'max:30'],
            'invoice_ref' => ['nullable', 'string', 'max:60'],
            'amount' => ['required', 'numeric', 'min:0.01'],
            'paid_at' => ['nullable', 'date'],
        ];
    }
}
