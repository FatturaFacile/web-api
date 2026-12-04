<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Requests\PublicApi;

use Illuminate\Foundation\Http\FormRequest;

final class PublicTemplateIndexRequest extends FormRequest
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
            'channel' => ['nullable', 'string', 'max:30'],
            'locale' => ['nullable', 'string', 'max:10'],
            'code' => ['nullable', 'string', 'max:100'],
        ];
    }
}
