<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Treasury\Models\SddMandate;

/**
 * The collection date and scheme whose collectable receivables are listed.
 */
final class SddCandidatesRequest extends FormRequest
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
            'collection_date' => ['required', 'date'],
            'scheme' => ['required', 'string', Rule::in(SddMandate::SCHEMES)],
            'customer_id' => ['nullable', 'uuid'],
        ];
    }
}
