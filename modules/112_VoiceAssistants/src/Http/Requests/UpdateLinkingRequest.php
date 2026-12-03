<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;

final class UpdateLinkingRequest extends FormRequest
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
            'locale' => ['sometimes', 'string', Rule::in(VoiceLocale::values())],
            'display_name' => ['sometimes', 'nullable', 'string', 'max:160'],
            'allowed_voice_intents' => ['sometimes', 'array'],
            'allowed_voice_intents.*' => ['string', Rule::in(array_map(static fn (VoiceIntent $intent): string => $intent->value, VoiceIntent::configurable()))],
        ];
    }
}
