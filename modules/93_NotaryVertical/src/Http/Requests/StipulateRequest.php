<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Sign the deed: the stipulation date and whether the deed is collected (numero di raccolta).
 */
final class StipulateRequest extends FormRequest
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
            'stipulation_at' => ['nullable', 'date'],
            'collected' => ['nullable', 'boolean'],
        ];
    }
}
