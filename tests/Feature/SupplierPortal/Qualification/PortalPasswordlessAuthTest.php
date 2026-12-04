<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Services\Auth\Totp;
use App\Services\Portal\PortalTokenService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Route;
use Modules\SupplierPortal\Mail\SupplierPortalLoginMail;
use Modules\SupplierPortal\Models\PortalLoginChallenge;
use Modules\SupplierPortal\Models\PortalSession;
use Modules\SupplierPortal\Models\SupplierPortalUser;

require_once __DIR__.'/Support/QualificationHelpers.php';

uses(RefreshDatabase::class);

const SQ_AUTH = '/api/v1/supplier-self-service/auth';

beforeEach(function (): void {
    Mail::fake();
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-03-10 09:00:00');
    $this->tenant = sqTenant();
    $this->supplier = sqSupplier($this->tenant);
    $this->owner = sqPortalUser($this->tenant, $this->supplier, 'OWNER', 'ACTIVE');
});

afterEach(fn () => app(TenantContext::class)->clear());

function sqPublic(): mixed
{
    test()->flushHeaders();

    return test();
}

function sqLoginMail(string $email): SupplierPortalLoginMail
{
    return Mail::sent(SupplierPortalLoginMail::class, static fn (SupplierPortalLoginMail $mail): bool => $mail->hasTo($email))->last();
}

/**
 * Asks for a code and verifies it: returns the data of the verification answer.
 *
 * @return array<string, mixed>
 */
function sqLogin(string $email): array
{
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $email])->assertOk();

    return sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $email, 'code' => sqLoginMail($email)->code])->assertOk()->json('data');
}

function sqSecondFactor(string $token, string $code): mixed
{
    return sqPublic()->postJson(SQ_AUTH.'/second-factor', ['second_factor_token' => $token, 'code' => $code]);
}

test('asking for a code answers the same for known and unknown addresses and mails only the known one', function (): void {
    $known = sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk()->json();
    $unknown = sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => 'nobody@nowhere.example'])->assertOk()->json();

    expect($unknown)->toBe($known)->and($known['data']['status'])->toBe('CODE_SENT_IF_ACCOUNT_EXISTS')->and($known['data']['expires_in_seconds'])->toBe(600);
    Mail::assertSent(SupplierPortalLoginMail::class, 1);

    $mail = sqLoginMail($this->owner->email);
    expect($mail->code)->toMatch('/^\d{6}$/')->and($mail->kind)->toBe('login')->and($mail->link)->toContain('?token=')
        ->and($mail->hasTo($this->owner->email))->toBeTrue();

    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => 'not-an-email'])->assertUnprocessable();
});

test('the email is matched without regard to case and spaces', function (): void {
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => strtoupper($this->owner->email)])->assertOk();

    Mail::assertSent(SupplierPortalLoginMail::class, 1);
});

test('the code logs in once, issues a hashed bearer session, activates an invited user and audits the login', function (): void {
    $invited = sqPortalUser($this->tenant, $this->supplier, 'ACCOUNTING', 'INVITED');

    $data = sqLogin($invited->email);
    $token = $data['token'];

    expect($data['status'])->toBe('AUTHENTICATED')->and($data['token_type'])->toBe('Bearer')->and($token)->toMatch('/^[0-9a-f]{64}$/')
        ->and($data['user']['email'])->toBe($invited->email)->and($data['user']['status'])->toBe('ACTIVE')->and($data['user']['org_role'])->toBe('ACCOUNTING')
        ->and($data['expires_at'])->toStartWith('2028-03-10T21:00:00');

    $invited->refresh();
    $session = PortalSession::query()->withoutGlobalScopes()->where('portal_user_id', $invited->id)->sole();
    expect($invited->status)->toBe('ACTIVE')->and($invited->last_login_at->toDateTimeString())->toBe('2028-03-10 09:00:00')->and($invited->last_login_ip)->toBe('127.0.0.1')
        ->and($session->token_hash)->toBe(hash('sha256', $token))->and($session->token_hash)->not->toBe($token)->and($session->two_factor_verified)->toBeFalse();

    // The code worked once.
    sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $invited->email, 'code' => sqLoginMail($invited->email)->code])->assertUnauthorized()->assertJsonPath('invalid_params.0.code', 'invalid_code');

    $info = sqBearer($token)->getJson(SQ_AUTH.'/session')->assertOk()->json('data');
    expect($info['auth_method'])->toBe('session')->and($info['user']['id'])->toBe((string) $invited->id)->and($info['supplier']['id'])->toBe((string) $this->supplier->id)
        ->and($info['supplier']['tenant_id'])->toBe((string) $this->tenant->id)->and($info['session']['two_factor_verified'])->toBeFalse();
});

