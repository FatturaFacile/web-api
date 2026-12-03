<?php

declare(strict_types=1);

use Illuminate\Support\Facades\DB;
use Modules\VoiceAssistants\Application\Services\VoiceAuditService;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;
use Modules\VoiceAssistants\Models\VoiceCommandExecutionLog;

require_once __DIR__.'/VoiceAssistantSupport.php';

beforeEach(function (): void {
    voiceSetUp($this);
});

test('a user links a surface and lists it without secrets', function (): void {
    $created = $this->postJson(VOICE_API.'/linkings', ['voice_platform' => 'apple_siri_app_shortcuts', 'locale' => 'de-CH', 'display_name' => 'iPhone'])->assertCreated();

    $id = $created->json('data.id');
    $this->getJson(VOICE_API.'/linkings')->assertOk()->assertJsonPath('data.0.id', $id)->assertJsonMissingPath('data.0.voice_pin_hash')->assertJsonMissingPath('data.0.access_token_hash');
    $this->getJson(VOICE_API.'/linkings/'.$id)->assertOk()->assertJsonPath('data.has_pin', false)->assertJsonPath('data.locale', 'de-CH');
});

test('the same user on the same device keeps a single linking', function (): void {
    $body = ['voice_platform' => 'apple_siri_app_shortcuts', 'locale' => 'it-CH', 'device_fingerprint' => 'phone-1'];
    $this->postJson(VOICE_API.'/linkings', $body)->assertCreated();
    $this->postJson(VOICE_API.'/linkings', $body)->assertSuccessful();

    expect(VoiceAssistantAccountLinking::query()->count())->toBe(1);
});

test('the PIN is set, hashed, reset and audited', function (): void {
    [$linking] = voiceLink($this->tenant, $this->actor, pin: null);

    $this->putJson(VOICE_API."/linkings/{$linking->id}/pin", ['pin' => '123456', 'pin_confirmation' => '123456'])->assertOk()->assertJsonPath('data.has_pin', true);

    $linking->refresh();
    expect($linking->voice_pin_hash)->not->toBe('123456')->and($linking->hasPin())->toBeTrue();

    $this->deleteJson(VOICE_API."/linkings/{$linking->id}/pin")->assertOk()->assertJsonPath('data.has_pin', false);

    $actions = DB::table('audit_logs')->pluck('action')->all();
    expect($actions)->toContain(VoiceAuditService::PIN_SET)->toContain(VoiceAuditService::PIN_RESET);
});

test('a malformed PIN or a mismatching confirmation is rejected', function (): void {
    [$linking] = voiceLink($this->tenant, $this->actor, pin: null);

    foreach ([['pin' => '12', 'pin_confirmation' => '12'], ['pin' => '1234567', 'pin_confirmation' => '1234567'], ['pin' => 'abcd', 'pin_confirmation' => 'abcd'], ['pin' => '1234', 'pin_confirmation' => '4321']] as $body) {
        $this->putJson(VOICE_API."/linkings/{$linking->id}/pin", $body)->assertUnprocessable();
    }
});

test('the allowed commands are updated and revoking disables the linking', function (): void {
    [$linking] = voiceLink($this->tenant, $this->actor);

    $this->patchJson(VOICE_API."/linkings/{$linking->id}", ['allowed_voice_intents' => ['check_cash_liquidity']])->assertOk()->assertJsonPath('data.allowed_voice_intents', ['check_cash_liquidity']);
    $this->patchJson(VOICE_API."/linkings/{$linking->id}", ['allowed_voice_intents' => ['no_such_intent']])->assertUnprocessable();

    $this->deleteJson(VOICE_API."/linkings/{$linking->id}")->assertOk();
    expect($linking->refresh()->is_active)->toBeFalse()->and($linking->revoked_at)->not->toBeNull();
});

test('another company cannot see or change a linking', function (): void {
    $stranger = treasuryActor($this, 'admin', $this->otherTenant);
    [$foreign] = voiceLink($this->otherTenant, $stranger);
    treasuryActAs($this, $this->actor, $this->tenant);

    $this->getJson(VOICE_API.'/linkings/'.$foreign->id)->assertNotFound();
    $this->deleteJson(VOICE_API.'/linkings/'.$foreign->id)->assertNotFound();
    $this->getJson(VOICE_API.'/linkings')->assertOk()->assertJsonCount(0, 'data');
});

test('the pairing code is redeemed once and yields a device token', function (): void {
    $code = $this->postJson(VOICE_API.'/linkings/pairing-code', ['voice_platform' => 'apple_siri_app_shortcuts', 'locale' => 'it-CH'])->assertOk()->json('data.code');

    $redeemed = $this->postJson(VOICE_API.'/pairing/redeem', ['code' => $code, 'device_id' => 'iphone-7', 'device_name' => 'iPhone'])->assertOk();
    expect((string) $redeemed->json('data.access_token'))->toStartWith('vat_');

    $this->postJson(VOICE_API.'/pairing/redeem', ['code' => $code, 'device_id' => 'iphone-7'])->assertStatus(400);
});

test('the voice token opens the device endpoint but never the rest of the API', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor, VoicePlatform::InAppVoiceWebRtc);

    $this->withToken($token)->postJson(VOICE_API.'/device/intents/execute', ['utterance' => 'aiuto'])->assertOk();
    $this->withToken($token)->getJson('/api/v1/voice/linkings')->assertUnauthorized();
    $this->postJson(VOICE_API.'/device/intents/execute', ['utterance' => 'aiuto'])->assertUnauthorized();
});

test('the execution log is immutable', function (): void {
    [, $token] = voiceLink($this->tenant, $this->actor);
    voiceAlexa($this, voiceAlexaBody(['type' => 'LaunchRequest'], $token));

    $log = VoiceCommandExecutionLog::query()->firstOrFail();
    expect(fn () => $log->update(['success' => false]))->toThrow(LogicException::class)
        ->and(fn () => $log->delete())->toThrow(LogicException::class);
});
