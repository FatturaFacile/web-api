<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

/**
 * An audio clip recorded by the console or the mobile client (multipart). Size and formats come from config/voice_assistant.php.
 */
final class TranscribeAudioRequest extends FormRequest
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
            'audio' => ['required', 'file', 'max:'.(int) config('voice_assistant.speech_to_text.max_audio_kilobytes', 5120), 'mimes:'.implode(',', (array) config('voice_assistant.speech_to_text.allowed_mimes', ['webm', 'wav', 'mp3', 'mp4', 'm4a', 'ogg']))],
            'voice_platform' => ['nullable', 'string', Rule::in(VoicePlatform::values())],
            'locale' => ['nullable', 'string', Rule::in(VoiceLocale::values())],
            'session_id' => ['nullable', 'string', 'max:191'],
            'device_id' => ['nullable', 'string', 'max:191'],
            'correlation_id' => ['nullable', 'string', 'max:64'],
        ];
    }
}
