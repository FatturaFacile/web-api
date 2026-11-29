<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Outcome of the Sistema TS transmission of an invoice: the protocol of the receipt, or the rejection.
 */
final class TransmissionRequest extends FormRequest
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
            'accepted' => ['required', 'boolean'],
            'transmission_protocol' => ['required_if:accepted,true', 'nullable', 'string', 'max:60'],
        ];
    }
}
