<?php

declare(strict_types=1);

use Illuminate\Support\Str;
use Modules\AiGovernance\Application\Services\AiGatewayService;
use Modules\AiGovernance\Models\AiAuditLog;
use Modules\AiGovernance\Models\AiTokenBudget;
use Modules\AiGovernance\Models\TenantLlmRoutingPolicy;

require_once __DIR__.'/AiGovernanceSupport.php';

beforeEach(function (): void {
    aigSetUp($this);
});

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function aigRulePayload(array $overrides = []): array
{
    return array_merge(['data_sensitivity_class' => 'internal', 'primary_provider' => 'azure_openai_ch_north', 'model_name' => 'gpt-4o-mini', 'endpoint_url' => 'https://ch.example.com', 'region_code' => 'CH', 'zero_data_retention' => true, 'api_key' => 'secret-key-123'], $overrides);
}

function aigPendingLog(object $test): string
{
    aigFakeLlm();

    return app(AiGatewayService::class)->execute(aigRequest($test, 'Post the invoice', ['feature' => Modules\AiGovernance\Domain\Enums\FeatureCode::ACCOUNTING_ASSISTANT]))->auditLogId;
}

test('the policy has safe defaults and can be changed by an administrator', function (): void {
    $this->getJson(AIG_API.'/policy')->assertOk()->assertJsonPath('data.default_redaction_mode', 'strict')->assertJsonPath('data.require_hitl_for_accounting', true)->assertJsonPath('data.allowed_regions', ['CH', 'EU']);

    $this->putJson(AIG_API.'/policy', ['default_redaction_mode' => 'balanced', 'vault_ttl_seconds' => 120, 'pii_entity_rules' => ['IBAN' => ['enabled' => false], 'PER' => ['patterns' => ['/\bFF-\d{4}\b/']]]])
        ->assertOk()->assertJsonPath('data.default_redaction_mode', 'balanced')->assertJsonPath('data.vault_ttl_seconds', 120)->assertJsonPath('data.pii_entity_rules.IBAN.enabled', false);

    $this->putJson(AIG_API.'/policy', ['vault_ttl_seconds' => 5])->assertUnprocessable();
    $this->putJson(AIG_API.'/policy', ['allowed_regions' => ['MARS']])->assertUnprocessable();
    $this->putJson(AIG_API.'/policy', ['pii_entity_rules' => ['IBAN' => ['patterns' => ['not a pattern (']]]])->assertUnprocessable();
    $this->putJson(AIG_API.'/policy', ['pii_entity_rules' => ['UNKNOWN' => ['enabled' => false]]])->assertUnprocessable();
});

test('only owners, administrators and members granted a permission reach the governance', function (): void {
    foreach (['member', 'accountant', 'sales'] as $role) {
        $user = nuUserForAig($this, $role);
        treasuryActAs($this, $user);
        $this->getJson(AIG_API.'/policy')->assertForbidden();
    }

    $dpo = treasuryActor($this, 'member');
    $this->tenant->users()->updateExistingPivot($dpo->id, ['permissions' => json_encode(['ai_governance.view'])]);
    treasuryActAs($this, $dpo);

    $this->getJson(AIG_API.'/policy')->assertOk();
    $this->postJson(AIG_API.'/playground/test-redaction', ['text' => 'hello'])->assertOk();
    $this->putJson(AIG_API.'/policy', ['is_ai_enabled' => false])->assertForbidden();
    $this->getJson(AIG_API.'/opt-outs')->assertForbidden();
});

function nuUserForAig(object $test, string $role): App\Models\User
{
    $previous = $test->actor;
    $user = treasuryActor($test, $role);
    treasuryActAs($test, $previous);

    return $user;
}

