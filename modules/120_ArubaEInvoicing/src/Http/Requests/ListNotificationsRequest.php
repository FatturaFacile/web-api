<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class ListNotificationsRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'direction' => ['sometimes', Rule::in(['out', 'in'])],
            'type' => ['sometimes', Rule::in(['NS', 'RC', 'MC', 'NE', 'DT', 'AT', 'MT'])],
            'search' => ['sometimes', 'string', 'max:100'],
            'per_page' => ['sometimes', 'integer', 'between:1,100'],
        ];
    }
}
