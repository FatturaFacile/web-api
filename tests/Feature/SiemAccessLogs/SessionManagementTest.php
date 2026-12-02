<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\PersonalAccessToken;
use Modules\SiemAccessLogs\Application\Commands\RevokeAllTenantSessionsCommand;
use Modules\SiemAccessLogs\Application\Commands\RevokeAllTenantSessionsHandler;
use Modules\SiemAccessLogs\Application\Services\SessionRegistry;
use Modules\SiemAccessLogs\Models\ActiveUserSession;
use Modules\SiemAccessLogs\Models\UserAccessLog;

require_once __DIR__.'/SiemSupport.php';

uses(RefreshDatabase::class);

test('a member lists the own sessions and never those of the others', function (): void {
    siemSetUp($this, 'member');
    $mine = siemSession($this->actor, $this->tenant->id);
    $colleague = siemMember($this);
    siemSession($colleague, $this->tenant->id);

    $this->getJson(SIEM_API.'/me/sessions')->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.id', $mine->id)
        ->assertJsonPath('data.0.client_platform', 'Web');
});

test('a member ends one of the own sessions: the session is revoked and its Bearer token is deleted', function (): void {
    siemSetUp($this, 'member');
    $session = siemSession($this->actor, $this->tenant->id);
    $tokenId = substr($session->jwt_id_jti, 2);

    $this->deleteJson(SIEM_API.'/me/sessions/'.$session->id)->assertOk()->assertJsonPath('data.status', 'revoked');

    expect($session->refresh()->revoked_at)->not->toBeNull()
        ->and($session->revoked_by_user_id)->toBe((string) $this->actor->id)
        ->and($session->revocation_reason)->toBe(SessionRegistry::REASON_USER)
        ->and(PersonalAccessToken::find($tokenId))->toBeNull()
        ->and(UserAccessLog::query()->where('event_type', 'SessionRevoked')->forTenant($this->tenant->id)->count())->toBe(1);
});

test('ending a session also ends the other accesses of its refresh token family', function (): void {
    siemSetUp($this, 'member');
    $family = (string) Str::uuid();
    $first = siemSession($this->actor, $this->tenant->id, ['refresh_token_family_id' => $family]);
    $sibling = siemSession($this->actor, $this->tenant->id, ['refresh_token_family_id' => $family]);
    $unrelated = siemSession($this->actor, $this->tenant->id);

    $this->deleteJson(SIEM_API.'/me/sessions/'.$first->id)->assertOk();

    expect($sibling->refresh()->revoked_at)->not->toBeNull()
        ->and($unrelated->refresh()->revoked_at)->toBeNull();
});

test('a member cannot end the session of a colleague, and a foreign tenant session does not exist', function (): void {
    siemSetUp($this, 'member');
    $colleagueSession = siemSession(siemMember($this), $this->tenant->id);
    $foreign = siemSession($this->actor, $this->otherTenant->id);

    $this->deleteJson(SIEM_API.'/me/sessions/'.$colleagueSession->id)->assertForbidden();
    $this->deleteJson(SIEM_API.'/me/sessions/'.$foreign->id)->assertNotFound();

    expect($colleagueSession->refresh()->revoked_at)->toBeNull();
});

test('disconnecting all the own devices keeps the current session', function (): void {
    siemSetUp($this, 'member');
    $current = siemSession($this->actor, $this->tenant->id);
    $phone = siemSession($this->actor, $this->tenant->id, ['client_platform' => 'FlutterMobile']);
    $desktop = siemSession($this->actor, $this->tenant->id, ['client_platform' => 'WpfDesktop']);
    $colleague = siemSession(siemMember($this), $this->tenant->id);

    app(RevokeAllTenantSessionsHandler::class)->handle(
        new RevokeAllTenantSessionsCommand($this->tenant->id, (string) $this->actor->id, (string) $this->actor->id, $current->id),
    );

    expect($current->refresh()->revoked_at)->toBeNull()
        ->and($phone->refresh()->revoked_at)->not->toBeNull()
        ->and($desktop->refresh()->revoked_at)->not->toBeNull()
        ->and($colleague->refresh()->revoked_at)->toBeNull();
});

test('the revoke all endpoint of a member only touches the own devices', function (): void {
    siemSetUp($this, 'member');
    $own = siemSession($this->actor, $this->tenant->id);
    $colleague = siemSession(siemMember($this), $this->tenant->id);

    $this->postJson(SIEM_API.'/me/sessions/revoke-all', ['except_current' => false])->assertOk()->assertJsonPath('data.revoked', 1);

    expect($own->refresh()->revoked_at)->not->toBeNull()->and($colleague->refresh()->revoked_at)->toBeNull();
});

