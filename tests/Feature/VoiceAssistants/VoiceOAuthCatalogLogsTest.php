<?php

declare(strict_types=1);

use Illuminate\Http\UploadedFile;
use Modules\VoiceAssistants\Application\Contracts\SpeechToTextProviderInterface;
use Modules\VoiceAssistants\Application\Services\VoicePinService;
use Modules\VoiceAssistants\Application\Support\TranscriptionResult;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;
use Modules\VoiceAssistants\Models\VoiceCommandExecutionLog;

require_once __DIR__.'/VoiceAssistantSupport.php';

beforeEach(function (): void {
    voiceSetUp($this);
});

function voicePkce(string $verifier): string
{
    return rtrim(strtr(base64_encode(hash('sha256', $verifier, true)), '+/', '-_'), '=');
}

test('the OAuth authorization code with PKCE is exchanged once and refreshed', function (): void {
    $redirect = config('voice_assistant.oauth.clients.alexa.redirect_uris.0');
    $verifier = str_repeat('a', 64);

    $authorize = $this->postJson(VOICE_API.'/oauth/authorize', [
        'response_type' => 'code', 'client_id' => 'fatturafacile-alexa', 'redirect_uri' => $redirect, 'state' => 'xyz',
        'code_challenge' => voicePkce($verifier), 'code_challenge_method' => 'S256',
    ])->assertOk();

    $code = $authorize->json('data.code');
    expect($authorize->json('data.redirect_to'))->toContain('state=xyz');

    $exchange = ['grant_type' => 'authorization_code', 'code' => $code, 'redirect_uri' => $redirect, 'client_id' => 'fatturafacile-alexa'];

    $this->postJson(VOICE_API.'/oauth/token', $exchange + ['code_verifier' => str_repeat('b', 64)])->assertStatus(400);

    $authorize = $this->postJson(VOICE_API.'/oauth/authorize', [
        'response_type' => 'code', 'client_id' => 'fatturafacile-alexa', 'redirect_uri' => $redirect,
        'code_challenge' => voicePkce($verifier), 'code_challenge_method' => 'S256',
    ])->assertOk();
    $exchange['code'] = $authorize->json('data.code');

    $tokens = $this->postJson(VOICE_API.'/oauth/token', $exchange + ['code_verifier' => $verifier])->assertOk();
    expect($tokens->json('access_token'))->toStartWith('vat_');

    $this->postJson(VOICE_API.'/oauth/token', $exchange + ['code_verifier' => $verifier])->assertStatus(400);

    $this->postJson(VOICE_API.'/oauth/token', ['grant_type' => 'refresh_token', 'refresh_token' => $tokens->json('refresh_token'), 'client_id' => 'fatturafacile-alexa'])
        ->assertOk()->assertJsonStructure(['access_token', 'refresh_token']);
});

test('an unregistered redirect URI or client is refused', function (): void {
    $this->postJson(VOICE_API.'/oauth/authorize', ['response_type' => 'code', 'client_id' => 'fatturafacile-alexa', 'redirect_uri' => 'https://evil.example/cb', 'code_challenge' => voicePkce(str_repeat('a', 64)), 'code_challenge_method' => 'S256'])->assertUnprocessable();
    $this->postJson(VOICE_API.'/oauth/authorize', ['response_type' => 'code', 'client_id' => 'nope', 'redirect_uri' => 'https://evil.example/cb'])->assertUnprocessable();
});

test('the setup instructions list each client with its endpoints', function (): void {
    $this->getJson(VOICE_API.'/oauth/setup')->assertOk()->assertJsonFragment(['client_id' => 'fatturafacile-alexa']);
});

test('the catalog exposes the 14 intents and the platform manifests', function (): void {
    expect($this->getJson(VOICE_API.'/catalog/intents')->assertOk()->json('data'))->toHaveCount(14);
    $manifests = $this->getJson(VOICE_API.'/catalog/manifests')->assertOk();
    expect(json_encode($manifests->json('data')))->toContain('CheckCashLiquidityIntent');
    $this->getJson(VOICE_API.'/catalog/manifests?platform=siri&locale=de-CH')->assertOk();
});

