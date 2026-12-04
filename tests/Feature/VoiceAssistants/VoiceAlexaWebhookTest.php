<?php

declare(strict_types=1);

use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceCommandExecutionLog;

require_once __DIR__.'/VoiceAssistantSupport.php';

beforeEach(function (): void {
    voiceSetUp($this);
});

test('a request without an access token gets the account linking card', function (): void {
    $response = voiceAlexa($this, voiceAlexaBody(['type' => 'LaunchRequest'], null));

    $response->assertOk()->assertJsonPath('response.card.type', 'LinkAccount')->assertJsonPath('response.shouldEndSession', true);
});

test('an unknown token is treated like an unlinked account', function (): void {
    voiceAlexa($this, voiceAlexaBody(['type' => 'LaunchRequest'], 'vat_does-not-exist'))->assertOk()->assertJsonPath('response.card.type', 'LinkAccount');
});

test('launch, help and stop answer without a PIN and keep or end the session', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor);

    voiceAlexa($this, voiceAlexaBody(['type' => 'LaunchRequest'], $token))->assertOk()->assertJsonPath('response.shouldEndSession', false)->assertJsonPath('response.outputSpeech.type', 'SSML');
    voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('AMAZON.HelpIntent'), $token))->assertOk()->assertJsonPath('response.shouldEndSession', false);
    voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('AMAZON.StopIntent'), $token))->assertOk()->assertJsonPath('response.shouldEndSession', true);
});

test('an unrecognised intent falls back politely', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor);

    voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('AMAZON.FallbackIntent'), $token))->assertOk()->assertJsonPath('response.shouldEndSession', false);
});

test('a session ended request is acknowledged silently', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor);

    voiceAlexa($this, voiceAlexaBody(['type' => 'SessionEndedRequest', 'reason' => 'USER_INITIATED'], $token))->assertOk();
});

test('a financial intent on Alexa is challenged for the PIN and resumed in the same session', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor);

    $first = voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('CheckCashLiquidityIntent'), $token));
    $first->assertOk()->assertJsonPath('response.shouldEndSession', false);
    expect(voiceSpoken($first))->not->toBe('');

    $second = voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('VerifySpokenSecurityPinIntent', ['pin' => VOICE_PIN]), $token));
    $second->assertOk();

    $logs = VoiceCommandExecutionLog::query()->orderBy('created_at')->get();
    expect($logs->where('requires_pin_verification', true)->count())->toBeGreaterThanOrEqual(2)
        ->and($logs->contains(fn ($log): bool => $log->pin_verified === true))->toBeTrue();
});

test('three wrong PINs lock the PIN and the right one no longer works', function (): void {
    [$linking, $token] = voiceLink($this->tenant, $this->actor);

    voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('CheckCashLiquidityIntent'), $token))->assertOk();

    foreach (['1111', '2222', '3333'] as $wrong) {
        voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('VerifySpokenSecurityPinIntent', ['pin' => $wrong]), $token))->assertOk();
    }

    expect($linking->refresh()->isPinLocked())->toBeTrue();

    voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('VerifySpokenSecurityPinIntent', ['pin' => VOICE_PIN]), $token))->assertOk();

    expect($linking->refresh()->isPinLocked())->toBeTrue()->and($linking->isPinElevated())->toBeFalse();
});

test('a financial intent without a PIN set tells the user to set one and runs nothing', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor, VoicePlatform::AmazonAlexaSkill, null);

    voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('CheckCashLiquidityIntent'), $token))->assertOk();

    $log = VoiceCommandExecutionLog::query()->latest('created_at')->first();
    expect($log->success)->toBeFalse()->and($log->error_code)->toBe('pin_not_set');
});

test('an intent switched off on the linking is refused', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor, VoicePlatform::AmazonAlexaSkill, VOICE_PIN, ['check_item_stock_availability']);

    voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('CheckCashLiquidityIntent'), $token))->assertOk();

    expect(VoiceCommandExecutionLog::query()->latest('created_at')->first()->error_code)->toBe('intent_not_allowed');
});

test('a revoked linking stops answering', function (): void {
    [$linking, $token] = voiceLink($this->tenant, $this->actor);
    $this->deleteJson(VOICE_API.'/linkings/'.$linking->id)->assertOk();

    voiceAlexa($this, voiceAlexaBody(['type' => 'LaunchRequest'], $token))->assertOk()->assertJsonPath('response.card.type', 'LinkAccount');
});

test('a Google token is not accepted by the Alexa endpoint', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor, VoicePlatform::GoogleAssistantAction);

    voiceAlexa($this, voiceAlexaBody(['type' => 'LaunchRequest'], $token))->assertOk()->assertJsonPath('response.card.type', 'LinkAccount');
});

test('the Google webhook requires its secret when the check is on', function (): void {
    config(['voice_assistant.google.verify_secret' => true, 'voice_assistant.google.webhook_secret' => 'g-secret']);

    $this->postJson(VOICE_API.'/webhooks/google-assistant', ['handler' => ['name' => 'actions.intent.MAIN']])->assertUnauthorized();
    $this->postJson(VOICE_API.'/webhooks/google-assistant', ['handler' => ['name' => 'actions.intent.MAIN']], ['X-Voice-Webhook-Secret' => 'g-secret'])->assertOk();
});