test('the magic link logs in without the code, once', function (): void {
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    parse_str((string) parse_url(sqLoginMail($this->owner->email)->link, PHP_URL_QUERY), $query);

    expect($query['token'])->toMatch('/^[0-9a-f]{64}$/');

    $data = sqPublic()->postJson(SQ_AUTH.'/verify', ['token' => $query['token']])->assertOk()->json('data');
    expect($data['status'])->toBe('AUTHENTICATED');

    sqPublic()->postJson(SQ_AUTH.'/verify', ['token' => $query['token']])->assertUnauthorized();
    sqPublic()->postJson(SQ_AUTH.'/verify', ['token' => str_repeat('a', 64)])->assertUnauthorized();
    sqPublic()->postJson(SQ_AUTH.'/verify', [])->assertUnprocessable();
});

test('only the hashes of the code and the link are stored', function (): void {
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    $mail = sqLoginMail($this->owner->email);
    parse_str((string) parse_url($mail->link, PHP_URL_QUERY), $query);
    $challenge = PortalLoginChallenge::query()->withoutGlobalScopes()->where('portal_user_id', $this->owner->id)->sole();

    expect($challenge->purpose)->toBe('LOGIN')->and($challenge->code_hash)->toMatch('/^[0-9a-f]{64}$/')->and($challenge->code_hash)->not->toContain($mail->code)
        ->and($challenge->link_token_hash)->toBe(hash('sha256', $query['token']))->and($challenge->expires_at->toDateTimeString())->toBe('2028-03-10 09:10:00')
        ->and($challenge->max_attempts)->toBe(5)->and($challenge->attempts)->toBe(0);
});

test('wrong codes count as attempts and five of them kill the challenge, even for the right code', function (): void {
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    $right = sqLoginMail($this->owner->email)->code;
    $wrong = $right === '000000' ? '111111' : '000000';

    for ($attempt = 1; $attempt <= 5; $attempt++) {
        sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $this->owner->email, 'code' => $wrong])->assertUnauthorized()->assertJsonPath('invalid_params.0.code', 'invalid_code');
    }

    expect(PortalLoginChallenge::query()->withoutGlobalScopes()->where('portal_user_id', $this->owner->id)->sole()->attempts)->toBe(5);
    sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $this->owner->email, 'code' => $right])->assertUnauthorized();

    // A new request opens a fresh challenge.
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $this->owner->email, 'code' => sqLoginMail($this->owner->email)->code])->assertOk();
});

test('a wrong code for an unknown address fails in the same way as for a known one', function (): void {
    $known = sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $this->owner->email, 'code' => '123456'])->assertUnauthorized()->json();
    $unknown = sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => 'nobody@nowhere.example', 'code' => '123456'])->assertUnauthorized()->json();

    unset($known['instance'], $unknown['instance']);
    expect($unknown)->toBe($known);
});

test('the code and the link expire after ten minutes', function (): void {
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    $mail = sqLoginMail($this->owner->email);
    parse_str((string) parse_url($mail->link, PHP_URL_QUERY), $query);

    $this->travelTo('2028-03-10 09:10:01');

    sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $this->owner->email, 'code' => $mail->code])->assertUnauthorized();
    sqPublic()->postJson(SQ_AUTH.'/verify', ['token' => $query['token']])->assertUnauthorized();
});

test('a new code replaces the earlier one', function (): void {
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    $first = sqLoginMail($this->owner->email)->code;
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    $second = Mail::sent(SupplierPortalLoginMail::class)->last()->code;

    if ($first !== $second) {
        sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $this->owner->email, 'code' => $first])->assertUnauthorized();
    }

    sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $this->owner->email, 'code' => $second])->assertOk();
});

