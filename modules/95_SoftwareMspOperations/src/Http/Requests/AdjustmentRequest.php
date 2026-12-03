<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Manual credit or debit of the hours of a contract.
 */
final class AdjustmentRequest extends FormRequest
{
    use MspRules;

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
            'direction' => ['required', Rule::in(['credit', 'debit'])],
            'hours' => ['required', 'numeric', 'gt:0', 'max:100000'],
            'reason' => ['required', 'string', 'max:1000'],
        ];
    }
}
