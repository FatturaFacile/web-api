<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Storage;
use Tests\Support\SelfBillingFixtures;

require_once __DIR__.'/../../../Support/self_billing_helpers.php';

beforeEach(function (): void {
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-03-15 08:00:00');
    $this->tenant = SelfBillingFixtures::tenant('CH');
    $this->accountant = SelfBillingFixtures::member($this->tenant, 'accountant');

    $this->supplierA = SelfBillingFixtures::supplier($this->tenant, 'CH', ['company_name' => 'Anker AG']);
    $this->supplierB = SelfBillingFixtures::supplier($this->tenant, 'CH', ['company_name' => 'Brunner GmbH', 'uid_number' => 'CHE-100.000.007']);
    $this->agreementA = SelfBillingFixtures::agreement($this->tenant, $this->supplierA, 'CH', ['series_prefix' => 'AA']);
    $this->agreementB = SelfBillingFixtures::agreement($this->tenant, $this->supplierB, 'CH', ['series_prefix' => 'BB']);
    $this->tokenA = SelfBillingFixtures::portalToken($this->tenant, $this->supplierA);
    $this->tokenB = SelfBillingFixtures::portalToken($this->tenant, $this->supplierB);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * A Swiss document of the supplier, generated and optionally issued; returns the id of the run.
 */
function sbRunFor(mixed $test, mixed $supplier, mixed $agreement, bool $issue, string $date): string
{
    SelfBillingFixtures::receipt($test->tenant, $supplier, [['qty' => '2', 'price' => '100.0000', 'rate' => '8.10']], $date, 'CHF');
    $id = sbAs($test->accountant, $test->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'generate' => true])->assertCreated()->json('data.id');

    if ($issue) {
        sbAs($test->accountant, $test->tenant)->postJson(SB_BASE."/runs/{$id}/issue")->assertOk();
    }

    return $id;
}

test('a supplier sees and downloads only its own issued documents', function (): void {
    $issuedA = sbRunFor($this, $this->supplierA, $this->agreementA, true, '2028-03-10');
    $issuedB = sbRunFor($this, $this->supplierB, $this->agreementB, true, '2028-03-11');
    $generatedA = sbRunFor($this, $this->supplierA, $this->agreementA, false, '2028-03-12');

    $list = sbPortal($this->tokenA)->getJson(SB_PORTAL.'/documents')->assertOk()->assertJsonCount(1, 'data')->json('data');
    expect($list[0]['id'])->toBe($issuedA)
        ->and($list[0]['document_number'])->toBe('AA2028/0001')
        ->and($list[0]['downloads'])->toBe(['xml' => true, 'pdf' => true])
        ->and(array_keys($list[0]))->not->toContain('created_by', 'issued_by', 'cancel_reason', 'sdi_error', 'supplier_id');

    sbPortal($this->tokenA)->getJson(SB_PORTAL."/documents/{$issuedA}")->assertOk()->assertJsonPath('data.total_gross', '216.20')->assertJsonCount(1, 'data.lines');

    $pdf = sbPortal($this->tokenA)->get(SB_PORTAL."/documents/{$issuedA}/download/pdf")->assertOk()->assertHeader('Content-Type', 'application/pdf')->getContent();
    expect(substr($pdf, 0, 4))->toBe('%PDF');
    sbPortal($this->tokenA)->get(SB_PORTAL."/documents/{$issuedA}/download/xml")->assertOk();

    // Another supplier's document, a document not issued yet and a format that is not published: nothing is revealed.
    sbPortal($this->tokenA)->getJson(SB_PORTAL."/documents/{$issuedB}")->assertNotFound();
    sbPortal($this->tokenA)->get(SB_PORTAL."/documents/{$issuedB}/download/pdf")->assertNotFound();
    sbPortal($this->tokenA)->get(SB_PORTAL."/documents/{$issuedB}/download/xml")->assertNotFound();
    sbPortal($this->tokenA)->getJson(SB_PORTAL."/documents/{$generatedA}")->assertNotFound();
    sbPortal($this->tokenA)->get(SB_PORTAL."/documents/{$generatedA}/download/pdf")->assertNotFound();
    sbPortal($this->tokenA)->get(SB_PORTAL."/documents/{$issuedA}/download/json")->assertNotFound();

    // And the other way round.
    sbPortal($this->tokenB)->getJson(SB_PORTAL.'/documents')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $issuedB);
    sbPortal($this->tokenB)->get(SB_PORTAL."/documents/{$issuedA}/download/pdf")->assertNotFound();
});

test('a supplier sees only its own agreements, never a draft, and never the internal trail', function (): void {
    sbInTenant($this->tenant, fn () => $this->agreementB->forceFill(['status' => 'DRAFT'])->save());
    $extra = SelfBillingFixtures::agreement($this->tenant, $this->supplierB, 'CH', ['series_prefix' => 'BX', 'source_type' => 'SAL', 'status' => 'PENDING_APPROVAL', 'created_by' => (string) $this->accountant->id]);

    $a = sbPortal($this->tokenA)->getJson(SB_PORTAL.'/agreements')->assertOk()->assertJsonCount(1, 'data')->json('data');
    expect($a[0]['id'])->toBe($this->agreementA->id)
        ->and(array_keys($a[0]))->not->toContain('created_by', 'submitted_by', 'decided_by', 'notes', 'status_reason', 'supplier_id');

    sbPortal($this->tokenA)->getJson(SB_PORTAL."/agreements/{$this->agreementB->id}")->assertNotFound();
    sbPortal($this->tokenA)->getJson(SB_PORTAL."/agreements/{$extra->id}")->assertNotFound();
    sbPortal($this->tokenA)->postJson(SB_PORTAL."/agreements/{$extra->id}/accept", ['accepted' => true])->assertNotFound();

    sbPortal($this->tokenB)->getJson(SB_PORTAL.'/agreements')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $extra->id);
});

test('the supplier area needs a valid personal token and never crosses companies', function (): void {
    sbRunFor($this, $this->supplierA, $this->agreementA, true, '2028-03-10');

    $this->flushHeaders();
    $this->getJson(SB_PORTAL.'/documents')->assertUnauthorized();
    sbPortal('not-a-token')->getJson(SB_PORTAL.'/documents')->assertUnauthorized();

    $foreign = SelfBillingFixtures::tenant('CH', ['name' => 'Fremd AG', 'legal_name' => 'Fremd AG']);
    $foreignSupplier = SelfBillingFixtures::supplier($foreign, 'CH');
    SelfBillingFixtures::agreement($foreign, $foreignSupplier, 'CH', ['series_prefix' => 'FF']);
    $foreignToken = SelfBillingFixtures::portalToken($foreign, $foreignSupplier);

    sbPortal($foreignToken)->getJson(SB_PORTAL.'/documents')->assertOk()->assertJsonCount(0, 'data');
    sbPortal($foreignToken)->getJson(SB_PORTAL.'/agreements')->assertOk()->assertJsonCount(1, 'data');
});

test('the internal endpoints are closed to users of other companies', function (): void {
    $run = sbRunFor($this, $this->supplierA, $this->agreementA, true, '2028-03-10');

    $outsider = SelfBillingFixtures::member(SelfBillingFixtures::tenant('CH', ['name' => 'Fremd AG']), 'admin');
    $status = sbAs($outsider, $this->tenant)->getJson(SB_BASE."/runs/{$run}")->status();

    expect($status)->toBeIn([401, 403, 404]);
});
