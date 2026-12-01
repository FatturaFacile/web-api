<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Accept or reject a published grade.
 */
final class DecisionRequest extends FormRequest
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
            'decision' => ['required', 'in:accepted,rejected'],
        ];
    }
}
