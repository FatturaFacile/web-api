<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\PpeSuitability;

/**
 * Complete and sign a pre-purchase examination.
 */
final class CompletePpeRequest extends FormRequest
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
            'suitability' => ['required', Rule::enum(PpeSuitability::class)],
            'final_assessment' => ['required', 'string', 'max:10000'],
            'signed_by' => ['required', 'string', 'max:120'],
        ];
    }
}
