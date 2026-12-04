<?php

declare(strict_types=1);

use Database\Seeders\Translations\VoiceAssistantUiFrontendTranslations;
use Illuminate\Support\Arr;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

test('every intent resolves from its value and from its Alexa name', function (): void {
    foreach (VoiceIntent::cases() as $intent) {
        expect(VoiceIntent::resolve($intent->value))->toBe($intent)
            ->and(VoiceIntent::fromAlexaName($intent->alexaName()))->toBe($intent);
    }

    expect(VoiceIntent::resolve('nonsense'))->toBeNull();
});

test('financial intents always need the PIN and business ones only on shared speakers', function (): void {
    foreach ([VoiceIntent::CheckCashLiquidity, VoiceIntent::CheckMonthlyRevenue, VoiceIntent::CheckOverdueInvoices, VoiceIntent::ExecutiveMorningBriefing] as $intent) {
        foreach (VoicePlatform::cases() as $platform) {
            expect($intent->requiresPin($platform))->toBeTrue("{$intent->value} on {$platform->value}");
        }
    }

    expect(VoiceIntent::ClockInOutAttendance->requiresPin(VoicePlatform::AmazonAlexaSkill))->toBeTrue()
        ->and(VoiceIntent::ClockInOutAttendance->requiresPin(VoicePlatform::InAppVoiceWebRtc))->toBeFalse()
        ->and(VoiceIntent::VerifySpokenSecurityPin->requiresPin(VoicePlatform::AmazonAlexaSkill))->toBeFalse();
});

test('platform language tags map to the supported locales', function (): void {
    expect(VoiceLocale::fromPlatformTag('de-DE'))->toBe(VoiceLocale::GermanSwitzerland)
        ->and(VoiceLocale::fromPlatformTag('fr-FR'))->toBe(VoiceLocale::FrenchSwitzerland)
        ->and(VoiceLocale::fromPlatformTag('en-GB'))->toBe(VoiceLocale::EnglishUnitedStates)
        ->and(VoiceLocale::fromPlatformTag('it-IT'))->toBe(VoiceLocale::ItalianItaly);
});

test('the voice UI translations are complete in the four languages and keep the frontend keys', function (): void {
    foreach (VoiceAssistantUiFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key)->and($text)->not->toContain('{{');
        }
    }

    $keys = array_keys(VoiceAssistantUiFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(VoiceAssistantUiFrontendTranslations::all($locale)))->toBe($keys);
    }

    foreach (VoiceIntent::cases() as $intent) {
        expect($keys)->toContain('VOICE.INTENT.'.strtoupper($intent->value));
    }

    foreach (VoicePlatform::cases() as $platform) {
        expect($keys)->toContain('VOICE.PLATFORM.'.strtoupper($platform->value));
    }

    foreach (VoiceLocale::cases() as $locale) {
        expect($keys)->toContain('VOICE.LOCALE.'.strtoupper(str_replace('-', '_', $locale->value)));
    }
});

test('the backend dictionaries of the four languages share the same keys', function (): void {
    $reference = array_keys(Arr::dot(require dirname(__DIR__, 3).'/lang/en/voice_assistant.php'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(Arr::dot(require dirname(__DIR__, 3)."/lang/{$locale}/voice_assistant.php")))->toBe($reference);
    }
});
