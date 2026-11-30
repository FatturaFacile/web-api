<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Gauze and instrument count of the procedure.
 */
final class RecordCountsRequest extends FormRequest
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
            'stage' => ['required', 'string', 'in:initial,final'],
            'gauze_count' => ['required', 'integer', 'min:0', 'max:1000'],
            'instrument_count' => ['required', 'integer', 'min:0', 'max:1000'],
        ];
    }
}
