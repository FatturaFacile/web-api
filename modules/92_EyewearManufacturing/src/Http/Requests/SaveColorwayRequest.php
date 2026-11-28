<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Create or change a colorway of a model.
 */
final class SaveColorwayRequest extends FormRequest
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
            'code' => ['required', 'string', 'max:20', 'regex:/^[A-Za-z0-9._-]+$/'],
            'name' => ['required', 'string', 'max:80'],
            'front_color' => ['nullable', 'string', 'max:60'],
            'temple_color' => ['nullable', 'string', 'max:60'],
            'front_image_url' => ['nullable', 'url', 'max:500'],
            'three_quarter_image_url' => ['nullable', 'url', 'max:500'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
