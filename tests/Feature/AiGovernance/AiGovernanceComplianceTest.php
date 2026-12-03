<?php

declare(strict_types=1);

use Illuminate\Support\Facades\DB;
use Modules\AiGovernance\Application\Services\AiAuditLogger;
use Modules\AiGovernance\Application\Services\AiGatewayService;
use Modules\AiGovernance\Application\Services\HitlService;
use Modules\AiGovernance\Application\Services\OptOutService;
use Modules\AiGovernance\Application\Services\ReversiblePiiVault;
use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\AuditStatus;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\HitlStatus;
use Modules\AiGovernance\Domain\Enums\OptOutSubjectType;
use Modules\AiGovernance\Domain\Enums\RedactionMode;
use Modules\AiGovernance\Domain\Exceptions\AiDisabledException;
use Modules\AiGovernance\Domain\Exceptions\AiGovernanceRuleException;
use Modules\AiGovernance\Domain\Exceptions\AiOptOutException;
use Modules\AiGovernance\Domain\Exceptions\ImmutableAuditLogException;
use Modules\AiGovernance\Domain\Exceptions\ProviderUnavailableException;
use Modules\AiGovernance\Domain\Exceptions\SovereigntyPolicyViolationException;
use Modules\AiGovernance\Models\AiAuditLog;
use Modules\AiGovernance\Models\AiTokenLedger;
use Modules\AiGovernance\Models\TenantLlmRoutingPolicy;

require_once __DIR__.'/AiGovernanceSupport.php';

const AIG_IBAN = 'CH93 0076 2011 6238 5295 7';

beforeEach(function (): void {
    aigSetUp($this);
});

test('the gateway pseudonymises the prompt, restores the answer and keeps personal data out of the register', function (): void {
    $fake = aigFakeLlm(static fn (string $prompt): string => 'Paid to '.$prompt);
    $response = app(AiGatewayService::class)->execute(aigRequest($this, 'Pay '.AIG_IBAN.' to mario.rossi@example.ch'));

    expect($fake->requests)->toHaveCount(1)
        ->and($fake->requests[0]->prompt)->not->toContain('CH93')->not->toContain('mario.rossi')->toContain('[IBAN_1]')->toContain('[EMAIL_1]')
        ->and($response->content)->toContain(AIG_IBAN)->toContain('mario.rossi@example.ch')
        ->and($response->rehydrated)->toBeTrue()
        ->and($response->piiEntitiesDetected)->toBe(2)
        ->and($response->requiresHitl)->toBeFalse();

    $log = AiAuditLog::query()->findOrFail($response->auditLogId);
    $raw = json_encode($log->getAttributes());

    expect($raw)->not->toContain('CH93')->not->toContain('mario.rossi')
        ->and($log->pii_entity_types_summary)->toBe(['IBAN' => 1, 'EMAIL' => 1])
        ->and($log->status)->toBe(AuditStatus::COMPLETED)
        ->and($log->is_sovereign_route)->toBeTrue()
        ->and(app(ReversiblePiiVault::class)->has((string) $this->tenant->id, $response->correlationId))->toBeFalse();

    $ledger = AiTokenLedger::query()->where('audit_log_id', $log->id)->firstOrFail();

    expect($ledger->total_tokens)->toBe(150)->and($ledger->billing_period)->toBe(now()->format('Y-m'))->and(json_encode($ledger->getAttributes()))->not->toContain('CH93');
});

test('an answer is not restored for a user outside the company and the vault is destroyed anyway', function (): void {
    aigFakeLlm(static fn (string $prompt): string => $prompt);
    $stranger = treasuryActor($this, 'owner', $this->otherTenant);
    treasuryActAs($this, $this->actor);

    $response = app(AiGatewayService::class)->execute(aigRequest($this, 'IBAN '.AIG_IBAN, ['userId' => (string) $stranger->id]));

    expect($response->rehydrated)->toBeFalse()->and($response->content)->toContain('[IBAN_1]')->not->toContain('CH93')
        ->and(app(ReversiblePiiVault::class)->has((string) $this->tenant->id, $response->correlationId))->toBeFalse();
});