test('a mailbox gets at most five codes an hour, and the answer does not change', function (): void {
    $answers = [];

    for ($request = 1; $request <= 7; $request++) {
        $answers[] = sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk()->json();
    }

    expect(Mail::sent(SupplierPortalLoginMail::class))->toHaveCount(5)->and(array_unique(array_map('json_encode', $answers)))->toHaveCount(1);

    $this->travelTo('2028-03-10 10:00:01');
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    expect(Mail::sent(SupplierPortalLoginMail::class))->toHaveCount(6);
});

test('the public login endpoints are throttled', function (): void {
    foreach (['login-request', 'verify', 'second-factor'] as $name) {
        $route = Route::getRoutes()->getByName("api.v1.supplier-self-service.auth.{$name}");

        expect($route->gatherMiddleware())->toContain('throttle:10,1');
    }
});

test('a suspended user gets no code and loses the session at once; reactivating restores the login', function (): void {
    $token = sqLogin($this->owner->email)['token'];
    sqBearer($token)->getJson(SQ_AUTH.'/session')->assertOk();

    $buyer = sqMember($this->tenant, 'purchasing');
    sqAct($buyer, $this->tenant)->postJson("/api/v1/supplier-portal/portal-users/{$this->owner->id}/suspend")->assertOk()->assertJsonPath('data.status', 'SUSPENDED');

    sqBearer($token)->getJson(SQ_AUTH.'/session')->assertUnauthorized()->assertJsonPath('invalid_params.0.code', 'portal_session_invalid');
    expect(PortalSession::query()->withoutGlobalScopes()->where('portal_user_id', $this->owner->id)->whereNull('revoked_at')->count())->toBe(0);

    Mail::fake();
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    Mail::assertNothingSent();

    sqAct($buyer, $this->tenant)->postJson("/api/v1/supplier-portal/portal-users/{$this->owner->id}/reactivate")->assertOk()->assertJsonPath('data.status', 'ACTIVE');
    expect(sqLogin($this->owner->email)['status'])->toBe('AUTHENTICATED');
});

test('a user suspended after asking for a code cannot use it', function (): void {
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    $code = sqLoginMail($this->owner->email)->code;
    app(TenantContext::class)->runWithTenant($this->tenant, fn () => $this->owner->update(['status' => 'SUSPENDED']));

    sqPublic()->postJson(SQ_AUTH.'/verify', ['email' => $this->owner->email, 'code' => $code])->assertForbidden()->assertJsonPath('invalid_params.0.code', 'account_suspended');
});

test('a suspended or blacklisted supplier cannot log in or keep a session', function (): void {
    $token = sqLogin($this->owner->email)['token'];

    app(TenantContext::class)->runWithTenant($this->tenant, fn () => $this->supplier->update(['status' => 'suspended']));
    sqBearer($token)->getJson(SQ_AUTH.'/session')->assertUnauthorized();
    Mail::fake();
    sqPublic()->postJson(SQ_AUTH.'/login-request', ['email' => $this->owner->email])->assertOk();
    Mail::assertNothingSent();

    app(TenantContext::class)->runWithTenant($this->tenant, fn () => $this->supplier->update(['status' => 'active', 'qualification_status' => 'blacklisted']));
    sqBearer($token)->getJson(SQ_AUTH.'/session')->assertUnauthorized();
});

test('a session expires after twelve hours and ends at logout', function (): void {
    $first = sqLogin($this->owner->email)['token'];

    $this->travelTo('2028-03-10 20:59:00');
    sqBearer($first)->getJson(SQ_AUTH.'/session')->assertOk();
    $this->travelTo('2028-03-10 21:00:01');
    sqBearer($first)->getJson(SQ_AUTH.'/session')->assertUnauthorized();

    $second = sqLogin($this->owner->email)['token'];
    sqBearer($second)->postJson(SQ_AUTH.'/logout')->assertOk()->assertJsonPath('logged_out', true);
    sqBearer($second)->getJson(SQ_AUTH.'/session')->assertUnauthorized();
});

