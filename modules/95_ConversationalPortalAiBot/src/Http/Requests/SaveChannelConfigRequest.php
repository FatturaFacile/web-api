<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Validator;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;

/**
 * Create or change a chat channel of the company: locales, persona, business hours, handoff thresholds, rate limit, allowed tools per role, widget
 * appearance and the credentials of the external bridges.
 */
final class SaveChannelConfigRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'name' => [$required, 'string', 'max:120'],
            'channel' => [$required, Rule::enum(ChannelType::class)],
            'is_enabled' => ['sometimes', 'boolean'],
            'enabled_locales' => [$required, 'array', 'min:1'],
            'enabled_locales.*' => ['string', Rule::in(ChatLocales::SUPPORTED)],
            'default_locale' => [$required, 'string', Rule::in(ChatLocales::SUPPORTED)],
            'persona' => ['nullable', 'array'],
            'persona.name' => ['nullable', 'string', 'max:60'],
            'persona.tone' => ['nullable', 'string', Rule::in(['professional', 'friendly', 'formal'])],
            'business_hours' => ['nullable', 'array'],
            'business_hours.timezone' => ['nullable', 'timezone'],
            'business_hours.windows' => ['nullable', 'array', 'max:14'],
            'business_hours.windows.*.days' => ['required_with:business_hours.windows', 'array'],
            'business_hours.windows.*.days.*' => ['integer', 'between:1,7'],
            'business_hours.windows.*.from' => ['required_with:business_hours.windows', 'date_format:H:i'],
            'business_hours.windows.*.to' => ['required_with:business_hours.windows', 'date_format:H:i'],
            'handoff_sentiment_threshold' => ['sometimes', 'numeric', 'between:-1,0.5'],
            'max_fallback_turns' => ['sometimes', 'integer', 'between:1,10'],
            'human_request_triggers' => ['nullable', 'array', 'max:50'],
            'human_request_triggers.*' => ['string', 'max:80'],
            'rate_limit_per_minute' => ['sometimes', 'integer', 'between:1,120'],
            'allowed_tools' => ['nullable', 'array'],
            'allowed_tools.*' => ['array'],
            'allowed_tools.*.*' => ['string', 'max:80'],
            'widget_appearance' => ['nullable', 'array'],
            'widget_appearance.primary_color' => ['nullable', 'regex:/^#[0-9a-fA-F]{6}$/'],
            'widget_appearance.position' => ['nullable', Rule::in(['bottom-right', 'bottom-left'])],
            'widget_appearance.launcher_label' => ['nullable', 'string', 'max:60'],
            'credentials' => ['nullable', 'array'],
            'credentials.bot_token' => ['nullable', 'string', 'max:200'],
            'credentials.phone_number_id' => ['nullable', 'string', 'max:60'],
            'credentials.access_token' => ['nullable', 'string', 'max:500'],
            'credentials.app_secret' => ['nullable', 'string', 'max:200'],
            'webhook_secret' => ['nullable', 'string', 'min:16', 'max:100'],
        ];
    }

    /**
     * The tool matrix only names roles the bot knows; the allowed enabled locales must include the default one.
     *
     * @return array<int, callable>
     */
    public function after(): array
    {
        return [
            function (Validator $validator): void {
                $matrix = (array) $this->input('allowed_tools', []);
                $unknown = array_diff(array_keys($matrix), ['customer', 'supplier', 'guest']);

                if ($unknown !== []) {
                    $validator->errors()->add('allowed_tools', (string) __('portal_chatbot.errors.unknown_role'));
                }

                $enabled = (array) $this->input('enabled_locales', []);
                $default = $this->input('default_locale');

                if ($enabled !== [] && $default !== null && ! in_array($default, $enabled, true)) {
                    $validator->errors()->add('default_locale', (string) __('portal_chatbot.errors.default_locale_disabled'));
                }
            },
        ];
    }
}
