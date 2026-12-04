<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\BayType;

/**
 * Create a bay (a bay of the workshop module with its profile) or change its name, status and profile.
 */
final class SaveBayRequest extends FormRequest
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
        $create = $this->isMethod('POST');

        return [
            'code' => [$create ? 'required' : 'prohibited', 'string', 'max:30', 'regex:/^[A-Za-z0-9_-]+$/'],
            'name' => [$create ? 'required' : 'sometimes', 'string', 'max:120'],
            'bay_type' => ['nullable', Rule::enum(BayType::class)],
            'capacity' => ['nullable', 'integer', 'min:1', 'max:20'],
            'color' => ['nullable', 'string', 'regex:/^#[0-9A-Fa-f]{6}$/'],
            'sort_order' => ['nullable', 'integer', 'min:0', 'max:1000'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