test('a tenant administrator lists every session of the company with filters, and ends any of them', function (): void {
    siemSetUp($this, 'owner');
    $member = siemMember($this);
    $web = siemSession($member, $this->tenant->id);
    $mobile = siemSession($member, $this->tenant->id, ['client_platform' => 'FlutterMobile', 'ip_address' => '198.51.100.20']);
    siemSession($this->actor, $this->otherTenant->id);

    $this->getJson(SIEM_API.'/sessions')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 2);
    $this->getJson(SIEM_API.'/sessions?client_platform=FlutterMobile')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $mobile->id);
    $this->getJson(SIEM_API.'/sessions?ip_address=198.51.100.20')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SIEM_API.'/sessions?user_id='.$member->id)->assertOk()->assertJsonCount(2, 'data');

    $this->deleteJson(SIEM_API.'/sessions/'.$web->id)->assertOk();

    expect($web->refresh()->revocation_reason)->toBe(SessionRegistry::REASON_ADMIN);
    $this->getJson(SIEM_API.'/sessions?status=revoked')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SIEM_API.'/sessions')->assertOk()->assertJsonCount(1, 'data');
});

test('an administrator disconnects every device of the company or of one user', function (): void {
    siemSetUp($this, 'owner');
    $one = siemMember($this);
    $two = siemMember($this);
    $oneSession = siemSession($one, $this->tenant->id);
    $twoSession = siemSession($two, $this->tenant->id);

    $this->postJson(SIEM_API.'/sessions/revoke-all', ['user_id' => (string) $one->id, 'except_current' => false])->assertOk()->assertJsonPath('data.revoked', 1);

    expect($oneSession->refresh()->revoked_at)->not->toBeNull()->and($twoSession->refresh()->revoked_at)->toBeNull();

    $this->postJson(SIEM_API.'/sessions/revoke-all', ['except_current' => false])->assertOk()->assertJsonPath('data.revoked', 1);

    expect($twoSession->refresh()->revoked_at)->not->toBeNull();
});

test('the session administration is closed to a plain member', function (): void {
    siemSetUp($this, 'member');
    $session = siemSession($this->actor, $this->tenant->id);

    $this->getJson(SIEM_API.'/sessions')->assertForbidden();
    $this->deleteJson(SIEM_API.'/sessions/'.$session->id)->assertForbidden();
    $this->postJson(SIEM_API.'/sessions/revoke-all')->assertForbidden();
});

test('an access that is looked up for the first time is registered with its device, and refused once revoked', function (): void {
    siemSetUp($this, 'member');
    $token = $this->actor->createToken('device');
    $this->actor->withAccessToken($token->accessToken);
    $this->actingAs($this->actor, 'sanctum');

    $response = $this->withHeaders(['User-Agent' => 'Mozilla/5.0 Chrome/130', 'X-Client-Platform' => 'web'])->getJson(SIEM_API.'/me/sessions')->assertOk();

    $registered = ActiveUserSession::query()->where('jwt_id_jti', 't:'.$token->accessToken->getKey())->first();

    expect($registered)->not->toBeNull()
        ->and($registered->user_id)->toBe((string) $this->actor->id)
        ->and($registered->tenant_id)->toBe($this->tenant->id)
        ->and($registered->client_platform->value)->toBe('Web');
    $response->assertJsonPath('data.0.is_current', true);

    $registered->forceFill(['revoked_at' => now(), 'revocation_reason' => 'admin_revoked'])->save();

    $this->getJson(SIEM_API.'/me/sessions')->assertUnauthorized()->assertJsonPath('type', 'session_revoked');
});

test('the last activity is written at most once per interval', function (): void {
    siemSetUp($this, 'member');
    config(['siem.sessions.activity_write_interval' => 60]);
    $token = $this->actor->createToken('device');
    $this->actor->withAccessToken($token->accessToken);
    $this->actingAs($this->actor, 'sanctum');
    $session = siemSession($this->actor, $this->tenant->id, ['jwt_id_jti' => 't:'.$token->accessToken->getKey(), 'last_activity_at' => now()->subHour()]);

    $this->getJson(SIEM_API.'/me/sessions')->assertOk();
    $stamped = $session->refresh()->last_activity_at;

    $this->getJson(SIEM_API.'/me/sessions')->assertOk();

    expect($stamped->isAfter(now()->subMinute()))->toBeTrue()
        ->and($session->refresh()->last_activity_at->equalTo($stamped))->toBeTrue();
});
