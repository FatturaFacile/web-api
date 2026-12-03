<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Queries;

use Modules\VoiceAssistants\Application\Services\VoiceTextRepository;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Domain\Support\VoiceIntentSlots;
use Modules\VoiceAssistants\Models\VoiceTextTemplate;

/**
 * The catalog of the intents with their localised sample utterances, and the ready-to-use manifests of the platforms: the Alexa interaction model,
 * the Siri App Intents metadata and the Google App Actions (actions.xml and shortcuts.xml with their string resources). The wording is read from the
 * database texts, so the manifests always follow the seeders.
 */
final class GetVoiceManifestAndIntentsCatalogQuery
{
    /** Alexa has no Swiss skill locales: the Swiss ones are published under the closest supported locale. */
    private const array ALEXA_SKILL_LOCALE = ['it-IT' => 'it-IT', 'it-CH' => 'it-IT', 'de-CH' => 'de-DE', 'fr-CH' => 'fr-FR', 'en-US' => 'en-US'];

    public function __construct(private readonly VoiceTextRepository $texts) {}

    /**
     * @param  list<string>|null  $platforms  alexa, siri, google (all when null)
     * @return array<string, mixed>
     */
    public function handle(?VoiceLocale $locale = null, ?array $platforms = null): array
    {
        $locales = $locale === null ? $this->manifestLocales() : [$locale];
        $wanted = $platforms ?? ['alexa', 'siri', 'google'];

        $catalog = [
            'locales' => VoiceLocale::values(),
            'intents' => $this->intents($locales),
        ];

        if (in_array('alexa', $wanted, true)) {
            $catalog['alexa'] = $this->alexa($locales);
        }

        if (in_array('siri', $wanted, true)) {
            $catalog['siri'] = $this->siri($locales);
        }

        if (in_array('google', $wanted, true)) {
            $catalog['google'] = $this->google($locales);
        }

        return $catalog;
    }

    /**
     * @return list<VoiceLocale> the four locales of the manifests (it-IT, de-CH, fr-CH, en-US); it-CH shares the Italian wording and is added when asked
     */
    private function manifestLocales(): array
    {
        return [VoiceLocale::ItalianItaly, VoiceLocale::GermanSwitzerland, VoiceLocale::FrenchSwitzerland, VoiceLocale::EnglishUnitedStates];
    }

    /**
     * @param  list<VoiceLocale>  $locales
     * @return list<array<string, mixed>>
     */
    private function intents(array $locales): array
    {
        $rows = [];

        foreach (VoiceIntent::cases() as $intent) {
            $titles = [];
            $descriptions = [];
            $utterances = [];

            foreach ($locales as $locale) {
                $titles[$locale->value] = $this->texts->text(VoiceTextTemplate::KIND_PROMPT, 'intent.'.$intent->value.'.title', $locale);
                $descriptions[$locale->value] = $this->texts->text(VoiceTextTemplate::KIND_PROMPT, 'intent.'.$intent->value.'.description', $locale);
                $utterances[$locale->value] = $this->utterances($intent, $locale);
            }

            $rows[] = [
                'name' => $intent->value,
                'alexa_name' => $intent->alexaName(),
                'category' => $intent->category()->value,
                'is_write' => $intent->isWrite(),
                'requires_pin' => $intent->isFinancial() ? 'always' : ($intent->requiresPin(VoicePlatform::AmazonAlexaSkill) ? 'shared_devices' : 'never'),
                'required_permission' => $intent->requiredPermission(),
                'slots' => VoiceIntentSlots::for($intent),
                'titles' => $titles,
                'descriptions' => $descriptions,
                'sample_utterances' => $utterances,
            ];
        }

        return $rows;
    }

    /**
     * @return list<string>
     */
    private function utterances(VoiceIntent $intent, VoiceLocale $locale): array
    {
        $all = $this->texts->all(VoiceTextTemplate::KIND_UTTERANCE, $locale);
        $prefix = $intent->value.'.';
        $keys = array_values(array_filter(array_keys($all), static fn (string $key): bool => str_starts_with($key, $prefix)));
        sort($keys, SORT_NATURAL);

        return array_map(static fn (string $key): string => $all[$key], $keys);
    }

    /**
     * @param  list<VoiceLocale>  $locales
     * @return array<string, mixed>
     */
    private function alexa(array $locales): array
    {
        $models = [];

        foreach ($locales as $locale) {
            $intents = [];

            foreach (VoiceIntent::cases() as $intent) {
                $intents[] = [
                    'name' => $intent->alexaName(),
                    'slots' => array_map(static fn (array $slot): array => ['name' => $slot['name'], 'type' => $slot['type']], VoiceIntentSlots::for($intent)),
                    'samples' => $this->utterances($intent, $locale),
                ];
            }

            foreach (['AMAZON.CancelIntent', 'AMAZON.HelpIntent', 'AMAZON.StopIntent', 'AMAZON.FallbackIntent'] as $builtIn) {
                $intents[] = ['name' => $builtIn, 'samples' => []];
            }

            $models[$locale->value] = [
                'skill_locale' => self::ALEXA_SKILL_LOCALE[$locale->value],
                'interactionModel' => ['languageModel' => [
                    'invocationName' => $this->texts->text(VoiceTextTemplate::KIND_PROMPT, 'manifest.invocation_name', $locale),
                    'intents' => $intents,
                    'types' => [
                        ['name' => VoiceIntentSlots::TYPE_ACTION, 'values' => [
                            ['id' => 'in', 'name' => ['value' => 'in', 'synonyms' => $this->synonyms('slot.action.in', $locale)]],
                            ['id' => 'out', 'name' => ['value' => 'out', 'synonyms' => $this->synonyms('slot.action.out', $locale)]],
                        ]],
                        ['name' => VoiceIntentSlots::TYPE_PICK_MODE, 'values' => [
                            ['id' => 'warehouse', 'name' => ['value' => 'warehouse', 'synonyms' => $this->synonyms('slot.mode.warehouse', $locale)]],
                            ['id' => 'production', 'name' => ['value' => 'production', 'synonyms' => $this->synonyms('slot.mode.production', $locale)]],
                        ]],
                    ],
                ]],
            ];
        }

        return ['webhook' => url('/api/v1/voice/webhooks/alexa'), 'interaction_models' => $models];
    }