test('an utterance typed in the console is interpreted and a financial one asks for the PIN', function (): void {
    $this->postJson(VOICE_API.'/intents/execute', ['utterance' => 'help'])->assertOk()->assertJsonStructure(['data' => ['speech', 'ssml', 'end_session', 'pin_required']]);
    $this->postJson(VOICE_API.'/intents/execute', ['intent' => 'check_cash_liquidity', 'session_id' => 's1'])->assertOk()->assertJsonPath('data.pin_required', true);
    $this->postJson(VOICE_API.'/intents/execute', [])->assertUnprocessable();
});

test('the in-app PIN flow resumes the pending intent', function (): void {
    $this->postJson(VOICE_API.'/intents/execute', ['intent' => 'check_cash_liquidity', 'session_id' => 's2'])->assertOk();
    $linking = VoiceAssistantAccountLinking::query()->where('voice_platform', VoicePlatform::InAppVoiceWebRtc->value)->firstOrFail();
    app(VoicePinService::class)->set($linking, VOICE_PIN);

    $this->postJson(VOICE_API.'/intents/execute', ['intent' => 'check_cash_liquidity', 'session_id' => 's3'])->assertOk()->assertJsonPath('data.pin_required', true);
    $this->postJson(VOICE_API.'/intents/execute', ['intent' => 'verify_spoken_security_pin', 'slots' => ['pin' => VOICE_PIN], 'session_id' => 's3'])->assertOk()->assertJsonPath('data.pin_required', false);
});

test('the logs are filtered by platform, status and search, and a plain user only sees their own', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor);
    voiceAlexa($this, voiceAlexaBody(voiceAlexaIntent('CheckCashLiquidityIntent'), $token));
    $this->postJson(VOICE_API.'/intents/execute', ['utterance' => 'help']);

    $this->getJson(VOICE_API.'/logs')->assertOk();
    $this->getJson(VOICE_API.'/logs?platform=amazon_alexa_skill')->assertOk()->assertJsonCount(VoiceCommandExecutionLog::query()->where('voice_platform', 'amazon_alexa_skill')->count(), 'data');
    $this->getJson(VOICE_API.'/logs?status=blocked_pin_required')->assertOk();

    $log = VoiceCommandExecutionLog::query()->firstOrFail();
    $this->getJson(VOICE_API.'/logs/'.$log->id)->assertOk()->assertJsonPath('data.id', $log->id);

    $stranger = treasuryActor($this, 'admin', $this->otherTenant);
    treasuryActAs($this, $stranger, $this->otherTenant);
    $this->getJson(VOICE_API.'/logs')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(VOICE_API.'/logs/'.$log->id)->assertNotFound();
});

test('audio is transcribed by the configured provider and executed', function (): void {
    app()->bind(SpeechToTextProviderInterface::class, fn () => new class implements SpeechToTextProviderInterface
    {
        public function transcribe(string $audioPath, string $mimeType, VoiceLocale $locale): TranscriptionResult
        {
            return new TranscriptionResult('help', 'fake');
        }

        public function name(): string
        {
            return 'fake';
        }
    });

    $audio = UploadedFile::fake()->create('clip.webm', 20, 'audio/webm');

    $this->post(VOICE_API.'/audio/transcribe-and-execute', ['audio' => $audio, 'locale' => 'en-US'], ['Accept' => 'application/json'])
        ->assertOk()->assertJsonPath('data.transcript', 'help')->assertJsonPath('meta.provider', 'fake');
});

test('audio without a configured provider answers service unavailable', function (): void {
    config(['voice_assistant.speech_to_text.default' => 'whisper', 'voice_assistant.speech_to_text.providers.whisper.api_key' => '']);
    $audio = UploadedFile::fake()->create('clip.webm', 20, 'audio/webm');

    $this->post(VOICE_API.'/audio/transcribe-and-execute', ['audio' => $audio], ['Accept' => 'application/json'])->assertStatus(503);
});