test('audit only mode is strict for confidential data', function (): void {
    $policy = aigPolicy($this);
    $policy->forceFill(['default_redaction_mode' => RedactionMode::AUDIT_ONLY])->save();
    $fake = aigFakeLlm();

    app(AiGatewayService::class)->execute(aigRequest($this, 'IBAN '.AIG_IBAN, ['sensitivity' => DataSensitivityClass::CONFIDENTIAL]));
    app(AiGatewayService::class)->execute(aigRequest($this, 'IBAN '.AIG_IBAN));

    expect($fake->requests[0]->prompt)->toContain('[IBAN_1]')->and($fake->requests[1]->prompt)->toContain('CH93');
});

test('accounting actions wait for a human review that unlocks the downstream mutation', function (): void {
    aigFakeLlm();
    $gateway = app(AiGatewayService::class);
    $response = $gateway->execute(aigRequest($this, 'Post the invoice', ['feature' => FeatureCode::ACCOUNTING_ASSISTANT]));

    expect($response->requiresHitl)->toBeTrue()->and($response->mayMutate())->toBeFalse()->and($response->hitlStatus)->toBe(HitlStatus::PENDING)
        ->and($gateway->isApproved((string) $this->tenant->id, $response->auditLogId))->toBeFalse()
        ->and(fn () => $gateway->assertApproved((string) $this->tenant->id, $response->auditLogId))->toThrow(AiGovernanceRuleException::class);

    $log = app(HitlService::class)->approve((string) $this->tenant->id, $response->auditLogId, (string) $this->actor->id, 'Checked against the invoice');

    expect($log->hitl_status)->toBe(HitlStatus::APPROVED)->and($log->status)->toBe(AuditStatus::HITL_APPROVED)->and($log->hitl_reviewed_by)->toBe((string) $this->actor->id)
        ->and($gateway->isApproved((string) $this->tenant->id, $response->auditLogId))->toBeTrue()
        ->and(fn () => app(HitlService::class)->reject((string) $this->tenant->id, $response->auditLogId, (string) $this->actor->id, 'too late'))->toThrow(AiGovernanceRuleException::class);
});

test('a rejection needs notes and blocks the mutation', function (): void {
    aigFakeLlm();
    $response = app(AiGatewayService::class)->execute(aigRequest($this, 'Tax filing', ['actionCategory' => ActionCategory::TAX]));
    $hitl = app(HitlService::class);

    expect(fn () => $hitl->reject((string) $this->tenant->id, $response->auditLogId, (string) $this->actor->id, ' '))->toThrow(AiGovernanceRuleException::class);

    $hitl->reject((string) $this->tenant->id, $response->auditLogId, (string) $this->actor->id, 'Wrong tax code');

    expect(app(AiGatewayService::class)->isApproved((string) $this->tenant->id, $response->auditLogId))->toBeFalse();
});

test('a policy that does not require review lets the action through', function (): void {
    aigPolicy($this)->forceFill(['require_hitl_for_hr' => false])->save();
    aigFakeLlm();

    $response = app(AiGatewayService::class)->execute(aigRequest($this, 'Staff note', ['actionCategory' => ActionCategory::HR]));

    expect($response->requiresHitl)->toBeFalse();
});

