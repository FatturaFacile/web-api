<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Release (svincolo, original deed returned) or escussion of a guarantee, and the posting of a commission.
 */
final class GuaranteeTransitionRequest extends FormRequest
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
            'event_date' => ['nullable', 'date_format:Y-m-d'],
            'called_amount' => ['nullable', 'numeric', 'gt:0', 'max:999999999999'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
