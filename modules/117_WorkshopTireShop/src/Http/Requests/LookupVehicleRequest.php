<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\LookupKeyType;

/**
 * Vehicle registry lookup by plate, VIN or Typenschein.
 */
final class LookupVehicleRequest extends FormRequest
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
            'query' => ['required', 'string', 'min:3', 'max:40'],
            'type' => ['nullable', Rule::enum(LookupKeyType::class)],
            'refresh' => ['nullable', 'boolean'],
        ];
    }
}
