<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Gross benefit and due date of a Verrechnungssteuer computation.
 */
final class VstPreviewRequest extends FormRequest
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
            'gross_amount' => ['required', 'numeric', 'min:0', 'max:999999999999'],
            'due_date' => ['required', 'date_format:Y-m-d'],
        ];
    }
}