test('routing rules are managed, the key is never returned and unsafe rules are refused', function (): void {
    $id = (string) $this->postJson(AIG_API.'/routing-policies', aigRulePayload())->assertCreated()->assertJsonPath('data.has_api_key', true)->assertJsonMissingPath('data.api_key')->assertJsonMissingPath('data.encrypted_api_key')->json('data.id');

    expect((string) TenantLlmRoutingPolicy::query()->findOrFail($id)->encrypted_api_key)->toBe('secret-key-123')
        ->and((string) TenantLlmRoutingPolicy::query()->findOrFail($id)->getRawOriginal('encrypted_api_key'))->not->toContain('secret-key-123');

    $this->putJson(AIG_API.'/routing-policies/'.$id, ['model_name' => 'gpt-4o', 'api_key' => ''])->assertOk()->assertJsonPath('data.model_name', 'gpt-4o')->assertJsonPath('data.has_api_key', true);
    $this->getJson(AIG_API.'/routing-policies?data_sensitivity_class=internal')->assertOk()->assertJsonFragment(['id' => $id]);
    $this->getJson(AIG_API.'/routing-policies/'.$id)->assertOk();

    $this->postJson(AIG_API.'/routing-policies', aigRulePayload(['data_sensitivity_class' => 'restricted_hr_health_legal', 'primary_provider' => 'openai_zdr', 'region_code' => 'US']))->assertUnprocessable()->assertJsonPath('title', __('ai_governance.errors.unsafe_primary_route.title'));
    $this->postJson(AIG_API.'/routing-policies', aigRulePayload(['endpoint_url' => 'http://ch.example.com']))->assertUnprocessable();
    $this->postJson(AIG_API.'/routing-policies', aigRulePayload(['endpoint_url' => 'https://169.254.169.254/latest']))->assertUnprocessable();
    $this->postJson(AIG_API.'/routing-policies', aigRulePayload(['primary_provider' => 'bogus']))->assertUnprocessable();

    aigFakeLlm('pong');
    $this->postJson(AIG_API.'/routing-policies/'.$id.'/test')->assertOk()->assertJsonPath('data.ok', true);

    $this->deleteJson(AIG_API.'/routing-policies/'.$id)->assertOk();
    $this->getJson(AIG_API.'/routing-policies/'.$id)->assertNotFound();
});

test('a company never sees or changes the rules, budgets and records of another company', function (): void {
    $foreign = aigInTenant($this->otherTenant, function (): array {
        $rule = TenantLlmRoutingPolicy::query()->create(['tenant_id' => $this->otherTenant->id, 'data_sensitivity_class' => 'internal', 'primary_provider' => 'ollama', 'model_name' => 'x', 'region_code' => 'CH', 'is_sovereign_local' => true]);
        $budget = AiTokenBudget::query()->create(['tenant_id' => $this->otherTenant->id, 'feature_code' => 'all', 'currency' => 'CHF', 'monthly_token_limit' => 10]);

        return [$rule->id, $budget->id];
    });

    $this->getJson(AIG_API.'/routing-policies/'.$foreign[0])->assertNotFound();
    $this->putJson(AIG_API.'/routing-policies/'.$foreign[0], ['model_name' => 'hacked'])->assertNotFound();
    $this->deleteJson(AIG_API.'/routing-policies/'.$foreign[0])->assertNotFound();
    $this->putJson(AIG_API.'/budgets/'.$foreign[1], ['monthly_token_limit' => 1])->assertNotFound();
    $this->deleteJson(AIG_API.'/budgets/'.$foreign[1])->assertNotFound();
    $this->postJson(AIG_API.'/routing-policies/'.$foreign[0].'/test')->assertNotFound();

    $log = aigInTenant($this->otherTenant, fn () => app(Modules\AiGovernance\Application\Services\AiAuditLogger::class)->record((string) $this->otherTenant->id, ['correlation_id' => 'c', 'feature' => Modules\AiGovernance\Domain\Enums\FeatureCode::OCR, 'class' => Modules\AiGovernance\Domain\Enums\DataSensitivityClass::PUBLIC, 'status' => Modules\AiGovernance\Domain\Enums\AuditStatus::COMPLETED]));

    $this->getJson(AIG_API.'/audit-logs/'.$log->id)->assertNotFound();
    $this->postJson(AIG_API.'/hitl/'.$log->id.'/approve')->assertNotFound();
    $this->getJson(AIG_API.'/audit-logs')->assertOk()->assertJsonMissing(['id' => $log->id]);
});