test('the legacy supplier token and the bearer session resolve the same supplier, the token without a portal user', function (): void {
    $contact = Contact::query()->withoutGlobalScopes()->findOrFail($this->supplier->contact_id);
    $legacy = app(TenantContext::class)->runWithTenant($this->tenant, fn () => app(PortalTokenService::class)->createToken($contact, 'supplier_portal', $this->supplier, now()->addDays(30)))['token'];
    $bearer = sqLogin($this->owner->email)['token'];

    $viaToken = spPortalToken($legacy)->getJson(SQ_AUTH.'/session')->assertOk()->json('data');
    $viaSession = sqBearer($bearer)->getJson(SQ_AUTH.'/session')->assertOk()->json('data');

    expect($viaToken['auth_method'])->toBe('token')->and($viaToken['user'])->toBeNull()->and($viaToken['session'])->toBeNull()
        ->and($viaSession['auth_method'])->toBe('session')->and($viaSession['user']['id'])->toBe((string) $this->owner->id)
        ->and($viaToken['supplier'])->toBe($viaSession['supplier']);

    spPortalToken($legacy)->getJson('/api/v1/supplier-self-service/dossier')->assertOk()->assertJsonPath('data.supplier.id', (string) $this->supplier->id);
    sqBearer($bearer)->getJson('/api/v1/supplier-self-service/dossier')->assertOk()->assertJsonPath('data.supplier.id', (string) $this->supplier->id);
});

function spPortalToken(string $token): mixed
{
    test()->flushHeaders();

    return test()->withHeader('X-Supplier-Token', $token);
}

test('missing, wrong or foreign credentials are refused with a stable code', function (): void {
    sqPublic()->getJson(SQ_AUTH.'/session')->assertUnauthorized()->assertJsonPath('invalid_params.0.code', 'portal_credentials_required');
    sqBearer(str_repeat('0', 64))->getJson(SQ_AUTH.'/session')->assertUnauthorized()->assertJsonPath('invalid_params.0.code', 'portal_session_invalid');
    spPortalToken('not-a-token')->getJson(SQ_AUTH.'/session')->assertUnauthorized()->assertJsonPath('invalid_params.0.code', 'portal_token_invalid');
});

test('the session of a supplier user sees only the records of its own supplier and company', function (): void {
    $requirement = sqRequirement($this->tenant, 'DURC');
    $mine = sqDocument($this->tenant, $this->supplier, $requirement, 'accepted', '2028-12-31', ['file_path' => 'supplier-portal/mine.pdf', 'original_name' => 'mine.pdf', 'mime_type' => 'application/pdf']);

    $otherSupplier = sqSupplier($this->tenant);
    $theirs = sqDocument($this->tenant, $otherSupplier, $requirement, 'accepted', '2028-12-31', ['file_path' => 'supplier-portal/theirs.pdf']);

    $foreign = sqTenant('Straniera');
    $foreignSupplier = sqSupplier($foreign);
    $foreignRequirement = sqRequirement($foreign, 'ISO_9001');
    $foreignDocument = sqDocument($foreign, $foreignSupplier, $foreignRequirement, 'accepted');

    $token = sqLogin($this->owner->email)['token'];
    $client = sqBearer($token);

    $rows = collect($client->getJson('/api/v1/supplier-self-service/dossier')->assertOk()->json('data.rows'));
    expect($rows->pluck('requirement.code')->all())->toBe(['DURC'])->and($rows[0]['document']['id'])->toBe((string) $mine->id);

    $client->getJson("/api/v1/supplier-self-service/dossier/documents/{$theirs->id}/file")->assertNotFound();
    $client->getJson("/api/v1/supplier-self-service/dossier/documents/{$foreignDocument->id}/file")->assertNotFound();
    $client->getJson("/api/v1/supplier-self-service/dossier/requirements/{$foreignRequirement->id}/history")->assertNotFound();
    expect($client->getJson("/api/v1/supplier-self-service/dossier/requirements/{$requirement->id}/history")->assertOk()->json('data'))->toHaveCount(1);
});

