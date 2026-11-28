<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Add a size to the caliber grid of a model, as a label (52□18-145) or as the three measures.
 */
final class SaveCaliberRequest extends FormRequest
{
    use EyewearRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'label' => ['required_without:lens_width', 'nullable', 'string', 'max:20'],
            'lens_width' => ['required_without:label', 'nullable', 'integer', 'min:20', 'max:80'],
            'bridge' => ['required_with:lens_width', 'nullable', 'integer', 'min:8', 'max:30'],
            'temple_length' => ['required_with:lens_width', 'nullable', 'integer', 'min:90', 'max:180'],
            'base_curve' => ['nullable', 'numeric', 'min:0', 'max:15'],
        ];
    }
}