test('budgets are created with their usage, validated and removed', function (): void {
    $id = (string) $this->postJson(AIG_API.'/budgets', ['currency' => 'CHF', 'monthly_token_limit' => 5000, 'alert_threshold_percent' => 75])->assertCreated()->assertJsonPath('data.level', 'tenant')->assertJsonPath('data.usage.state', 'ok')->json('data.id');

    $this->postJson(AIG_API.'/budgets', ['currency' => 'CHF', 'feature_code' => 'ocr', 'monthly_cost_limit' => 20])->assertCreated()->assertJsonPath('data.level', 'feature');
    $this->postJson(AIG_API.'/budgets', ['currency' => 'CHF', 'user_id' => (string) $this->actor->id, 'monthly_token_limit' => 100])->assertCreated()->assertJsonPath('data.level', 'user');
    $this->postJson(AIG_API.'/budgets', ['currency' => 'CHF'])->assertUnprocessable();
    $this->postJson(AIG_API.'/budgets', ['currency' => 'USD', 'monthly_token_limit' => 1])->assertUnprocessable();
    $this->postJson(AIG_API.'/budgets', ['currency' => 'CHF', 'monthly_token_limit' => 1, 'user_id' => (string) Str::uuid()])->assertUnprocessable();
    $this->postJson(AIG_API.'/budgets', ['currency' => 'CHF', 'monthly_token_limit' => 1, 'feature_code' => 'nope'])->assertUnprocessable();

    $this->putJson(AIG_API.'/budgets/'.$id, ['monthly_token_limit' => 9000, 'hard_cap_enabled' => false])->assertOk()->assertJsonPath('data.monthly_token_limit', 9000)->assertJsonPath('data.hard_cap_enabled', false);
    $this->getJson(AIG_API.'/budgets')->assertOk()->assertJsonCount(3, 'data');
    $this->deleteJson(AIG_API.'/budgets/'.$id)->assertOk();
    $this->getJson(AIG_API.'/budgets')->assertOk()->assertJsonCount(2, 'data');

    $accountant = nuUserForAig($this, 'accountant');
    treasuryActAs($this, $accountant);
    $this->postJson(AIG_API.'/budgets', ['currency' => 'CHF', 'monthly_token_limit' => 1])->assertForbidden();
});

test('the FinOps summary reports consumption, redactions, sovereign traffic and pending reviews', function (): void {
    aigFakeLlm(static fn (string $p): string => $p, 100, 50);
    $gateway = app(AiGatewayService::class);
    $gateway->execute(aigRequest($this, 'IBAN CH93 0076 2011 6238 5295 7'));
    aigPendingLog($this);

    $this->getJson(AIG_API.'/finops/summary')->assertOk()
        ->assertJsonPath('data.billing_period', now()->format('Y-m'))->assertJsonPath('data.currency', 'CHF')
        ->assertJsonPath('data.totals.tokens', 300)->assertJsonPath('data.totals.requests', 2)
        ->assertJsonPath('data.pii_entities_redacted', 1)->assertJsonPath('data.pending_hitl', 1)
        ->assertJsonPath('data.traffic.sovereign_percent', 100)->assertJsonPath('data.by_feature.0.requests', 1)
        ->assertJsonPath('data.by_user.0.user_name', $this->actor->name);

    $this->getJson(AIG_API.'/finops/summary?period=2020-01')->assertOk()->assertJsonPath('data.totals.tokens', 0);
});