test('a TOTP second factor is set up, confirmed, asked at login and replay is refused', function (): void {
    $totp = app(Totp::class);
    $token = sqLogin($this->owner->email)['token'];

    $setup = sqBearer($token)->postJson(SQ_AUTH.'/2fa/setup', ['method' => 'totp'])->assertOk()->json('data');
    expect($setup['method'])->toBe('totp')->and($setup['secret'])->toMatch('/^[A-Z2-7]+$/')->and($setup['otpauth_uri'])->toStartWith('otpauth://totp/')->toContain($setup['secret']);

    $stored = SupplierPortalUser::query()->withoutGlobalScopes()->findOrFail($this->owner->id);
    expect($stored->two_factor_enabled)->toBeFalse()->and($stored->getRawOriginal('two_factor_pending_secret'))->not->toBe($setup['secret']);

    sqBearer($token)->postJson(SQ_AUTH.'/2fa/enable', ['method' => 'totp', 'code' => '000000'])->assertUnprocessable()->assertJsonPath('invalid_params.0.code', 'invalid_second_factor');
    sqBearer($token)->postJson(SQ_AUTH.'/2fa/enable', ['method' => 'totp', 'code' => $totp->codeAt($setup['secret'], time())])->assertOk()
        ->assertJsonPath('data.two_factor_enabled', true)->assertJsonPath('data.two_factor_method', 'totp');
    sqBearer($token)->postJson(SQ_AUTH.'/2fa/setup', ['method' => 'totp'])->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'two_factor_already_enabled');

    $stored->refresh();
    expect($stored->two_factor_secret)->toBe($setup['secret'])->and($stored->getRawOriginal('two_factor_secret'))->not->toBe($setup['secret'])->and($stored->two_factor_pending_secret)->toBeNull();

    // The first factor now returns a pending state only.
    $pending = sqLogin($this->owner->email);
    expect($pending['status'])->toBe('SECOND_FACTOR_REQUIRED')->and($pending['method'])->toBe('totp')->and($pending)->not->toHaveKey('token')->and($pending['second_factor_token'])->toMatch('/^[0-9a-f]{64}$/');

    sqSecondFactor($pending['second_factor_token'], '000000')->assertUnauthorized()->assertJsonPath('invalid_params.0.code', 'invalid_second_factor');
    // The code of the step right after the one used to enable is accepted (clock drift window) and works once.
    $next = $totp->codeAt($setup['secret'], time() + Totp::PERIOD_SECONDS);
    $done = sqSecondFactor($pending['second_factor_token'], $next)->assertOk()->json('data');
    expect($done['status'])->toBe('AUTHENTICATED')->and($done['token'])->toMatch('/^[0-9a-f]{64}$/')
        ->and(PortalSession::query()->withoutGlobalScopes()->where('token_hash', hash('sha256', $done['token']))->sole()->two_factor_verified)->toBeTrue();

    sqSecondFactor($pending['second_factor_token'], $next)->assertUnauthorized();

    $again = sqLogin($this->owner->email);
    sqSecondFactor($again['second_factor_token'], $next)->assertUnauthorized();
});

test('the pending second factor dies after five wrong codes and after ten minutes', function (): void {
    $totp = app(Totp::class);
    $token = sqLogin($this->owner->email)['token'];
    $secret = sqBearer($token)->postJson(SQ_AUTH.'/2fa/setup', ['method' => 'totp'])->json('data.secret');
    sqBearer($token)->postJson(SQ_AUTH.'/2fa/enable', ['method' => 'totp', 'code' => $totp->codeAt($secret, time())])->assertOk();

    $pending = sqLogin($this->owner->email);
    for ($attempt = 1; $attempt <= 5; $attempt++) {
        sqSecondFactor($pending['second_factor_token'], '000000')->assertUnauthorized();
    }
    sqSecondFactor($pending['second_factor_token'], $totp->codeAt($secret, time() + Totp::PERIOD_SECONDS))->assertUnauthorized();

    $second = sqLogin($this->owner->email);
    $this->travelTo('2028-03-10 09:11:00');
    sqSecondFactor($second['second_factor_token'], $totp->codeAt($secret, time() + Totp::PERIOD_SECONDS))->assertUnauthorized();
    sqSecondFactor(str_repeat('b', 64), '123456')->assertUnauthorized();
    sqPublic()->postJson(SQ_AUTH.'/second-factor', ['second_factor_token' => 'short', 'code' => 'abc'])->assertUnprocessable();
});

