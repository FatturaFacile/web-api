<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class SetVoicePinRequest extends FormRequest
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
        $min = (int) config('voice_assistant.pin.min_length', 4);
        $max = (int) config('voice_assistant.pin.max_length', 6);

        return [
            'pin' => ['required', 'string', 'regex:/^\d{'.$min.','.$max.'}$/'],
            'pin_confirmation' => ['required', 'same:pin'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public function messages(): array
    {
        return [
            'pin.regex' => __('voice_assistant.errors.pin_format', [
                'min' => (int) config('voice_assistant.pin.min_length', 4),
                'max' => (int) config('voice_assistant.pin.max_length', 6),
            ]),
            'pin_confirmation.same' => __('voice_assistant.errors.pin_mismatch'),
        ];
    }
}
