<?php

declare(strict_types=1);

namespace Tests\Feature\Contracts;

use App\Models\Tenant;
use App\Models\User;
use Carbon\CarbonImmutable;
use Database\Seeders\ClmClauseTemplateSeeder;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Domain\Enums\ObligationStatus;
use Modules\Contracts\Models\ClmContractObligation;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractClauseTemplate;
use Modules\Contracts\Models\ContractDeadlineEscalation;
use Modules\Contracts\Services\ClmDeadlineEscalationService;
use Modules\SubscriptionBilling\Models\Subscription;
use Modules\SubscriptionBilling\Models\SubscriptionPlan;
use Modules\SubscriptionBilling\Models\SubscriptionProduct;
use Tests\TestCase;

final class ClmContractLifecycleTest extends TestCase
{
    private Tenant $tenant;

    private User $user;

    protected function setUp(): void
    {
        parent::setUp();

        $this->seed(ClmClauseTemplateSeeder::class);

        $this->tenant = Tenant::query()->create([
            'name' => 'CLM Test Tenant',
            'legal_name' => 'CLM Test AG',
            'country' => 'CH',
            'default_currency' => 'CHF',
        ]);

        $this->user = User::query()->create([
            'name' => 'Legal Officer',
            'email' => 'clm_legal_'.Str::random(6).'@example.com',
            'password' => bcrypt(Str::random(24)),
            'locale' => 'en',
        ]);
        $this->user->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'admin']);

        Sanctum::actingAs($this->user);
        $this->withHeader('X-Tenant-Id', $this->tenant->id);
    }

    public function test_draft_from_template_computes_cancellation_date_and_art_1341_double_signature(): void
    {
        $onerousTemplate = ContractClauseTemplate::query()->where('code', 'CLM-AUTO-RENEW')->firstOrFail();

        $response = $this->postJson('/api/v1/clm/contracts', [
            'title' => 'Enterprise SaaS Agreement IT/CH',
            'counterparty_type' => 'Customer',
            'counterparty_name' => 'Acme S.r.l.',
            'category' => 'SaaSSubscription',
            'effective_date' => '2026-01-01',
            'initial_end_date' => '2026-12-31',
            'renewal_type' => 'AutoRenewEvergreen',
            'renewal_term_months' => 12,
            'termination_notice_days' => 90,
            'total_contract_value' => '24000.00',
            'currency' => 'EUR',
            'indexation_rule' => 'IT_ISTAT_FOI',
            'governing_law' => 'IT_CC',
            'clause_template_ids' => [$onerousTemplate->id],
        ]);

        $response->assertCreated();
        $data = $response->json('data');

        $this->assertSame('2026-10-02', $data['last_valid_cancellation_date']);
        $this->assertTrue($data['requires_double_signature_art_1341']);
        $this->assertSame('Draft', $data['status']);
        $this->assertCount(1, $data['clauses']);
        $this->assertCount(1, $data['versions']);
    }

    public function test_art_1341_double_signature_workflow_enforces_second_signature_before_active(): void
    {
        $onerousTemplate = ContractClauseTemplate::query()->where('code', 'CLM-LIAB-CAP')->firstOrFail();

        $draftRes = $this->postJson('/api/v1/clm/contracts', [
            'title' => 'IT MSA with Liability Cap',
            'counterparty_type' => 'Vendor',
            'counterparty_name' => 'Fornitore Alpha S.p.A.',
            'category' => 'SupplierFramework',
            'effective_date' => '2026-01-01',
            'initial_end_date' => '2026-12-31',
            'renewal_type' => 'FixedTerm',
            'termination_notice_days' => 60,
            'total_contract_value' => '50000.00',
            'currency' => 'EUR',
            'indexation_rule' => 'None',
            'governing_law' => 'IT_CC',
            'clause_template_ids' => [$onerousTemplate->id],
        ])->assertCreated();

        $contractId = $draftRes->json('data.id');
        $clauseId = $draftRes->json('data.clauses.0.id');

        $this->postJson("/api/v1/clm/contracts/{$contractId}/send-signature", [
            'signer_name' => 'Mario Rossi',
            'signer_email' => 'mario.rossi@example.com',
        ])->assertOk();

        $primaryRes = $this->postJson("/api/v1/clm/contracts/{$contractId}/signatures/primary", [
            'signer_name' => 'Mario Rossi',
        ])->assertOk();

        $this->assertSame('PrimarySigned', $primaryRes->json('data.status'));
        $this->assertSame(ContractAgreementStatus::PendingSignature, ContractAgreement::query()->findOrFail($contractId)->status);

        $doubleRes = $this->postJson("/api/v1/clm/contracts/{$contractId}/signatures/double-art-1341", [
            'acknowledged_clause_ids' => [$clauseId],
            'acknowledgment_confirmed' => true,
            'signer_name' => 'Mario Rossi',
        ])->assertOk();

        $this->assertSame('Completed', $doubleRes->json('data.status'));
        $this->assertSame(ContractAgreementStatus::Active, ContractAgreement::query()->findOrFail($contractId)->status);
    }

    public function test_renewal_indexation_propagates_to_linked_mod039_subscription_and_updates_cancellation_date(): void
    {
        $product = SubscriptionProduct::query()->create([
            'tenant_id' => $this->tenant->id,
            'code' => 'CLM-PROD-1',
            'name' => 'Enterprise Suite',
            'is_active' => true,
        ]);

        $plan = SubscriptionPlan::query()->create([
            'tenant_id' => $this->tenant->id,
            'product_id' => $product->id,
            'code' => 'CLM-PLAN-1',
            'name' => 'Annual CHF',
            'billing_frequency' => 'monthly',
            'unit_price' => '1000.00',
            'currency' => 'CHF',
            'is_active' => true,
        ]);

        $subscription = Subscription::query()->create([
            'tenant_id' => $this->tenant->id,
            'subscription_number' => 'SUB-CLM-001',
            'customer_id' => (string) Str::uuid(),
            'plan_id' => $plan->id,
            'status' => 'active',
            'currency' => 'CHF',
            'mrr' => '1000.0000',
            'arr' => '12000.0000',
        ]);

        $contract = ContractAgreement::query()->create([
            'tenant_id' => $this->tenant->id,
            'contract_number' => 'CTR-2026-0999',
            'title' => 'Swiss SaaS Agreement',
            'counterparty_type' => 'Customer',
            'counterparty_name' => 'Helvetia AG',
            'category' => 'SaaSSubscription',
            'effective_date' => '2026-01-01',
            'initial_end_date' => '2026-12-31',
            'renewal_type' => 'AutoRenewEvergreen',
            'renewal_term_months' => 12,
            'termination_notice_days' => 90,
            'last_valid_cancellation_date' => '2026-10-02',
            'total_contract_value' => '12000.0000',
            'currency' => 'CHF',
            'indexation_rule' => 'CH_LIK',
            'status' => ContractAgreementStatus::Active,
            'governing_law' => 'CH_OR',
        ]);

        $this->postJson("/api/v1/clm/contracts/{$contract->id}/links", [
            'module_code' => 'MOD_039_SUBSCRIPTION',
            'linked_entity_id' => $subscription->id,
            'sync_indexation' => true,
        ])->assertCreated();

        $renewRes = $this->postJson("/api/v1/clm/contracts/{$contract->id}/renew-index", [
            'indexation_percentage' => '5.0000',
        ])->assertOk();

        $this->assertSame('2027-12-31', $renewRes->json('data.initial_end_date'));
        $this->assertSame('2027-10-02', $renewRes->json('data.last_valid_cancellation_date'));
        $this->assertSame('12600.0000', $renewRes->json('data.total_contract_value'));

        $subscription->refresh();
        $this->assertSame('1050.0000', (string) $subscription->mrr);
        $this->assertSame('12600.0000', (string) $subscription->arr);
    }

    public function test_obligation_completion_spawns_next_rrule_occurrence_and_escalation_job_is_idempotent(): void
    {
        $today = CarbonImmutable::parse('2026-09-02');

        $contract = ContractAgreement::query()->create([
            'tenant_id' => $this->tenant->id,
            'contract_number' => 'CTR-2026-0888',
            'title' => 'Insurance & SLA Contract',
            'counterparty_type' => 'Insurer',
            'category' => 'Insurance',
            'effective_date' => '2026-01-01',
            'initial_end_date' => '2026-12-31',
            'renewal_type' => 'AutoRenewEvergreen',
            'renewal_term_months' => 12,
            'termination_notice_days' => 90,
            'last_valid_cancellation_date' => '2026-10-02',
            'total_contract_value' => '8000.0000',
            'currency' => 'CHF',
            'indexation_rule' => 'None',
            'status' => ContractAgreementStatus::Active,
            'governing_law' => 'CH_OR',
            'owner_user_id' => $this->user->id,
        ]);

        $oblRes = $this->postJson("/api/v1/clm/contracts/{$contract->id}/obligations", [
            'title' => 'Quarterly Insurance Certificate Check',
            'obligation_type' => 'InsuranceCertificateRenewal',
            'due_date' => '2026-09-10',
            'recurrence_rule' => 'FREQ=QUARTERLY;INTERVAL=1',
        ])->assertCreated();

        $oblId = $oblRes->json('data.id');

        $this->postJson("/api/v1/clm/obligations/{$oblId}/complete", [
            'completion_notes' => 'Certificate verified',
        ])->assertOk();

        $nextObl = ClmContractObligation::query()->where('parent_obligation_id', $oblId)->first();
        $this->assertNotNull($nextObl);
        $this->assertSame('2026-12-10', $nextObl->due_date->toDateString());

        ClmContractObligation::query()->create([
            'tenant_id' => $this->tenant->id,
            'contract_id' => $contract->id,
            'title' => 'Past Due Deliverable',
            'obligation_type' => 'Deliverable',
            'owner_user_id' => $this->user->id,
            'due_date' => '2026-09-01',
            'status' => ObligationStatus::Pending,
        ]);

        /** @var ClmDeadlineEscalationService $service */
        $service = app(ClmDeadlineEscalationService::class);
        $first = $service->run($this->tenant->id, $today);
        $second = $service->run($this->tenant->id, $today);

        $this->assertSame(1, $first['escalations']);
        $this->assertSame(1, $first['overdue_obligations']);
        $this->assertSame(0, $second['escalations']);
        $this->assertSame(1, ContractDeadlineEscalation::withoutGlobalScopes()->where('contract_id', $contract->id)->count());
    }
}
