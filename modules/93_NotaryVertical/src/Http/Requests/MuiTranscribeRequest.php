<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Transcription (nota di trascrizione / Conservatoria) of a registered deed; `clean` tells whether it is free of prejudicial formalities.
 */
final class MuiTranscribeRequest extends FormRequest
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
            'transcription_note_number' => ['required', 'string', 'max:60'],
            'transcription_date' => ['required', 'date'],
            'conservatoria' => ['nullable', 'string', 'max:120'],
            'clean' => ['required', 'boolean'],
            'cadastral_transfer_reference' => ['nullable', 'string', 'max:60'],
        ];
    }
}
