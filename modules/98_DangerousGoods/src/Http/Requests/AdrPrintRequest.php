<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Language of the ADR documents of a delivery note (the language of the driver); the language of the origin country when omitted.
 */
final class AdrPrintRequest extends FormRequest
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
            'language' => ['nullable', 'string', Rule::in((array) config('dangerous_goods.languages'))],
        ];
    }
}
