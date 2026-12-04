<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MasterDataManagement\Domain\Enums\RegistryScope;

/**
 * Query string of the official registry search (GET).
 */
final class RegistryLookupRequest extends FormRequest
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
            'q' => ['required', 'string', 'min:3', 'max:120'],
            'scope' => ['nullable', Rule::enum(RegistryScope::class)],
            'country' => ['nullable', 'string', 'size:2', 'alpha'],
            'canton' => ['nullable', 'string', 'min:2', 'max:30'],
            'limit' => ['nullable', 'integer', 'between:1,25'],
        ];
    }
}
