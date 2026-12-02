<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Http\UploadedFile;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Tests\Support\SelfBillingFixtures;

require_once __DIR__.'/../../../Support/self_billing_helpers.php';

beforeEach(function (): void {
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-03-15 08:00:00');
    $this->tenant = SelfBillingFixtures::tenant();
    $this->maker = SelfBillingFixtures::member($this->tenant, 'purchasing');
    $this->checker = SelfBillingFixtures::member($this->tenant, 'accountant');
    $this->supplier = SelfBillingFixtures::supplier($this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function sbAgreementPayload(Supplier $supplier, array $overrides = []): array
{
    return [
        'supplier_id' => $supplier->id,
        'fiscal_regime' => 'IT',
        'document_type' => 'TD01',
        'source_type' => 'RECEIPTS',
        'frequency' => 'MONTHLY',
        'effective_from' => '2028-01-01',
        'series_prefix' => 'AF',
        'currency' => 'EUR',
        'payment_terms_days' => 30,
        ...$overrides,
    ];
}

test('an agreement goes from draft to active through approval by a different person once the supplier accepted', function (): void {
    $created = sbAs($this->maker, $this->tenant)->postJson(SB_BASE.'/agreements', sbAgreementPayload($this->supplier))->assertCreated()
        ->assertJsonPath('data.status', 'DRAFT')
        ->assertJsonPath('data.document_type', 'TD01')
        ->assertJsonPath('data.series.prefix', 'AF')
        ->json('data');
    $id = $created['id'];

    expect($created['agreement_number'])->toStartWith('SBA-');

    sbAs($this->maker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/submit")->assertOk()->assertJsonPath('data.status', 'PENDING_APPROVAL');

    // Maker-checker: the author can neither approve nor reject.
    sbAs($this->maker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/approve")->assertForbidden();
    sbAs($this->maker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/reject", ['reason' => 'x'])->assertForbidden();

    // Without the acceptance of the supplier nothing is approved.
    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/approve")->assertUnprocessable();

    sbAs($this->maker, $this->tenant)->post(SB_BASE."/agreements/{$id}/acceptance", [
        'signed_on' => '2028-02-20',
        'reference' => 'PEC-2028-02-20',
        'document' => UploadedFile::fake()->create('signed.pdf', 100, 'application/pdf'),
    ])->assertOk()->assertJsonPath('data.acceptance.is_accepted', true)->assertJsonPath('data.acceptance.has_document', true);

    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/approve")->assertOk()
        ->assertJsonPath('data.status', 'ACTIVE')
        ->assertJsonPath('data.decided_by', $this->checker->id)
        ->assertJsonPath('data.next_run_on', '2028-03-15');

    sbAs($this->checker, $this->tenant)->get(SB_BASE."/agreements/{$id}/acceptance-document")->assertOk();

    $events = sbAs($this->checker, $this->tenant)->getJson(SB_BASE."/agreements/{$id}/history")->assertOk()->json('data');
    expect(array_column($events, 'event'))->toEqualCanonicalizing(['agreement_created', 'agreement_submitted', 'acceptance_recorded', 'agreement_approved']);
});

test('a rejected agreement goes back to draft with its reason', function (): void {
    $id = sbAs($this->maker, $this->tenant)->postJson(SB_BASE.'/agreements', sbAgreementPayload($this->supplier))->assertCreated()->json('data.id');
    sbAs($this->maker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/submit")->assertOk();

    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/reject")->assertUnprocessable()->assertJsonValidationErrors('reason');
    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/reject", ['reason' => 'Wrong series'])->assertOk()
        ->assertJsonPath('data.status', 'DRAFT')
        ->assertJsonPath('data.status_reason', 'Wrong series')
        ->assertJsonPath('data.submitted_by', null);
});

test('only a draft can be edited or deleted and an agreement with the same prefix cannot exist twice', function (): void {
    $id = sbAs($this->maker, $this->tenant)->postJson(SB_BASE.'/agreements', sbAgreementPayload($this->supplier))->assertCreated()->json('data.id');

    sbAs($this->maker, $this->tenant)->putJson(SB_BASE."/agreements/{$id}", sbAgreementPayload($this->supplier, ['frequency' => 'WEEKLY']))->assertOk()->assertJsonPath('data.frequency', 'WEEKLY');

    $other = SelfBillingFixtures::supplier($this->tenant);
    sbAs($this->maker, $this->tenant)->postJson(SB_BASE.'/agreements', sbAgreementPayload($other))->assertUnprocessable()->assertJsonValidationErrors('series_prefix');

    sbAs($this->maker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/submit")->assertOk();
    sbAs($this->maker, $this->tenant)->putJson(SB_BASE."/agreements/{$id}", sbAgreementPayload($this->supplier))->assertUnprocessable();
    sbAs($this->maker, $this->tenant)->deleteJson(SB_BASE."/agreements/{$id}")->assertUnprocessable();

    $draft = sbAs($this->maker, $this->tenant)->postJson(SB_BASE.'/agreements', sbAgreementPayload($other, ['series_prefix' => 'BF']))->assertCreated()->json('data.id');
    sbAs($this->maker, $this->tenant)->deleteJson(SB_BASE."/agreements/{$draft}")->assertNoContent();

    expect(SelfBillingAgreement::withoutGlobalScopes()->whereKey($draft)->first()?->deleted_at)->not->toBeNull();
});

test('the payload rules follow the fiscal procedure', function (): void {
    $post = fn (array $overrides) => sbAs($this->maker, $this->tenant)->postJson(SB_BASE.'/agreements', sbAgreementPayload($this->supplier, $overrides));

    $post(['document_type' => null])->assertUnprocessable()->assertJsonValidationErrors('document_type');
    $post(['document_type' => 'TD04'])->assertUnprocessable()->assertJsonValidationErrors('document_type');
    $post(['fiscal_regime' => 'CH', 'document_type' => 'TD01', 'currency' => 'CHF'])->assertUnprocessable()->assertJsonValidationErrors('document_type');
    $post(['source_type' => 'SAL'])->assertUnprocessable()->assertJsonValidationErrors('default_vat_rate');
    $post(['series_prefix' => 'TOO-LONG-1'])->assertUnprocessable()->assertJsonValidationErrors('series_prefix');
    $post(['effective_to' => '2027-12-31'])->assertUnprocessable()->assertJsonValidationErrors('effective_to');
    $post(['supplier_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors('supplier_id');

    $post(['fiscal_regime' => 'CH', 'document_type' => null, 'currency' => 'CHF'])->assertCreated()->assertJsonPath('data.document_type', null);
});

test('two overlapping agreements of the same supplier and source are refused', function (): void {
    SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['series_prefix' => 'AA']);

    sbAs($this->maker, $this->tenant)->postJson(SB_BASE.'/agreements', sbAgreementPayload($this->supplier, ['series_prefix' => 'AB', 'effective_from' => '2028-06-01']))->assertUnprocessable();
});

test('suspend, resume and terminate need a reason where it matters and respect the state machine', function (): void {
    $id = SelfBillingFixtures::agreement($this->tenant, $this->supplier)->id;

    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/suspend")->assertUnprocessable()->assertJsonValidationErrors('reason');
    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/suspend", ['reason' => 'Audit'])->assertOk()->assertJsonPath('data.status', 'SUSPENDED');
    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/resume")->assertOk()->assertJsonPath('data.status', 'ACTIVE');
    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/terminate", ['reason' => 'Contract ended'])->assertOk()->assertJsonPath('data.status', 'TERMINATED');
    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$id}/resume")->assertUnprocessable();

    // Purchasing staff write the agreement but never govern it.
    $other = SelfBillingFixtures::agreement($this->tenant, SelfBillingFixtures::supplier($this->tenant), 'IT', ['series_prefix' => 'GV']);
    sbAs($this->maker, $this->tenant)->postJson(SB_BASE."/agreements/{$other->id}/suspend", ['reason' => 'x'])->assertForbidden();
});

test('an active agreement whose validity ended expires', function (): void {
    $agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['effective_to' => '2028-03-01']);

    $this->artisan('self-billing:generate-runs', ['--tenant' => $this->tenant->id])->assertSuccessful();

    expect(sbInTenant($this->tenant, fn () => $agreement->refresh()->status))->toBe('EXPIRED');
});

test('a record of another company is never visible', function (): void {
    $foreign = SelfBillingFixtures::tenant('IT', ['name' => 'Altra Srl', 'vat_number' => '01234567897']);
    $agreement = SelfBillingFixtures::agreement($foreign, SelfBillingFixtures::supplier($foreign));

    sbAs($this->checker, $this->tenant)->getJson(SB_BASE."/agreements/{$agreement->id}")->assertNotFound();
    expect(sbAs($this->checker, $this->tenant)->getJson(SB_BASE.'/agreements')->assertOk()->json('data'))->toBe([]);
});

test('the supplier accepts the agreement electronically once, leaving timestamp, address and portal access as evidence', function (): void {
    $agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['status' => 'DRAFT', 'acceptance_signed_on' => null, 'acceptance_reference' => null, 'acceptance_source' => null]);
    $token = SelfBillingFixtures::portalToken($this->tenant, $this->supplier);

    // A draft is not shown to the supplier.
    sbPortal($token)->getJson(SB_PORTAL.'/agreements')->assertOk()->assertJsonCount(0, 'data');
    sbPortal($token)->postJson(SB_PORTAL."/agreements/{$agreement->id}/accept", ['accepted' => true])->assertNotFound();

    sbInTenant($this->tenant, fn () => $agreement->forceFill(['status' => 'PENDING_APPROVAL'])->save());
    sbPortal($token)->getJson(SB_PORTAL.'/agreements')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.can_accept', true);
    sbPortal($token)->postJson(SB_PORTAL."/agreements/{$agreement->id}/accept", ['accepted' => false])->assertUnprocessable();
    sbPortal($token)->postJson(SB_PORTAL."/agreements/{$agreement->id}/accept", ['accepted' => true])->assertOk()
        ->assertJsonPath('data.is_accepted', true)
        ->assertJsonPath('data.can_accept', false);
    sbPortal($token)->postJson(SB_PORTAL."/agreements/{$agreement->id}/accept", ['accepted' => true])->assertUnprocessable();

    $fresh = sbInTenant($this->tenant, fn () => $agreement->refresh());
    expect($fresh->accepted_at)->not->toBeNull()
        ->and($fresh->accepted_ip)->not->toBeNull()
        ->and($fresh->acceptance_source)->toBe('PORTAL')
        ->and($fresh->accepted_portal_access_id)->not->toBeNull();

    // The electronic acceptance is what the approval needs.
    sbAs($this->checker, $this->tenant)->postJson(SB_BASE."/agreements/{$agreement->id}/approve")->assertOk()->assertJsonPath('data.status', 'ACTIVE');
});
