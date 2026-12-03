<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

final class StoreLinkingRequest extends FormRequest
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
            'voice_platform' => ['required', 'string', Rule::in(VoicePlatform::values())],
            'locale' => ['required', 'string', Rule::in(VoiceLocale::values())],
            'display_name' => ['nullable', 'string', 'max:160'],
            'device_fingerprint' => ['nullable', 'string', 'max:191'],
            'allowed_voice_intents' => ['nullable', 'array'],
            'allowed_voice_intents.*' => ['string', Rule::in(array_map(static fn (VoiceIntent $intent): string => $intent->value, VoiceIntent::configurable()))],
        ];
    }
}
