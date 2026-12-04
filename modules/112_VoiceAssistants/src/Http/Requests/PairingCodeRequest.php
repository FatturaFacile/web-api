<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

final class PairingCodeRequest extends FormRequest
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
            'voice_platform' => ['required', 'string', Rule::in([VoicePlatform::AppleSiriAppShortcuts->value, VoicePlatform::InAppVoiceWebRtc->value, VoicePlatform::GoogleAssistantAction->value])],
            'locale' => ['required', 'string', Rule::in(VoiceLocale::values())],
        ];
    }
}