test('an opt-out of the user or of a customer blocks the request at once and is written to the register', function (): void {
    $fake = aigFakeLlm();
    $optOuts = app(OptOutService::class);
    $customer = aigContact($this);
    $gateway = app(AiGatewayService::class);

    $optOuts->optOut((string) $this->tenant->id, OptOutSubjectType::CUSTOMER, (string) $customer->id, 'Objection letter', (string) $this->actor->id);

    expect(fn () => $gateway->execute(aigRequest($this, 'Summarise', ['subjects' => [['type' => 'customer', 'id' => (string) $customer->id]]])))->toThrow(AiOptOutException::class);

    $optOuts->optOut((string) $this->tenant->id, OptOutSubjectType::USER, (string) $this->actor->id, null, (string) $this->actor->id);

    expect(fn () => $gateway->execute(aigRequest($this, 'Summarise')))->toThrow(AiOptOutException::class)
        ->and($fake->requests)->toBe([])
        ->and(AiAuditLog::query()->where('status', AuditStatus::BLOCKED_OPT_OUT->value)->count())->toBe(2);

    $active = $optOuts->status((string) $this->tenant->id, OptOutSubjectType::USER, (string) $this->actor->id);
    $optOuts->revoke((string) $this->tenant->id, (string) $active?->id, (string) $this->actor->id);

    expect($gateway->execute(aigRequest($this, 'Summarise'))->content)->toBe('ok');
});

test('an opt-out is idempotent and refuses a subject of another company', function (): void {
    $optOuts = app(OptOutService::class);
    $other = aigInTenant($this->otherTenant, fn () => aigContact($this, ['tenant_id' => $this->otherTenant->id]));
    $first = $optOuts->optOut((string) $this->tenant->id, OptOutSubjectType::USER, (string) $this->actor->id, 'a', null);
    $second = $optOuts->optOut((string) $this->tenant->id, OptOutSubjectType::USER, (string) $this->actor->id, 'b', null);

    expect($second->id)->toBe($first->id)
        ->and(fn () => $optOuts->optOut((string) $this->tenant->id, OptOutSubjectType::CUSTOMER, (string) $other->id, null, null))->toThrow(AiGovernanceRuleException::class);
});

test('a company that switched AI off is blocked', function (): void {
    aigPolicy($this)->forceFill(['is_ai_enabled' => false])->save();
    aigFakeLlm();

    expect(fn () => app(AiGatewayService::class)->execute(aigRequest($this, 'Hello')))->toThrow(AiDisabledException::class)
        ->and(AiAuditLog::query()->latest('chain_sequence')->firstOrFail()->status)->toBe(AuditStatus::BLOCKED_OPT_OUT);
});

test('restricted data fails closed when only a cloud route exists and the attempt is registered', function (): void {
    aigPolicy($this);
    TenantLlmRoutingPolicy::query()->where('data_sensitivity_class', 'restricted_hr_health_legal')->delete();
    TenantLlmRoutingPolicy::query()->create([
        'tenant_id' => $this->tenant->id, 'data_sensitivity_class' => 'restricted_hr_health_legal', 'primary_provider' => 'openai_zdr', 'model_name' => 'gpt-4o', 'region_code' => 'US',
        'is_sovereign_local' => false, 'zero_data_retention' => true, 'is_active' => true,
    ]);
    $fake = aigFakeLlm();

    expect(fn () => app(AiGatewayService::class)->execute(aigRequest($this, 'Medical certificate of the employee', ['sensitivity' => DataSensitivityClass::RESTRICTED_HR_HEALTH_LEGAL])))
        ->toThrow(SovereigntyPolicyViolationException::class)
        ->and($fake->requests)->toBe([])
        ->and(AiAuditLog::query()->where('status', AuditStatus::BLOCKED_SOVEREIGNTY_POLICY->value)->count())->toBe(1);
});

test('an HR action is classified as restricted whatever the caller declared', function (): void {
    aigPolicy($this);
    TenantLlmRoutingPolicy::query()->where('data_sensitivity_class', 'restricted_hr_health_legal')->delete();
    aigFakeLlm();

    expect(fn () => app(AiGatewayService::class)->execute(aigRequest($this, 'Dismissal letter', ['actionCategory' => ActionCategory::HR, 'sensitivity' => DataSensitivityClass::PUBLIC])))
        ->toThrow(SovereigntyPolicyViolationException::class);
});

