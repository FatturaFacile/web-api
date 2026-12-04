<?php

declare(strict_types=1);

namespace Modules\Invoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class UpdateNumberingSeriesRequest extends FormRequest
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
            'prefix' => ['sometimes', 'string', 'regex:'.StoreNumberingSeriesRequest::PrefixPattern],
            'padding' => ['sometimes', 'integer', 'min:1', 'max:10'],
            'next_number' => ['sometimes', 'integer', 'min:1', 'max:999999999'],
        ];
    }
}
