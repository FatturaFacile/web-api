<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Posts a manual GAAP adjustment journal.
 */
final class PostJournalRequest extends FormRequest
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
            'description' => ['required', 'string', 'max:255'],
            'rationale' => ['nullable', 'string', 'max:2000'],
            'lines' => ['required', 'array', 'min:2', 'max:200'],
            'lines.*.account_code' => ['required', 'string', 'max:20'],
            'lines.*.node_id' => ['nullable', 'uuid'],
            'lines.*.debit' => ['nullable', 'numeric', 'min:0'],
            'lines.*.credit' => ['nullable', 'numeric', 'min:0'],
        ];
    }
}
