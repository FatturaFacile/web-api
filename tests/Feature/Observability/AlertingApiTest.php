<?php

declare(strict_types=1);

use App\Models\Tenant;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/OpsSupport.php';

it('is reserved to platform administrators', function (): void {
    $this->getJson(OBS_ADMIN_API.'/alert-rules')->assertUnauthorized();

    obsMember($this);

    foreach (['/alert-rules', '/incidents', '/runbooks', '/maintenance-windows', '/golden-signals', '/explorer', '/slo'] as $path) {
        $this->getJson(OBS_ADMIN_API.$path)->assertForbidden();
    }

    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody())->assertForbidden();
    $this->postJson(OBS_ADMIN_API.'/runbooks', opsRunbookBody())->assertForbidden();
    $this->postJson(OBS_ADMIN_API.'/incidents/'.Str::uuid().'/acknowledge')->assertForbidden();
});

it('creates, reads, updates and deletes an alert rule', function (): void {
    obsPlatformAdmin();

    $created = $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody())->assertCreated()->assertJsonPath('data.metric', 'http_p95_ms')->json('data');

    expect($created['channels'])->toBe([['type' => 'email', 'target' => 'oncall@example.com']])
        ->and($created['enabled'])->toBeTrue()
        ->and($created['consecutive_breaches'])->toBe(1);

    $this->getJson(OBS_ADMIN_API.'/alert-rules')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(OBS_ADMIN_API.'/alert-rules/'.$created['id'])->assertOk()->assertJsonPath('data.name', 'Latency p95');

    $this->putJson(OBS_ADMIN_API.'/alert-rules/'.$created['id'], opsRuleBody(['name' => 'Latency p95 strict', 'threshold' => 500, 'severity' => 'critical', 'enabled' => false]))
        ->assertOk()
        ->assertJsonPath('data.name', 'Latency p95 strict')
        ->assertJsonPath('data.severity', 'critical')
        ->assertJsonPath('data.enabled', false);

    $this->deleteJson(OBS_ADMIN_API.'/alert-rules/'.$created['id'])->assertOk();
    $this->getJson(OBS_ADMIN_API.'/alert-rules/'.$created['id'])->assertNotFound();
    $this->getJson(OBS_ADMIN_API.'/alert-rules')->assertJsonCount(0, 'data');
});

it('rejects invalid rules', function (): void {
    obsPlatformAdmin();

    $this->postJson(OBS_ADMIN_API.'/alert-rules', [])->assertUnprocessable()->assertJsonValidationErrors(['name', 'metric', 'operator', 'threshold', 'window_minutes', 'severity']);
    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['metric' => 'cpu_temperature']))->assertUnprocessable()->assertJsonValidationErrors(['metric']);
    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['severity' => 'fatal']))->assertUnprocessable()->assertJsonValidationErrors(['severity']);
    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['window_minutes' => 0]))->assertUnprocessable()->assertJsonValidationErrors(['window_minutes']);
    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['channels' => [['type' => 'email', 'target' => 'not-an-email']]]))->assertUnprocessable()->assertJsonValidationErrors(['channels.0.target']);
    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['runbook_id' => (string) Str::uuid()]))->assertUnprocessable()->assertJsonValidationErrors(['runbook_id']);
});

it('refuses webhook targets that could reach internal services', function (): void {
    obsPlatformAdmin();

    foreach (['http://hooks.example.com/x', 'https://localhost/x', 'https://127.0.0.1/x', 'https://10.0.0.5/x', 'https://169.254.169.254/latest', 'https://intranet/x', 'https://user:pw@hooks.example.com/x', 'https://db.internal/x'] as $target) {
        $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['channels' => [['type' => 'webhook', 'target' => $target]]]))
            ->assertUnprocessable()
            ->assertJsonValidationErrors(['channels.0.target']);
    }

    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['channels' => [['type' => 'slack', 'target' => 'https://hooks.slack.com/services/T000/B000/XXX'], ['type' => 'teams', 'target' => 'https://example.webhook.office.com/webhookb2/abc']]]))->assertCreated();
});

it('scopes a rule to a tenant for latency and error metrics, never for platform metrics', function (): void {
    obsPlatformAdmin();
    $tenant = Tenant::create(['name' => 'Scoped', 'legal_name' => 'Scoped Srl', 'country' => 'IT', 'default_currency' => 'EUR']);

    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['metric' => 'http_error_rate', 'threshold' => 5, 'tenant_id' => $tenant->id]))
        ->assertCreated()
        ->assertJsonPath('data.tenant_id', $tenant->id);

    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['metric' => 'queue_depth', 'threshold' => 100, 'tenant_id' => $tenant->id]))
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['tenant_id']);

    $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['tenant_id' => (string) Str::uuid()]))->assertUnprocessable()->assertJsonValidationErrors(['tenant_id']);
});

it('manages runbooks and detaches them from rules and incidents when deleted', function (): void {
    obsPlatformAdmin();

    $runbook = $this->postJson(OBS_ADMIN_API.'/runbooks', opsRunbookBody())->assertCreated()->json('data');

    expect($runbook['steps'])->toHaveCount(2)
        ->and($runbook['escalation'][1]['contact'])->toBe('cto@example.com')
        ->and($runbook['oncall']['rotation'])->toBe('weekly');

    $rule = $this->postJson(OBS_ADMIN_API.'/alert-rules', opsRuleBody(['runbook_id' => $runbook['id']]))->assertCreated()->json('data');
    $incident = opsIncident(['rule_id' => $rule['id'], 'runbook_id' => $runbook['id']]);

    $this->getJson(OBS_ADMIN_API.'/runbooks')->assertOk()->assertJsonPath('data.0.rule_count', 1);
    $this->putJson(OBS_ADMIN_API.'/runbooks/'.$runbook['id'], opsRunbookBody(['title' => 'API error spike v2']))->assertOk()->assertJsonPath('data.title', 'API error spike v2');

    $this->deleteJson(OBS_ADMIN_API.'/runbooks/'.$runbook['id'])->assertOk();

    expect(DB::table('observability_alert_rules')->where('id', $rule['id'])->value('runbook_id'))->toBeNull()
        ->and(DB::table('observability_alert_incidents')->where('id', $incident)->value('runbook_id'))->toBeNull();
    $this->getJson(OBS_ADMIN_API.'/runbooks/'.$runbook['id'])->assertNotFound();
});

