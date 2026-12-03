<?php

declare(strict_types=1);

use App\Events\Auth\AccessTokenRefreshed;
use App\Services\Tenancy\TenantContext;
use Illuminate\Auth\Events\Failed;
use Illuminate\Auth\Events\Login;
use Illuminate\Auth\Events\Logout;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;
use Modules\SiemAccessLogs\Domain\ValueObjects\GeoLocation;
use Modules\SiemAccessLogs\Http\Middleware\JournalPersonalDataAccess;
use Modules\SiemAccessLogs\Infrastructure\GeoIp\GeoIpResolver;
use Modules\SiemAccessLogs\Models\ActiveUserSession;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;
use Modules\SiemAccessLogs\Models\UserAccessLog;

require_once __DIR__.'/SiemSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    siemSetUp($this, 'owner');
});

dataset('journaled requests', [
    'a read of one employee' => ['GET', 'api/v1/employees/019a0000-0000-7000-8000-000000000001', 'Employee', '019a0000-0000-7000-8000-000000000001', DataAccessAction::Read],
    'the list of contacts' => ['GET', 'api/v1/contacts', 'Contact', null, DataAccessAction::Read],
    'an update by PUT' => ['PUT', 'api/v1/employees/019a0000-0000-7000-8000-000000000001', 'Employee', '019a0000-0000-7000-8000-000000000001', DataAccessAction::Update],
    'an update by PATCH' => ['PATCH', 'api/v1/customers/019a0000-0000-7000-8000-000000000002', 'Customer', '019a0000-0000-7000-8000-000000000002', DataAccessAction::Update],
    'a deletion' => ['DELETE', 'api/v1/contacts/019a0000-0000-7000-8000-000000000003', 'Contact', '019a0000-0000-7000-8000-000000000003', DataAccessAction::Delete],
    'an export path' => ['GET', 'api/v1/employees/export', 'Employee', null, DataAccessAction::Export],
    'an export by POST' => ['POST', 'api/v1/payroll/export', 'Payroll', null, DataAccessAction::Export],
]);

it('maps a request on personal data to the entity and the action of the journal', function (string $method, string $path, string $entity, ?string $id, DataAccessAction $action): void {
    $resolved = app(JournalPersonalDataAccess::class)->resolve(Request::create('/'.$path, $method));

    expect($resolved)->toBe([$entity, $id, $action]);
})->with('journaled requests');

test('a request that is not on personal data, or a creation, is not journaled', function (): void {
    $middleware = app(JournalPersonalDataAccess::class);

    expect($middleware->resolve(Request::create('/api/v1/invoices', 'GET')))->toBeNull()
        ->and($middleware->resolve(Request::create('/api/v1/contacts', 'POST')))->toBeNull()
        ->and($middleware->resolve(Request::create('/web/contacts', 'GET')))->toBeNull();
});

test('a successful response is journaled after it is sent, with the actor, the tenant, the address and the trace', function (): void {
    app(TenantContext::class)->setTenant($this->tenant);
    $request = Request::create('/api/v1/employees/019a0000-0000-7000-8000-000000000001', 'GET', [], [], [], [
        'REMOTE_ADDR' => '203.0.113.44', 'HTTP_TRACEPARENT' => '00-abcdef0123456789abcdef0123456789-0123456789abcdef-01',
    ]);
    $request->setUserResolver(fn () => $this->actor);

    app(JournalPersonalDataAccess::class)->terminate($request, new Response('ok', 200));

    $entry = PersonalDataAccessAuditLog::query()->forTenant($this->tenant->id)->firstOrFail();

    expect($entry->actor_user_id)->toBe((string) $this->actor->id)
        ->and($entry->subject_entity_type)->toBe('Employee')
        ->and($entry->subject_entity_id)->toBe('019a0000-0000-7000-8000-000000000001')
        ->and($entry->action)->toBe(DataAccessAction::Read)
        ->and($entry->ip_address)->toBe('203.0.113.44')
        ->and($entry->trace_id)->toBe('abcdef0123456789abcdef0123456789');
});

test('a failed response, an anonymous request or a missing company leaves no journal entry', function (): void {
    $middleware = app(JournalPersonalDataAccess::class);
    app(TenantContext::class)->setTenant($this->tenant);

    $failed = Request::create('/api/v1/employees', 'GET');
    $failed->setUserResolver(fn () => $this->actor);
    $middleware->terminate($failed, new Response('no', 403));

    $anonymous = Request::create('/api/v1/employees', 'GET');
    $middleware->terminate($anonymous, new Response('ok', 200));

    app(TenantContext::class)->clear();
    $noTenant = Request::create('/api/v1/employees', 'GET');
    $noTenant->setUserResolver(fn () => $this->actor);
    $middleware->terminate($noTenant, new Response('ok', 200));

    expect(PersonalDataAccessAuditLog::query()->count())->toBe(0);
});

test('the sign-in, the failed password, the failed second factor and the sign-out of the application feed the access log', function (): void {
    event(new Login('sanctum', $this->actor, false));
    event(new Failed('sanctum', $this->actor, ['email' => $this->actor->email]));
    event(new Failed('sanctum', $this->actor, ['two_factor' => true]));
    event(new Failed('sanctum', null, ['email' => 'Stranger@Example.com']));
    event(new Logout('sanctum', $this->actor));

    $logs = UserAccessLog::query()->orderBy('occurred_at')->orderBy('chain_sequence')->get();

    expect($logs->pluck('event_type')->map->value->all())->toBe(['LoginSuccess', 'LoginFailed', 'MfaChallengeFailed', 'LoginFailed', 'Logout']);
});

test('an unknown account failure goes to the system chain with a masked e-mail and a known account to its own tenant', function (): void {
    $this->actor->forceFill(['tenant_id' => $this->tenant->id])->save();

    event(new Failed('sanctum', null, ['email' => 'Stranger@Example.com']));
    event(new Login('sanctum', $this->actor->refresh(), false));

    $system = UserAccessLog::query()->whereNull('tenant_id')->firstOrFail();
    $tenantLog = UserAccessLog::query()->where('tenant_id', $this->tenant->id)->firstOrFail();

    expect($system->email_attempted)->toBe('s***@example.com')
        ->and($system->chain_key)->toBe('global')
        ->and($tenantLog->user_id)->toBe((string) $this->actor->id)
        ->and($tenantLog->is_sysadmin_action)->toBeTrue();
});

test('a refreshed token continues the same session, keeping its family, and the refresh is journaled', function (): void {
    $session = siemSession($this->actor, $this->tenant->id);
    $family = $session->refresh_token_family_id;
    $oldId = substr($session->jwt_id_jti, 2);

    event(new AccessTokenRefreshed($this->actor, $oldId, '987654'));

    $session->refresh();

    expect($session->jwt_id_jti)->toBe('t:987654')
        ->and($session->refresh_token_family_id)->toBe($family)
        ->and(ActiveUserSession::query()->count())->toBe(1)
        ->and(UserAccessLog::query()->where('event_type', 'TokenRefreshed')->count())->toBe(1);
});

test('a failure of the audit never breaks the authentication', function (): void {
    $this->app->bind(GeoIpResolver::class, fn (): GeoIpResolver => new class implements GeoIpResolver
    {
        public function resolve(?string $ipAddress, ?Request $request = null): GeoLocation
        {
            throw new RuntimeException('geolocation database unreachable');
        }
    });

    expect(fn () => event(new Login('sanctum', $this->actor, false)))->not->toThrow(Throwable::class);
});
