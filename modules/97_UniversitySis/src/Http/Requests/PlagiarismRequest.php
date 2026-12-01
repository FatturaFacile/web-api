<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Record the similarity score of the plagiarism check.
 */
final class PlagiarismRequest extends FormRequest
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
            'similarity_score' => ['required', 'numeric', 'between:0,100'],
        ];
    }
}
