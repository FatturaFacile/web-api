<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Record the birth of a foal (live foal guarantee: alive 48 hours after the birth).
 */
final class FoalingRequest extends FormRequest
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
            'foaled_at' => ['required', 'date'],
            'live_foal' => ['required', 'boolean'],
            'alive_at_48h' => ['nullable', 'boolean'],
        ];
    }
}