it('validates runbooks', function (): void {
    obsPlatformAdmin();

    $this->postJson(OBS_ADMIN_API.'/runbooks', ['title' => 'No steps'])->assertUnprocessable()->assertJsonValidationErrors(['steps']);
    $this->postJson(OBS_ADMIN_API.'/runbooks', opsRunbookBody(['oncall' => ['timezone' => 'Mars/Olympus']]))->assertUnprocessable()->assertJsonValidationErrors(['oncall.timezone']);
});

it('acknowledges, resolves and filters incidents', function (): void {
    obsPlatformAdmin();
    $open = opsIncident(['title' => 'Open one']);
    $warning = opsIncident(['title' => 'Warning one', 'severity' => 'warning']);
    $resolved = opsIncident(['title' => 'Old one', 'status' => 'resolved', 'resolved_at' => now()->subHour()]);

    $this->getJson(OBS_ADMIN_API.'/incidents?status=active')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(OBS_ADMIN_API.'/incidents?status=resolved')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $resolved);
    $this->getJson(OBS_ADMIN_API.'/incidents?severity=warning')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $warning);

    $this->postJson(OBS_ADMIN_API.'/incidents/'.$open.'/acknowledge')->assertOk();
    expect(DB::table('observability_alert_incidents')->where('id', $open)->first())->status->toBe('acknowledged')->acknowledged_by->not->toBeNull();

    // An acknowledged incident cannot be acknowledged again, a resolved one cannot change at all.
    $this->postJson(OBS_ADMIN_API.'/incidents/'.$open.'/acknowledge')->assertStatus(409);
    $this->postJson(OBS_ADMIN_API.'/incidents/'.$open.'/resolve')->assertOk();
    $this->postJson(OBS_ADMIN_API.'/incidents/'.$open.'/resolve')->assertStatus(409);
    $this->postJson(OBS_ADMIN_API.'/incidents/'.Str::uuid().'/resolve')->assertStatus(409);
});

it('publishes an incident on the status page but never one that belongs to a tenant', function (): void {
    obsPlatformAdmin();
    $platform = opsIncident(['title' => 'Internal wording']);
    $tenant = opsIncident(['tenant_id' => (string) Str::uuid()]);

    $this->putJson(OBS_ADMIN_API.'/incidents/'.$platform.'/publication', ['public' => true])->assertUnprocessable()->assertJsonValidationErrors(['title']);

    $this->putJson(OBS_ADMIN_API.'/incidents/'.$platform.'/publication', ['public' => true, 'title' => 'Degraded invoicing', 'message' => 'We are investigating.'])->assertOk();
    expect(DB::table('observability_alert_incidents')->where('id', $platform)->first())->is_public->toBeTruthy()->public_title->toBe('Degraded invoicing');

    $this->putJson(OBS_ADMIN_API.'/incidents/'.$tenant.'/publication', ['public' => true, 'title' => 'x'])->assertStatus(409);
    $this->putJson(OBS_ADMIN_API.'/incidents/'.$platform.'/publication', ['public' => false])->assertOk();
    expect((bool) DB::table('observability_alert_incidents')->where('id', $platform)->value('is_public'))->toBeFalse();
});

it('resolves the open incidents of a rule that is deleted', function (): void {
    obsPlatformAdmin();
    $rule = opsRule();
    $incident = opsIncident(['rule_id' => $rule]);

    $this->deleteJson(OBS_ADMIN_API.'/alert-rules/'.$rule)->assertOk();

    expect(DB::table('observability_alert_incidents')->where('id', $incident)->value('status'))->toBe('resolved');
});

it('schedules maintenance windows', function (): void {
    obsPlatformAdmin();
    $body = ['title' => 'Database upgrade', 'message' => 'Short downtime.', 'components' => ['database'], 'starts_at' => now()->addDay()->toIso8601String(), 'ends_at' => now()->addDay()->addHour()->toIso8601String()];

    $created = $this->postJson(OBS_ADMIN_API.'/maintenance-windows', $body)->assertCreated()->json('data');
    expect($created['components'])->toBe(['database']);

    $this->postJson(OBS_ADMIN_API.'/maintenance-windows', array_merge($body, ['ends_at' => now()->subDay()->toIso8601String()]))->assertUnprocessable()->assertJsonValidationErrors(['ends_at']);
    $this->postJson(OBS_ADMIN_API.'/maintenance-windows', array_merge($body, ['components' => ['moon_base']]))->assertUnprocessable()->assertJsonValidationErrors(['components.0']);

    $this->putJson(OBS_ADMIN_API.'/maintenance-windows/'.$created['id'], array_merge($body, ['title' => 'Database upgrade v2']))->assertOk()->assertJsonPath('data.title', 'Database upgrade v2');
    $this->getJson(OBS_ADMIN_API.'/maintenance-windows')->assertOk()->assertJsonCount(1, 'data');
    $this->deleteJson(OBS_ADMIN_API.'/maintenance-windows/'.$created['id'])->assertOk();
    $this->deleteJson(OBS_ADMIN_API.'/maintenance-windows/'.$created['id'])->assertNotFound();
});