test('a provider failure destroys the vault, is registered and creates no ledger row', function (): void {
    aigFakeLlm('x', 1, 1, true);

    expect(fn () => app(AiGatewayService::class)->execute(aigRequest($this, 'IBAN '.AIG_IBAN, ['correlationId' => 'corr-fail'])))->toThrow(ProviderUnavailableException::class)
        ->and(app(ReversiblePiiVault::class)->has((string) $this->tenant->id, 'corr-fail'))->toBeFalse()
        ->and(AiAuditLog::query()->where('status', AuditStatus::ERROR->value)->count())->toBe(1)
        ->and(AiTokenLedger::query()->count())->toBe(0);
});

test('the register is append only: no change of the content and no removal', function (): void {
    aigFakeLlm();
    $response = app(AiGatewayService::class)->execute(aigRequest($this, 'Hello'));
    $log = AiAuditLog::query()->findOrFail($response->auditLogId);

    $log->prompt_sanitized_preview = 'tampered';

    expect(fn () => $log->save())->toThrow(ImmutableAuditLogException::class)
        ->and(fn () => $log->delete())->toThrow(ImmutableAuditLogException::class);

    $ledger = AiTokenLedger::query()->firstOrFail();
    $ledger->total_tokens = 1;

    expect(fn () => $ledger->save())->toThrow(ImmutableAuditLogException::class)->and(fn () => $ledger->delete())->toThrow(ImmutableAuditLogException::class);
});

test('the hash chain links the records and detects a tampered one', function (): void {
    aigFakeLlm();
    $gateway = app(AiGatewayService::class);

    foreach (['one', 'two', 'three'] as $prompt) {
        $gateway->execute(aigRequest($this, $prompt));
    }

    $logger = app(AiAuditLogger::class);
    $logs = AiAuditLog::query()->orderBy('chain_sequence')->get();

    expect($logs->pluck('chain_sequence')->all())->toBe([1, 2, 3])
        ->and($logs[1]->previous_hash)->toBe($logs[0]->payload_hash)
        ->and($logger->verify((string) $this->tenant->id))->toBe(['valid' => true, 'checked' => 3, 'broken_at' => null]);

    DB::table('ai_audit_logs')->where('id', $logs[1]->id)->update(['prompt_sanitized_preview' => 'forged']);

    expect($logger->verify((string) $this->tenant->id))->toBe(['valid' => false, 'checked' => 2, 'broken_at' => 2]);
});

test('the review fields can be written once and are outside the hash', function (): void {
    aigFakeLlm();
    $response = app(AiGatewayService::class)->execute(aigRequest($this, 'Post it', ['feature' => FeatureCode::ACCOUNTING_ASSISTANT]));
    app(HitlService::class)->approve((string) $this->tenant->id, $response->auditLogId, (string) $this->actor->id, null);

    expect(app(AiAuditLogger::class)->verify((string) $this->tenant->id)['valid'])->toBeTrue();

    $log = AiAuditLog::query()->findOrFail($response->auditLogId);
    $log->hitl_status = HitlStatus::REJECTED;

    expect(fn () => $log->save())->toThrow(ImmutableAuditLogException::class);
});

test('the chains of two companies are independent', function (): void {
    aigFakeLlm();
    app(AiGatewayService::class)->execute(aigRequest($this, 'one'));
    $other = treasuryActor($this, 'owner', $this->otherTenant);
    treasuryActAs($this, $other, $this->otherTenant);
    app(AiGatewayService::class)->execute(aigRequest($this, 'two', ['tenantId' => (string) $this->otherTenant->id, 'userId' => (string) $other->id]));

    expect(AiAuditLog::withoutGlobalScopes()->where('tenant_id', $this->otherTenant->id)->value('chain_sequence'))->toBe(1)
        ->and(app(AiAuditLogger::class)->verify((string) $this->otherTenant->id)['checked'])->toBe(1);
});
