<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Requests\PublicApi;

use Illuminate\Foundation\Http\FormRequest;

final class PublicF24DeadlineRequest extends FormRequest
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
            'days_ahead' => ['nullable', 'integer', 'min:1', 'max:365'],
            'include_overdue' => ['nullable', 'boolean'],
        ];
    }
}