test('an email second factor is confirmed with a code, asked at login and turned off with a code', function (): void {
    $token = sqLogin($this->owner->email)['token'];

    sqBearer($token)->postJson(SQ_AUTH.'/2fa/setup', ['method' => 'email'])->assertOk()->assertJsonPath('data.sent', true);
    $enableMail = Mail::sent(SupplierPortalLoginMail::class, fn (SupplierPortalLoginMail $mail): bool => $mail->kind === 'enable_two_factor')->last();
    expect($enableMail->link)->toBe('');

    sqBearer($token)->postJson(SQ_AUTH.'/2fa/enable', ['method' => 'email', 'code' => $enableMail->code === '000000' ? '111111' : '000000'])->assertUnprocessable();
    sqBearer($token)->postJson(SQ_AUTH.'/2fa/enable', ['method' => 'email', 'code' => $enableMail->code])->assertOk()->assertJsonPath('data.two_factor_method', 'email');

    $pending = sqLogin($this->owner->email);
    expect($pending['status'])->toBe('SECOND_FACTOR_REQUIRED')->and($pending['method'])->toBe('email');
    $secondMail = Mail::sent(SupplierPortalLoginMail::class, fn (SupplierPortalLoginMail $mail): bool => $mail->kind === 'second_factor')->last();
    $done = sqSecondFactor($pending['second_factor_token'], $secondMail->code)->assertOk()->json('data');

    $session = $done['token'];
    sqBearer($session)->postJson(SQ_AUTH.'/2fa/disable', ['code' => '123456'])->assertUnprocessable();
    sqBearer($session)->postJson(SQ_AUTH.'/2fa/send-code')->assertOk()->assertJsonPath('sent', true);
    $disableMail = Mail::sent(SupplierPortalLoginMail::class, fn (SupplierPortalLoginMail $mail): bool => $mail->kind === 'enable_two_factor')->last();
    sqBearer($session)->postJson(SQ_AUTH.'/2fa/disable', ['code' => $disableMail->code])->assertOk()->assertJsonPath('data.two_factor_enabled', false);

    expect(sqLogin($this->owner->email)['status'])->toBe('AUTHENTICATED');
    sqBearer($session)->postJson(SQ_AUTH.'/2fa/disable', ['code' => '123456'])->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'two_factor_not_enabled');
});

test('turning the second factor on or off ends the other sessions', function (): void {
    $totp = app(Totp::class);
    $first = sqLogin($this->owner->email)['token'];
    $second = sqLogin($this->owner->email)['token'];

    $secret = sqBearer($second)->postJson(SQ_AUTH.'/2fa/setup', ['method' => 'totp'])->json('data.secret');
    sqBearer($second)->postJson(SQ_AUTH.'/2fa/enable', ['method' => 'totp', 'code' => $totp->codeAt($secret, time())])->assertOk();

    sqBearer($first)->getJson(SQ_AUTH.'/session')->assertUnauthorized();
    sqBearer($second)->getJson(SQ_AUTH.'/session')->assertOk();
});

test('the second factor endpoints need a personal session, not the legacy supplier token', function (): void {
    $contact = Contact::query()->withoutGlobalScopes()->findOrFail($this->supplier->contact_id);
    $legacy = app(TenantContext::class)->runWithTenant($this->tenant, fn () => app(PortalTokenService::class)->createToken($contact, 'supplier_portal', $this->supplier, now()->addDays(30)))['token'];

    spPortalToken($legacy)->postJson(SQ_AUTH.'/2fa/setup', ['method' => 'totp'])->assertForbidden()->assertJsonPath('invalid_params.0.code', 'portal_user_required');
    spPortalToken($legacy)->postJson(SQ_AUTH.'/logout')->assertForbidden();
    spPortalToken($legacy)->getJson('/api/v1/supplier-self-service/org/users')->assertForbidden();
});