    /**
     * @param  list<VoiceLocale>  $locales
     * @return array<string, mixed>
     */
    private function siri(array $locales): array
    {
        $intents = [];

        foreach (VoiceIntent::cases() as $intent) {
            $phrases = [];
            $titles = [];
            $descriptions = [];

            foreach ($locales as $locale) {
                $phrases[$locale->value] = array_map(
                    static fn (string $sample): string => preg_replace_callback('/\{(\w+)\}/', static fn (array $match): string => '\\('.'.'.$match[1].')', $sample) ?? $sample,
                    $this->utterances($intent, $locale),
                );
                $titles[$locale->value] = $this->texts->text(VoiceTextTemplate::KIND_PROMPT, 'intent.'.$intent->value.'.title', $locale);
                $descriptions[$locale->value] = $this->texts->text(VoiceTextTemplate::KIND_PROMPT, 'intent.'.$intent->value.'.description', $locale);
            }

            $intents[] = [
                'identifier' => 'Voice'.$intent->alexaName(),
                'intent' => $intent->value,
                'endpoint' => url('/api/v1/voice/intents/execute'),
                'is_discoverable' => $intent !== VoiceIntent::VerifySpokenSecurityPin,
                'authentication_policy' => $intent->isFinancial() ? 'requires_unlocked_device' : 'default',
                'parameters' => array_map(static fn (array $slot): array => ['name' => $slot['name'], 'type' => self::siriType($slot['type']), 'is_optional' => ! $slot['required']], VoiceIntentSlots::for($intent)),
                'titles' => $titles,
                'descriptions' => $descriptions,
                'app_shortcut_phrases' => $phrases,
            ];
        }

        return ['app_intents' => $intents, 'url_scheme' => 'fatturafacile://voice/intent'];
    }

    /**
     * @param  list<VoiceLocale>  $locales
     * @return array<string, mixed>
     */
    private function google(array $locales): array
    {
        $strings = [];

        foreach ($locales as $locale) {
            foreach (VoiceIntent::cases() as $intent) {
                $strings[$locale->value]['voice_'.$intent->value.'_label'] = $this->texts->text(VoiceTextTemplate::KIND_PROMPT, 'intent.'.$intent->value.'.title', $locale);
            }
        }

        $actions = '<?xml version="1.0" encoding="utf-8"?>'."\n".'<actions>'."\n";
        $shortcuts = '<?xml version="1.0" encoding="utf-8"?>'."\n".'<shortcuts xmlns:android="http://schemas.android.com/apk/res/android">'."\n";

        foreach (VoiceIntent::cases() as $intent) {
            $name = 'custom.actions.intent.VOICE_'.strtoupper($intent->value);
            $actions .= '  <action intentName="'.$name.'">'."\n";
            $actions .= '    <fulfillment urlTemplate="fatturafacile://voice/intent{?intent'.implode('', array_map(static fn (array $slot): string => ','.$slot['name'], VoiceIntentSlots::for($intent))).'}">'."\n";
            $actions .= '      <parameter-mapping intentParameter="intent" urlParameter="intent" />'."\n";

            foreach (VoiceIntentSlots::for($intent) as $slot) {
                $actions .= '      <parameter-mapping intentParameter="'.$slot['name'].'" urlParameter="'.$slot['name'].'" />'."\n";
            }

            $actions .= '    </fulfillment>'."\n".'  </action>'."\n";

            $shortcuts .= '  <capability android:name="'.$name.'">'."\n";
            $shortcuts .= '    <intent android:action="android.intent.action.VIEW" android:data="fatturafacile://voice/intent?intent='.$intent->value.'">'."\n";
            $shortcuts .= '      <parameter android:name="intent" android:key="intent" />'."\n";

            foreach (VoiceIntentSlots::for($intent) as $slot) {
                $shortcuts .= '      <parameter android:name="'.$slot['name'].'" android:key="'.$slot['name'].'" />'."\n";
            }

            $shortcuts .= '    </intent>'."\n".'  </capability>'."\n";
        }

        $actions .= '</actions>'."\n";
        $shortcuts .= '</shortcuts>'."\n";

        return [
            'webhook' => url('/api/v1/voice/webhooks/google-assistant'),
            'actions_xml' => $actions,
            'shortcuts_xml' => $shortcuts,
            'strings' => $strings,
        ];
    }

    /**
     * @return list<string>
     */
    private function synonyms(string $key, VoiceLocale $locale): array
    {
        $text = $this->texts->text(VoiceTextTemplate::KIND_PROMPT, $key, $locale);

        return array_values(array_filter(array_map('trim', explode(',', $text)), static fn (string $word): bool => $word !== ''));
    }

    private static function siriType(string $alexaType): string
    {
        return match ($alexaType) {
            VoiceIntentSlots::TYPE_NUMBER => 'Double',
            VoiceIntentSlots::TYPE_DATE => 'Date',
            default => 'String',
        };
    }
}