test('the register is searchable, shows redacted content, verifies and exports', function (): void {
    aigFakeLlm();
    app(AiGatewayService::class)->execute(aigRequest($this, 'IBAN CH93 0076 2011 6238 5295 7', ['correlationId' => 'corr-api-1']));
    $pending = aigPendingLog($this);

    $list = $this->getJson(AIG_API.'/audit-logs?q=corr-api')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.pii_entity_types_summary.IBAN', 1)->assertJsonPath('data.0.content_intact', true);

    expect(json_encode($list->json()))->not->toContain('CH93');

    $this->getJson(AIG_API.'/audit-logs?hitl_status=pending')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.id', $pending);
    $this->getJson(AIG_API.'/audit-logs?requires_hitl=true&feature_code=accounting_assistant')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(AIG_API.'/audit-logs/'.$pending)->assertOk()->assertJsonPath('data.status', 'pending_hitl_approval');
    $this->getJson(AIG_API.'/audit-logs/verify')->assertOk()->assertJsonPath('data.valid', true)->assertJsonPath('data.checked', 2);

    $csv = $this->get(AIG_API.'/audit-logs/export')->assertOk();

    expect($csv->headers->get('content-type'))->toContain('text/csv')->and($csv->streamedContent())->toContain('chain_sequence')->not->toContain('CH93');

    $this->getJson(AIG_API.'/audit-logs/export?format=json')->assertOk()->assertJsonPath('data.chain.valid', true)->assertJsonCount(2, 'data.rows');
});

test('a reviewer approves or rejects a pending result once', function (): void {
    $approved = aigPendingLog($this);
    $rejected = aigPendingLog($this);

    $this->postJson(AIG_API.'/hitl/'.$approved.'/approve', ['notes' => 'Checked'])->assertOk()->assertJsonPath('data.hitl_status', 'approved')->assertJsonPath('data.status', 'hitl_approved')->assertJsonPath('data.hitl_reviewed_by', (string) $this->actor->id);
    $this->postJson(AIG_API.'/hitl/'.$approved.'/reject', ['notes' => 'Changed my mind'])->assertStatus(409);
    $this->postJson(AIG_API.'/hitl/'.$rejected.'/reject', [])->assertUnprocessable();
    $this->postJson(AIG_API.'/hitl/'.$rejected.'/reject', ['notes' => 'Wrong account'])->assertOk()->assertJsonPath('data.hitl_status', 'rejected');
    $this->getJson(AIG_API.'/audit-logs/verify')->assertOk()->assertJsonPath('data.valid', true);

    $pending = aigPendingLog($this);
    $dpo = treasuryActor($this, 'member');
    $this->tenant->users()->updateExistingPivot($dpo->id, ['permissions' => json_encode(['ai_governance.view'])]);
    treasuryActAs($this, $dpo);

    $this->postJson(AIG_API.'/hitl/'.$pending.'/approve')->assertForbidden();

    $this->tenant->users()->updateExistingPivot($dpo->id, ['permissions' => json_encode(['ai_governance.review_hitl'])]);
    $this->postJson(AIG_API.'/hitl/'.$pending.'/approve')->assertOk();
});

test('opt-outs of users and customers are registered, reported and revoked', function (): void {
    $customer = aigContact($this);
    $id = (string) $this->postJson(AIG_API.'/opt-outs', ['subject_type' => 'customer', 'subject_id' => (string) $customer->id, 'reason' => 'Written objection'])->assertCreated()->assertJsonPath('data.is_active', true)->json('data.id');

    $this->postJson(AIG_API.'/opt-outs', ['subject_type' => 'customer', 'subject_id' => (string) $customer->id])->assertCreated()->assertJsonPath('data.id', $id);
    $this->postJson(AIG_API.'/opt-outs', ['subject_type' => 'customer', 'subject_id' => (string) Str::uuid()])->assertUnprocessable();
    $this->postJson(AIG_API.'/opt-outs', ['subject_type' => 'robot', 'subject_id' => (string) $customer->id])->assertUnprocessable();
    $this->getJson(AIG_API.'/opt-outs?subject_type=customer&active=true')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(AIG_API.'/opt-outs/status?subject_type=customer&subject_id='.$customer->id)->assertOk()->assertJsonPath('data.opted_out', true);

    aigFakeLlm();

    $this->deleteJson(AIG_API.'/opt-outs/'.$id)->assertOk()->assertJsonPath('data.is_active', false);
    $this->getJson(AIG_API.'/opt-outs/status?subject_type=customer&subject_id='.$customer->id)->assertOk()->assertJsonPath('data.opted_out', false);
    $this->getJson(AIG_API.'/opt-outs?active=false')->assertOk()->assertJsonPath('meta.total', 1);
});

