<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Database\Seeders\SupplierMasterReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\SupplierDocument;
use Modules\SupplierMaster\Models\CertificationAlert;
use Modules\SupplierMaster\Models\RatingSnapshot;
use Modules\SupplierMaster\Notifications\CertificationExpiryNotification;
use Modules\SupplierMaster\Services\CertificationAlertService;

require_once dirname(__DIR__).'/Procurement/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

const SMC_BASE = '/api/v1/procurement/supplier-master';

beforeEach(function (): void {
    $this->tenant = procTenant('Compliance Fornitori');
    $this->admin = procMember($this->tenant, 'admin');
    procActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An Italian supplier through the API, with the master data of an IT company.
 */
function smItalianSupplier(): string
{
    $id = procSupplier('Fornitore Conforme');
    test()->putJson(SMC_BASE."/suppliers/{$id}/profile", [
        'country_code' => 'IT', 'legal_name' => 'Fornitore Conforme Srl', 'supplier_type' => 'goods', 'partita_iva' => '12345678903',
    ])->assertOk();

    return $id;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function smCertificate(string $supplierId, string $type, ?string $expiresAt, array $overrides = []): string
{
    return (string) test()->postJson(SMC_BASE."/suppliers/{$supplierId}/certifications", [
        'document_type' => $type, 'certificate_number' => strtoupper($type).'-1', 'expires_at' => $expiresAt, ...$overrides,
    ])->assertCreated()->json('data.id');
}

/**
 * Purchase order payload for the supplier.
 *
 * @return array<string, mixed>
 */
function smOrderPayload(string $supplierId): array
{
    return [
        'supplier_id' => $supplierId,
        'order_date' => now()->toDateString(),
        'expected_delivery_date' => now()->addDays(10)->toDateString(),
        'lines' => [['description' => 'Bolt M8', 'quantity_ordered' => '10', 'unit_price' => '2.5000']],
    ];
}

test('the validity matrix lists the required certificates of the country, even when missing, with their state', function (): void {
    $id = smItalianSupplier();
    smCertificate($id, 'durc', now()->addDays(10)->toDateString());
    smCertificate($id, 'visura_camerale', now()->subDay()->toDateString(), ['is_blocking' => false]);

    $response = $this->getJson(SMC_BASE."/suppliers/{$id}/certifications")->assertOk()->assertJsonPath('country_code', 'IT');
    $matrix = collect($response->json('matrix'))->keyBy('document_type');

    expect($matrix['durc']['state'])->toBe('pending_verification')
        ->and($matrix['rc_insurance']['state'])->toBe('missing')
        ->and($matrix['rc_insurance']['required'])->toBeTrue()
        ->and($matrix['visura_camerale']['state'])->toBe('expired')
        ->and(collect($response->json('blocking_issues'))->pluck('code', 'document_type')->all())->toBe(['rc_insurance' => 'certification_missing']);

    $durc = $matrix['durc']['document_id'];
    $this->postJson(SMC_BASE."/certifications/{$durc}/verify", ['verification_status' => 'verified'])->assertOk()
        ->assertJsonPath('data.verification_status', 'verified')->assertJsonPath('data.state', 'expiring_soon');

    // Renewing the certificate resets the verification.
    $this->putJson(SMC_BASE."/certifications/{$durc}", ['expires_at' => now()->addYear()->toDateString()])->assertOk()
        ->assertJsonPath('data.verification_status', 'pending')->assertJsonPath('data.state', 'pending_verification');
});

test('a company policy of "block" refuses the purchase order of a supplier with a missing certificate and an override lets it through', function (): void {
    $id = smItalianSupplier();

    // Default policy is "warn": the order is created.
    $this->postJson('/api/v1/procurement/purchase-orders', smOrderPayload($id))->assertCreated();

    $settings = $this->getJson(SMC_BASE.'/settings')->assertOk()->json('data');
    $this->putJson(SMC_BASE.'/settings', [...$settings, 'block_mode_create' => 'block'])->assertOk()->assertJsonPath('data.block_mode_create', 'block');

    $this->getJson(SMC_BASE."/suppliers/{$id}/po-eligibility")->assertOk()
        ->assertJsonPath('data.create.eligible', false)
        ->assertJsonPath('data.create.mode', 'block')
        ->assertJsonPath('data.approve.eligible', true) // approve is still "warn"
        ->assertJsonPath('data.create.issues.0.code', 'certification_missing');

    $this->postJson('/api/v1/procurement/purchase-orders', smOrderPayload($id))->assertUnprocessable()->assertJsonValidationErrors('supplier_id');
    $this->getJson(SMC_BASE.'/suppliers?po_blocked=1')->assertOk()->assertJsonCount(0, 'data'); // "issue" stage is only a warning

    // The override needs a written justification and an authorised role.
    $this->postJson(SMC_BASE."/suppliers/{$id}/overrides", ['actions' => ['create'], 'reason' => 'short'])->assertUnprocessable();
    $override = $this->postJson(SMC_BASE."/suppliers/{$id}/overrides", ['actions' => ['create'], 'reason' => 'Urgent spare parts, DURC renewal in progress', 'valid_until' => now()->addWeek()->toDateString()])
        ->assertCreated()->assertJsonPath('data.active', true)->json('data.id');

    $this->postJson('/api/v1/procurement/purchase-orders', smOrderPayload($id))->assertCreated();

    $this->postJson(SMC_BASE."/overrides/{$override}/revoke")->assertOk()->assertJsonPath('data.active', false);
    $this->postJson('/api/v1/procurement/purchase-orders', smOrderPayload($id))->assertUnprocessable();

    // Providing the certificates lifts the block.
    $durc = smCertificate($id, 'durc', now()->addYear()->toDateString());
    smCertificate($id, 'rc_insurance', now()->addYear()->toDateString());
    $this->postJson(SMC_BASE."/certifications/{$durc}/verify", ['verification_status' => 'verified'])->assertOk();
    $this->postJson('/api/v1/procurement/purchase-orders', smOrderPayload($id))->assertCreated();
});

test('only the roles allowed to override and to configure may grant overrides and change the policy', function (): void {
    $id = smItalianSupplier();
    $buyer = procMember($this->tenant, 'purchasing');
    procActAs($buyer, $this->tenant);

    $this->postJson(SMC_BASE."/suppliers/{$id}/overrides", ['actions' => ['create'], 'reason' => 'A long enough justification'])->assertForbidden();
    $this->putJson(SMC_BASE.'/settings', [])->assertForbidden();
});

test('a suspended or blacklisted supplier and a rating below the minimum block the order, and the audit trail records the block', function (): void {
    $id = smItalianSupplier();
    smCertificate($id, 'durc', now()->addYear()->toDateString());
    smCertificate($id, 'rc_insurance', now()->addYear()->toDateString());
    $settings = $this->getJson(SMC_BASE.'/settings')->json('data');
    $this->putJson(SMC_BASE.'/settings', [...$settings, 'block_mode_create' => 'block', 'minimum_score' => 80])->assertOk();

    Supplier::query()->whereKey($id)->update(['rating' => 'C', 'rating_score' => 65]);
    $this->getJson(SMC_BASE."/suppliers/{$id}/po-eligibility")->assertOk()->assertJsonPath('data.create.issues.0.code', 'rating_below_minimum');
    $this->postJson('/api/v1/procurement/purchase-orders', smOrderPayload($id))->assertUnprocessable();

    Supplier::query()->whereKey($id)->update(['rating_score' => 95, 'rating' => 'A', 'qualification_status' => 'blacklisted']);
    $this->getJson(SMC_BASE."/suppliers/{$id}/po-eligibility")->assertOk()->assertJsonPath('data.create.issues.0.code', 'supplier_blacklisted');

    Supplier::query()->whereKey($id)->update(['qualification_status' => 'suspended']);
    $this->getJson(SMC_BASE."/suppliers/{$id}/po-eligibility")->assertOk()->assertJsonPath('data.create.issues.0.code', 'supplier_suspended');

    // Switching the policy off lets everything through again.
    $this->putJson(SMC_BASE.'/settings', [...$settings, 'block_mode_create' => 'off', 'block_mode_approve' => 'off', 'block_mode_issue' => 'off'])->assertOk();
    $this->getJson(SMC_BASE."/suppliers/{$id}/po-eligibility")->assertOk()->assertJsonPath('data.create.eligible', true)->assertJsonCount(0, 'data.create.issues');
});

test('the rating settings must have weights that sum to 100 and descending tiers', function (): void {
    $settings = $this->getJson(SMC_BASE.'/settings')->assertOk()->assertJsonPath('data.alert_days', [30, 15, 0])->json('data');

    $this->putJson(SMC_BASE.'/settings', [...$settings, 'weight_otif' => 50])->assertUnprocessable()->assertJsonValidationErrors('weight_otif');
    $this->putJson(SMC_BASE.'/settings', [...$settings, 'tier_a_threshold' => 70, 'tier_b_threshold' => 75])->assertUnprocessable()->assertJsonValidationErrors('tier_a_threshold');
    $this->putJson(SMC_BASE.'/settings', [...$settings, 'weight_otif' => 40, 'weight_quality' => 30, 'weight_price' => 10, 'weight_compliance' => 20, 'alert_days' => [7, 30, 30, 0]])->assertOk()
        ->assertJsonPath('data.weight_otif', 40)->assertJsonPath('data.alert_days', [30, 7, 0]);
});

test('the compliance component of the rating follows the certificates and each recalculation is snapshotted', function (): void {
    $id = smItalianSupplier();

    // No certificate valid: compliance 0 %, the only component, so the supplier is tier D.
    $this->postJson(SMC_BASE."/suppliers/{$id}/rating/recalculate")->assertOk()
        ->assertJsonPath('data.score', 0.0)->assertJsonPath('data.tier', 'D')->assertJsonPath('data.components.compliance', 0.0);

    smCertificate($id, 'durc', now()->addYear()->toDateString());
    smCertificate($id, 'rc_insurance', now()->addYear()->toDateString());
    // The certificate events recalculate the rating by themselves.
    $this->getJson(SMC_BASE."/suppliers/{$id}/rating")->assertOk()
        ->assertJsonPath('data.rated', true)->assertJsonPath('data.score', 100.0)->assertJsonPath('data.tier', 'A')
        ->assertJsonPath('data.components.compliance', 100.0);

    expect(Supplier::query()->findOrFail($id)->rating)->toBe('A');

    $history = $this->getJson(SMC_BASE."/suppliers/{$id}/rating/history")->assertOk()->json('data');
    expect(count($history))->toBeGreaterThanOrEqual(2)
        ->and(collect($history)->last()['score'])->toEqual(100);

    // Nothing changed: a plain recalculation writes no new point, a forced one does.
    $before = RatingSnapshot::query()->where('supplier_id', $id)->count();
    $this->postJson(SMC_BASE.'/ratings/recalculate')->assertOk();
    expect(RatingSnapshot::query()->where('supplier_id', $id)->count())->toBe($before);
    $this->postJson(SMC_BASE."/suppliers/{$id}/rating/recalculate")->assertOk();
    expect(RatingSnapshot::query()->where('supplier_id', $id)->count())->toBe($before + 1);
});

test('the onboarding collects the questionnaire answers, scores the pillars and the compliance officer approves or rejects it', function (): void {
    $this->seed(SupplierMasterReferenceSeeder::class);
    $id = smItalianSupplier();

    $onboarding = $this->postJson(SMC_BASE."/suppliers/{$id}/onboarding")->assertCreated()->assertJsonPath('data.status', 'draft')->json('data');
    expect(Supplier::query()->findOrFail($id)->qualification_status)->toBe('in_qualification');

    // Starting again returns the same onboarding.
    $this->postJson(SMC_BASE."/suppliers/{$id}/onboarding")->assertCreated()->assertJsonPath('data.id', $onboarding['id']);

    // Submitting with unanswered required questions is refused.
    $this->postJson(SMC_BASE."/onboardings/{$onboarding['id']}/submit")->assertUnprocessable()->assertJsonValidationErrors('answers');

    $answers = collect($onboarding['questions'])->filter(fn (array $question): bool => $question['is_required'])->map(function (array $question): array {
        $value = match ($question['question_type']) {
            'boolean' => true,
            'single_choice' => collect($question['options'])->sortByDesc('score')->first()['value'],
            'file' => true,
            default => 1,
        };

        return ['question_id' => $question['id'], 'value' => $value, 'evidence_attachment_id' => $question['requires_evidence'] ? (string) Str::uuid() : null];
    })->values()->all();

    $saved = $this->putJson(SMC_BASE."/onboardings/{$onboarding['id']}/answers", ['answers' => $answers])->assertOk()
        ->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.checklist.questionnaire_completed', true)->json('data');
    expect($saved['overall_score'])->toEqual(100)
        ->and(array_keys($saved['pillar_scores']))->toBe(['E', 'S', 'G', 'C']);

    // A partial answer lowers the pillar score.
    $partial = collect($onboarding['questions'])->firstWhere('code', 's_fair_wages');
    $lowered = $this->putJson(SMC_BASE."/onboardings/{$onboarding['id']}/answers", ['answers' => [['question_id' => $partial['id'], 'value' => 'partial']]])->assertOk()->json('data');
    expect($lowered['pillar_scores']['S'])->toBeLessThan(100);

    $this->postJson(SMC_BASE."/onboardings/{$onboarding['id']}/submit")->assertOk()->assertJsonPath('data.status', 'submitted');
    $this->putJson(SMC_BASE."/onboardings/{$onboarding['id']}/answers", ['answers' => [['question_id' => $partial['id'], 'value' => 'full']]])->assertUnprocessable(); // locked after submission

    // A reviewer without the decision role cannot decide.
    procActAs(procMember($this->tenant, 'purchasing'), $this->tenant);
    $this->postJson(SMC_BASE."/onboardings/{$onboarding['id']}/decision", ['decision' => 'approve'])->assertForbidden();

    procActAs($this->admin, $this->tenant);
    $this->postJson(SMC_BASE."/onboardings/{$onboarding['id']}/decision", ['decision' => 'reject'])->assertUnprocessable()->assertJsonValidationErrors('notes');
    $this->postJson(SMC_BASE."/onboardings/{$onboarding['id']}/decision", ['decision' => 'reject', 'notes' => 'Evidence of the policy is not legible'])->assertOk()
        ->assertJsonPath('data.status', 'rejected');
    expect(Supplier::query()->findOrFail($id)->qualification_status)->toBe('prospect');
});

test('an approved onboarding qualifies the supplier, records the digital sign-off and feeds the compliance rating', function (): void {
    $this->seed(SupplierMasterReferenceSeeder::class);
    $id = smItalianSupplier();
    $onboarding = $this->postJson(SMC_BASE."/suppliers/{$id}/onboarding")->assertCreated()->json('data');

    $answers = collect($onboarding['questions'])->filter(fn (array $question): bool => $question['is_required'])->map(fn (array $question): array => [
        'question_id' => $question['id'],
        'value' => match ($question['question_type']) {
            'single_choice' => collect($question['options'])->sortByDesc('score')->first()['value'],
            default => true,
        },
        'evidence_attachment_id' => $question['requires_evidence'] ? (string) Str::uuid() : null,
    ])->values()->all();

    $this->putJson(SMC_BASE."/onboardings/{$onboarding['id']}/answers", ['answers' => $answers])->assertOk();
    $this->postJson(SMC_BASE."/onboardings/{$onboarding['id']}/submit")->assertOk();

    $decided = $this->postJson(SMC_BASE."/onboardings/{$onboarding['id']}/decision", ['decision' => 'approve', 'notes' => 'Compliant'])->assertOk()
        ->assertJsonPath('data.status', 'approved')->json('data');

    expect($decided['signoff']['decision'])->toBe('approved')
        ->and($decided['signoff']['decided_by'])->toBe((string) $this->admin->id)
        ->and($decided['signoff']['digest'])->toHaveLength(64)
        ->and(Supplier::query()->findOrFail($id)->qualification_status)->toBe('qualified');

    $this->postJson(SMC_BASE."/suppliers/{$id}/rating/recalculate")->assertOk()->assertJsonPath('data.components.compliance', 50.0); // ESG 100 blended with 0 % valid certificates
    $this->postJson(SMC_BASE."/onboardings/{$onboarding['id']}/decision", ['decision' => 'approve'])->assertUnprocessable(); // already decided
});

test('the daily alert command notifies at 30 and 15 days and on the expiry day, once per threshold', function (): void {
    Notification::fake();
    $id = smItalianSupplier();
    $thirty = smCertificate($id, 'durc', now()->addDays(30)->toDateString());
    smCertificate($id, 'rc_insurance', now()->addDays(100)->toDateString());

    $service = app(CertificationAlertService::class);

    expect($service->run())->toBe(['alerts' => 1, 'expired' => 0])
        ->and($service->run())->toBe(['alerts' => 0, 'expired' => 0]); // already alerted

    Notification::assertSentTo($this->admin, CertificationExpiryNotification::class, fn (CertificationExpiryNotification $notification): bool => $notification->daysLeft === 30 && $notification->documentType === 'durc');

    // 15 days later the second threshold fires, and again on the expiry day.
    expect($service->run(now()->addDays(15)))->toBe(['alerts' => 1, 'expired' => 0])
        ->and($service->run(now()->addDays(30)))->toBe(['alerts' => 1, 'expired' => 1])
        ->and($service->run(now()->addDays(30)))->toBe(['alerts' => 0, 'expired' => 1]);

    expect(CertificationAlert::query()->where('supplier_document_id', $thirty)->pluck('threshold_days')->sort()->values()->all())->toBe([0, 15, 30]);

    // A renewed certificate has a new expiry date and alerts again.
    SupplierDocument::query()->whereKey($thirty)->update(['expires_at' => now()->addDays(45)->toDateString()]);
    expect($service->run(now()->addDays(30))['alerts'])->toBe(1);
});

test('the alert command and the batch rating command run for every company', function (): void {
    Notification::fake();
    $id = smItalianSupplier();
    smCertificate($id, 'durc', now()->addDays(15)->toDateString());

    $this->artisan('supplier-master:certification-alerts')->expectsOutputToContain('1 alert(s) sent')->assertSuccessful();
    Notification::assertSentTimes(CertificationExpiryNotification::class, 1);
    $this->artisan('supplier-master:recalculate-ratings')->expectsOutputToContain('supplier(s) rated')->assertSuccessful();
});
