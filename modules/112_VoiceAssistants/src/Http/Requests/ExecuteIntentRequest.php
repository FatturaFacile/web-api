<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

/**
 * One command of a personal surface (Siri Shortcuts, Android App Actions, the Flutter client, the browser console): the intent and its slots, or a
 * text utterance to interpret, inside a session that carries the PIN challenge.
 */
final class ExecuteIntentRequest extends FormRequest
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
            'voice_platform' => ['nullable', 'string', Rule::in(VoicePlatform::values())],
            'intent' => ['required_without:utterance', 'nullable', 'string', 'max:80'],
            'utterance' => ['required_without:intent', 'nullable', 'string', 'max:1000'],
            'slots' => ['nullable', 'array'],
            'slots.*' => ['nullable', 'max:2000'],
            'session_id' => ['nullable', 'string', 'max:191'],
            'locale' => ['nullable', 'string', Rule::in(VoiceLocale::values())],
            'device_id' => ['nullable', 'string', 'max:191'],
            'correlation_id' => ['nullable', 'string', 'max:64'],
        ];
    }

    public function after(): array
    {
        return [function ($validator): void {
            $intent = $this->input('intent');

            if (is_string($intent) && $intent !== '' && VoiceIntent::resolve($intent) === null) {
                $validator->errors()->add('intent', __('voice_assistant.errors.unknown_intent', ['intent' => $intent]));
            }
        }];
    }
}
