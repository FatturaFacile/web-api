<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Testing\TestResponse;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Application\Services\VoiceOAuthService;
use Modules\VoiceAssistants\Application\Services\VoicePinService;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const VOICE_API = '/api/v1/voice';

const VOICE_PIN = '4821';

/**
 * Two Swiss companies and an administrator of the first one signed in. The Alexa signature check is off (the platform certificate is not reachable in
 * tests) and the Voice PIN window is the default one.
 */
function voiceSetUp(object $test, string $role = 'admin'): void
{
    config(['voice_assistant.alexa.verify_signature' => false, 'voice_assistant.google.verify_secret' => false]);
    $test->tenant = Tenant::create(['name' => 'Voice Alfa', 'legal_name' => 'Voice Alfa SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Voice Beta', 'legal_name' => 'Voice Beta SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * A linked surface of a user, optionally with a Voice PIN. Returns the link and the plain voice access token of the platform.
 *
 * @param  list<string>|null  $intents
 * @return array{0: VoiceAssistantAccountLinking, 1: string}
 */
function voiceLink(Tenant $tenant, User $user, VoicePlatform $platform = VoicePlatform::AmazonAlexaSkill, ?string $pin = VOICE_PIN, ?array $intents = null, VoiceLocale $locale = VoiceLocale::ItalianItaly): array
{
    return treasuryInTenant($tenant, function () use ($tenant, $user, $platform, $pin, $intents, $locale): array {
        $linking = app(VoiceLinkingService::class)->link($user, (string) $tenant->id, $platform, $locale, [
            'display_name' => 'Test '.$platform->value,
            'device_fingerprint' => 'device-'.bin2hex(random_bytes(3)),
            'allowed_voice_intents' => $intents,
        ]);

        if ($pin !== null) {
            app(VoicePinService::class)->set($linking, $pin);
        }

        $tokens = app(VoiceOAuthService::class)->issueTokens($linking);

        return [$linking->refresh(), $tokens['access_token']];
    });
}

/**
 * An Alexa Skills Kit request body.
 *
 * @param  array<string, mixed>  $request
 * @return array<string, mixed>
 */
function voiceAlexaBody(array $request, ?string $token, string $session = 'amzn1.echo-api.session.1'): array
{
    $user = ['userId' => 'amzn1.ask.account.TEST'] + ($token !== null ? ['accessToken' => $token] : []);

    return [
        'version' => '1.0',
        'session' => ['new' => false, 'sessionId' => $session, 'user' => $user],
        'context' => ['System' => ['user' => $user, 'device' => ['deviceId' => 'amzn1.ask.device.TEST']]],
        'request' => $request + ['requestId' => 'amzn1.echo-api.request.'.bin2hex(random_bytes(4)), 'locale' => 'it-IT', 'timestamp' => now()->toIso8601String()],
    ];
}

/**
 * @param  array<string, string>  $slots
 * @return array<string, mixed>
 */
function voiceAlexaIntent(string $name, array $slots = []): array
{
    $formatted = [];

    foreach ($slots as $slot => $value) {
        $formatted[$slot] = ['name' => $slot, 'value' => $value];
    }

    return ['type' => 'IntentRequest', 'intent' => ['name' => $name, 'confirmationStatus' => 'NONE', 'slots' => $formatted]];
}

/**
 * @param  array<string, mixed>  $body
 */
function voiceAlexa(object $test, array $body): TestResponse
{
    return $test->postJson(VOICE_API.'/webhooks/alexa', $body);
}

/**
 * The plain text Alexa speaks (the card carries the same sentence).
 */
function voiceSpoken(TestResponse $response): string
{
    return (string) $response->json('response.card.content', '');
}
