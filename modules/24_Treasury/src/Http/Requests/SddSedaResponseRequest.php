<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A mandate acceptance report of the debtor bank (pain.012) or one answer entered by hand.
 */
final class SddSedaResponseRequest extends FormRequest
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
            'file' => ['required_without:message_id', 'nullable', 'file', 'mimes:xml,txt', 'max:10240'],
            'message_id' => ['required_without:file', 'nullable', 'uuid'],
            'accepted' => ['required_with:message_id', 'boolean'],
            'code' => ['nullable', 'string', 'max:8'],
        ];
    }
}
