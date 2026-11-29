<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Release of a price deposit to the seller (svincolo deposito prezzo).
 */
final class ReleaseEscrowRequest extends FormRequest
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
            'value_date' => ['required', 'date'],
            'bank_reference' => ['nullable', 'string', 'max:80'],
        ];
    }
}
