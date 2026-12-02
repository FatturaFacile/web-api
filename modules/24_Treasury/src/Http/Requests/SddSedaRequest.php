<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Treasury\Models\SedaMessage;

/**
 * A SEDA alignment request for a mandate.
 */
final class SddSedaRequest extends FormRequest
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
            'type' => ['required', 'string', Rule::in([SedaMessage::ACTIVATION, SedaMessage::MODIFICATION, SedaMessage::CANCELLATION])],
            'reason' => ['nullable', 'string', 'max:105'],
        ];
    }
}