test('every member decides on the own AI processing', function (): void {
    $member = nuUserForAig($this, 'member');
    treasuryActAs($this, $member);

    $this->getJson(AIG_API.'/me/opt-out')->assertOk()->assertJsonPath('data.opted_out', false);
    $this->putJson(AIG_API.'/me/opt-out', ['opted_out' => true, 'reason' => 'Privacy'])->assertOk()->assertJsonPath('data.opted_out', true);
    $this->getJson(AIG_API.'/opt-outs/status?subject_type=user&subject_id='.$member->id)->assertOk()->assertJsonPath('data.opted_out', true);
    $this->getJson(AIG_API.'/options')->assertOk()->assertJsonPath('data.sensitivity_classes.0', 'public');

    aigFakeLlm();

    expect(fn () => app(AiGatewayService::class)->execute(aigRequest($this, 'hello', ['userId' => (string) $member->id])))->toThrow(Modules\AiGovernance\Domain\Exceptions\AiOptOutException::class);

    $this->putJson(AIG_API.'/me/opt-out', ['opted_out' => false])->assertOk()->assertJsonPath('data.opted_out', false);
    $this->putJson(AIG_API.'/me/opt-out', [])->assertUnprocessable();
    $this->getJson(AIG_API.'/policy')->assertForbidden();
    $this->getJson(AIG_API.'/opt-outs')->assertForbidden();
});

test('the sandbox shows the redaction and the route without calling a model or writing the register', function (): void {
    $fake = aigFakeLlm();
    $text = 'Sig. Mario Rossi, IBAN CH93 0076 2011 6238 5295 7, AVS 756.9217.0769.85, CF RSSMRA85T10A562S, CHE-116.281.710 MWST, mario@example.ch';

    $response = $this->postJson(AIG_API.'/playground/test-redaction', ['text' => $text, 'data_sensitivity_class' => 'restricted_hr_health_legal', 'feature_code' => 'accounting_assistant'])->assertOk()
        ->assertJsonPath('data.original', $text)->assertJsonPath('data.requires_hitl', true)->assertJsonPath('data.routing.allowed', true)->assertJsonPath('data.routing.route.is_sovereign_local', true);

    $redacted = (string) $response->json('data.redacted');

    expect($redacted)->toContain('[PER_1]')->toContain('[IBAN_1]')->toContain('[AVS_1]')->toContain('[CF_1]')->toContain('[UID_1]')->toContain('[EMAIL_1]')->not->toContain('CH93')
        ->and(collect($response->json('data.entities'))->pluck('type')->all())->toContain('IBAN', 'AVS', 'PER')
        ->and(json_encode($response->json('data.entities')))->not->toContain('CH93')
        ->and($fake->requests)->toBe([])
        ->and(AiAuditLog::query()->count())->toBe(0);

    $this->postJson(AIG_API.'/playground/test-redaction', [])->assertUnprocessable();
    $this->postJson(AIG_API.'/playground/test-redaction', ['text' => 'x', 'data_sensitivity_class' => 'secret'])->assertUnprocessable();
});

test('the sandbox reports a blocked route when no compliant one exists', function (): void {
    aigPolicy($this);
    TenantLlmRoutingPolicy::query()->where('data_sensitivity_class', 'confidential')->delete();

    $this->postJson(AIG_API.'/playground/test-redaction', ['text' => 'hello', 'data_sensitivity_class' => 'confidential'])->assertOk()->assertJsonPath('data.routing.allowed', false)->assertJsonPath('data.routing.route', null);
});

test('a request without a token or tenant is refused', function (): void {
    $this->app['auth']->forgetGuards();
    $this->withoutHeader('X-Tenant-Id');

    $this->getJson(AIG_API.'/policy')->assertUnauthorized();
});
