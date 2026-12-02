<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Link of a configuration item to a ticket or a maintenance contract.
 */
final class LinkAssetRequest extends FormRequest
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
            'type' => ['required', Rule::in(['ticket', 'contract'])],
            'id' => ['required', 'uuid'],
        ];
    }
}
