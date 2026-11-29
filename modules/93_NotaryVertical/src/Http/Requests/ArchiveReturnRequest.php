<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Generate the monthly archive return of a notary.
 */
final class ArchiveReturnRequest extends FormRequest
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
            'notary_code' => ['required', 'string', 'max:40'],
            'year' => ['required', 'integer', 'between:2000,2100'],
            'month' => ['required', 'integer', 'between:1,12'],
        ];
    }
}
