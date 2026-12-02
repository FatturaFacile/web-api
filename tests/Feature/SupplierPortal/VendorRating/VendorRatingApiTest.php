<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Portal\PortalTokenService;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Bus;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\VendorRatingTrigger;
use Modules\SupplierPortal\Jobs\RecalculateVendorRatingJob;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Models\VendorRatingProfile;
use Modules\SupplierPortal\Services\SupplierPortalAccessService;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingSnapshotService;
use Tests\Support\VendorRatingFixtures;

uses(RefreshDatabase::class);

const VR_API = '/api/v1/supplier-portal/vendor-rating';
const VR_PORTAL = '/api/v1/supplier-self-service/vendor-rating';

beforeEach(function (): void {
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-06-15 10:00:00');
    $this->tenant = VendorRatingFixtures::tenant();
    $this->admin = VendorRatingFixtures::member($this->tenant, 'admin');
    $this->buyer = VendorRatingFixtures::member($this->tenant, 'purchasing');
    $this->outsider = VendorRatingFixtures::member($this->tenant, 'member');
    VendorRatingFixtures::bindCompliance('100.00');

    // Supplier A delivers perfectly (tier A, 100), B has an overdue line (BLOCKED, 27.27), C has no data (unrated).
    $this->supA = VendorRatingFixtures::supplier($this->tenant, ['company_name' => 'Alfa Forniture']);
    $this->supB = VendorRatingFixtures::supplier($this->tenant, ['company_name' => 'Beta Ricambi']);
    $this->supC = VendorRatingFixtures::supplier($this->tenant, ['company_name' => 'Gamma Servizi']);

    $orderA = VendorRatingFixtures::order($this->tenant, $this->supA, [['quantity' => 10, 'due' => '2028-05-01', 'price' => '12.00', 'list' => '10.00']]);
    VendorRatingFixtures::receive($this->tenant, $orderA, [1 => 10], '2028-04-28');
    VendorRatingFixtures::order($this->tenant, $this->supB, [['quantity' => 10, 'due' => '2028-06-01']]);

    foreach ([$this->supA, $this->supB] as $supplier) {
        app(VendorRatingSnapshotService::class)->capture((string) $this->tenant->id, (string) $supplier->id, VendorRatingTrigger::Scheduled);
    }
});

afterEach(fn () => app(TenantContext::class)->clear());

function vrActAs(User $user, Tenant $tenant): mixed
{
    Sanctum::actingAs($user);
    test()->flushHeaders();

    return test()->withHeader('X-Tenant-Id', $tenant->id);
}

function vrPortal(string $token): mixed
{
    test()->flushHeaders();

    return test()->withHeader('X-Supplier-Token', $token);
}

function vrPortalToken(Tenant $tenant, Supplier $supplier): string
{
    return VendorRatingFixtures::in($tenant, static function () use ($supplier): string {
        $contact = app(SupplierPortalAccessService::class)->contactOf($supplier);

        return (string) app(PortalTokenService::class)->createToken($contact, SupplierPortalAccessService::TokenType, $supplier, CarbonImmutable::now()->addDays(30))['token'];
    });
}

it('lists every supplier with its latest rating, the best first and the unrated last', function (): void {
    $response = vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/dashboard')->assertOk();

    expect($response->json('data.*.supplier_id'))->toBe([$this->supA->id, $this->supB->id, $this->supC->id])
        ->and($response->json('data.0.tier'))->toBe('A')
        ->and($response->json('data.0.total_score'))->toBe('97.50')
        ->and($response->json('data.0.rated'))->toBeTrue()
        ->and($response->json('data.1.tier'))->toBe('BLOCKED')
        ->and($response->json('data.1.total_score'))->toBe('27.27')
        ->and($response->json('data.2.rated'))->toBeFalse()
        ->and($response->json('data.2.tier'))->toBeNull()
        ->and($response->json('distribution'))->toBe(['A' => 1, 'B' => 0, 'C' => 0, 'BLOCKED' => 1, 'UNRATED' => 1, 'total' => 3])
        ->and($response->json('meta.total'))->toBe(3);
});

it('filters, searches and sorts the dashboard', function (): void {
    $act = fn () => vrActAs($this->buyer, $this->tenant);

    expect($act()->getJson(VR_API.'/dashboard?tier=A')->json('data.*.supplier_id'))->toBe([$this->supA->id])
        ->and($act()->getJson(VR_API.'/dashboard?tier=BLOCKED')->json('data.*.supplier_id'))->toBe([$this->supB->id])
        ->and($act()->getJson(VR_API.'/dashboard?tier=UNRATED')->json('data.*.supplier_id'))->toBe([$this->supC->id])
        ->and($act()->getJson(VR_API.'/dashboard?min_score=50')->json('data.*.supplier_id'))->toBe([$this->supA->id])
        ->and($act()->getJson(VR_API.'/dashboard?max_score=50')->json('data.*.supplier_id'))->toBe([$this->supB->id])
        ->and($act()->getJson(VR_API.'/dashboard?search=beta')->json('data.*.supplier_id'))->toBe([$this->supB->id])
        ->and($act()->getJson(VR_API.'/dashboard?sort=score&direction=asc')->json('data.*.supplier_id'))->toBe([$this->supB->id, $this->supA->id, $this->supC->id])
        ->and($act()->getJson(VR_API.'/dashboard?sort=name&direction=asc')->json('data.*.supplier_id'))->toBe([$this->supA->id, $this->supB->id, $this->supC->id])
        ->and($act()->getJson(VR_API.'/dashboard?per_page=1&page=2')->json('data.*.supplier_id'))->toBe([$this->supB->id]);
});

it('validates the dashboard filters', function (): void {
    vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/dashboard?tier=Z')->assertUnprocessable();
    vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/dashboard?sort=secret')->assertUnprocessable();
    vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/dashboard?per_page=500')->assertUnprocessable();
});

it('shows the scorecard with the KPI breakdown, the trend and the profile', function (): void {
    $response = vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/suppliers/'.$this->supA->id)->assertOk();

    expect($response->json('data.supplier.name'))->toBe('Alfa Forniture')
        ->and($response->json('data.current.tier'))->toBe('A')
        ->and($response->json('data.current.kpis.*.key'))->toBe(['delivery', 'quality', 'price', 'compliance'])
        ->and($response->json('data.current.kpis.0.data_available'))->toBeTrue()
        ->and($response->json('data.current.kpis.0.sample.otif_lines'))->toBe(1)
        ->and($response->json('data.current.kpis.2.value'))->toBe('83.33')
        ->and($response->json('data.trend'))->toHaveCount(1)
        ->and($response->json('data.trend.0.tier'))->toBe('A')
        ->and($response->json('data.profile.weights'))->toBe(['delivery' => '40.00', 'quality' => '30.00', 'price' => '15.00', 'compliance' => '15.00'])
        ->and($response->json('data.profile.thresholds'))->toBe(['a' => '85.00', 'b' => '70.00', 'c' => '50.00']);
});

it('shows the scorecard of a supplier that was never rated', function (): void {
    $response = vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/suppliers/'.$this->supC->id)->assertOk();

    expect($response->json('data.current'))->toBeNull()->and($response->json('data.trend'))->toBe([]);
});

it('lists the snapshot history newest first with a trigger filter', function (): void {
    vrActAs($this->buyer, $this->tenant)->postJson(VR_API.'/suppliers/'.$this->supA->id.'/recalculate')->assertOk();

    $all = vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/suppliers/'.$this->supA->id.'/snapshots')->assertOk();
    $manual = vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/suppliers/'.$this->supA->id.'/snapshots?trigger=MANUAL')->assertOk();

    expect($all->json('data'))->toHaveCount(2)
        ->and($all->json('data.0.trigger'))->toBe('MANUAL')
        ->and($all->json('data.0.is_latest'))->toBeTrue()
        ->and($all->json('data.1.is_latest'))->toBeFalse()
        ->and($manual->json('data'))->toHaveCount(1);

    vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/suppliers/'.$this->supA->id.'/snapshots?trigger=NOPE')->assertUnprocessable();
    vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/suppliers/'.$this->supA->id.'/snapshots?from=2028-06-16&to=2028-06-01')->assertUnprocessable();
});

it('recalculates one supplier on demand and stores a manual snapshot', function (): void {
    $response = vrActAs($this->buyer, $this->tenant)->postJson(VR_API.'/suppliers/'.$this->supB->id.'/recalculate')->assertOk();

    expect($response->json('data.trigger'))->toBe('MANUAL')
        ->and($response->json('data.tier'))->toBe('BLOCKED')
        ->and($response->json('data.previous_tier'))->toBe('BLOCKED')
        ->and($response->json('data.score_delta'))->toBe('0.00');
});

it('stores an unrated manual snapshot for a supplier without data', function (): void {
    $response = vrActAs($this->buyer, $this->tenant)->postJson(VR_API.'/suppliers/'.$this->supC->id.'/recalculate')->assertOk();

    expect($response->json('data.tier'))->toBeNull()->and($response->json('data.total_score'))->toBeNull();
});

it('queues the recalculation of every supplier', function (): void {
    Bus::fake([RecalculateVendorRatingJob::class]);

    vrActAs($this->buyer, $this->tenant)->postJson(VR_API.'/recalculate')->assertStatus(202)->assertJson(['queued' => 3]);

    Bus::assertDispatchedTimes(RecalculateVendorRatingJob::class, 3);
    Bus::assertDispatched(RecalculateVendorRatingJob::class, static fn (RecalculateVendorRatingJob $job): bool => $job->trigger === 'MANUAL');
});

it('keeps the ratings of a company away from another company', function (): void {
    $other = VendorRatingFixtures::tenant('Altra Azienda');
    $otherAdmin = VendorRatingFixtures::member($other, 'admin');

    $dashboard = vrActAs($otherAdmin, $other)->getJson(VR_API.'/dashboard')->assertOk();

    expect($dashboard->json('data'))->toBe([])->and($dashboard->json('distribution.total'))->toBe(0);

    vrActAs($otherAdmin, $other)->getJson(VR_API.'/suppliers/'.$this->supA->id)->assertNotFound();
    vrActAs($otherAdmin, $other)->getJson(VR_API.'/suppliers/'.$this->supA->id.'/snapshots')->assertNotFound();
    vrActAs($otherAdmin, $other)->postJson(VR_API.'/suppliers/'.$this->supA->id.'/recalculate')->assertNotFound();

    Bus::fake([RecalculateVendorRatingJob::class]);
    vrActAs($otherAdmin, $other)->postJson(VR_API.'/recalculate')->assertStatus(202)->assertJson(['queued' => 0]);
    Bus::assertNothingDispatched();
});

it('requires authentication and the supplier portal module access', function (): void {
    test()->flushHeaders();
    $this->getJson(VR_API.'/dashboard')->assertUnauthorized();

    vrActAs($this->outsider, $this->tenant)->getJson(VR_API.'/dashboard')->assertForbidden();
    vrActAs($this->outsider, $this->tenant)->postJson(VR_API.'/recalculate')->assertForbidden();
});

it('seeds and shows the default profile', function (): void {
    $response = vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/profile')->assertOk();

    expect($response->json('data.weights'))->toBe(['delivery' => '40.00', 'quality' => '30.00', 'price' => '15.00', 'compliance' => '15.00'])
        ->and($response->json('data.thresholds'))->toBe(['a' => '85.00', 'b' => '70.00', 'c' => '50.00'])
        ->and($response->json('data.window_months'))->toBe(12)
        ->and(VendorRatingProfile::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(1);

    vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/profile')->assertOk();

    expect(VendorRatingProfile::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(1);
});

it('lets an administrator change the weights, thresholds and window', function (): void {
    $payload = ['weights' => ['delivery' => 25, 'quality' => 25, 'price' => 25, 'compliance' => 25], 'thresholds' => ['a' => 90, 'b' => 75, 'c' => 55], 'window_months' => 6];

    $response = vrActAs($this->admin, $this->tenant)->putJson(VR_API.'/profile', $payload)->assertOk();

    expect($response->json('data.weights.price'))->toBe('25.00')
        ->and($response->json('data.thresholds'))->toBe(['a' => '90.00', 'b' => '75.00', 'c' => '55.00'])
        ->and($response->json('data.window_months'))->toBe(6)
        ->and($response->json('data.updated_by'))->toBe($this->admin->id);

    expect(vrActAs($this->buyer, $this->tenant)->getJson(VR_API.'/profile')->json('data.thresholds.a'))->toBe('90.00');
});

it('reserves the profile change to administrators, owners and procurement managers', function (): void {
    $payload = ['weights' => ['delivery' => 25, 'quality' => 25, 'price' => 25, 'compliance' => 25], 'thresholds' => ['a' => 90, 'b' => 75, 'c' => 55]];

    vrActAs($this->buyer, $this->tenant)->putJson(VR_API.'/profile', $payload)->assertForbidden();

    $manager = VendorRatingFixtures::member($this->tenant, 'procurement_manager');
    vrActAs($manager, $this->tenant)->putJson(VR_API.'/profile', $payload)->assertOk();
});

it('refuses weights that do not add up to 100 with a translated problem', function (): void {
    $payload = ['weights' => ['delivery' => 40, 'quality' => 30, 'price' => 15, 'compliance' => 10], 'thresholds' => ['a' => 85, 'b' => 70, 'c' => 50]];

    $response = vrActAs($this->admin, $this->tenant)->putJson(VR_API.'/profile', $payload)->assertUnprocessable();

    expect($response->json('code'))->toBe('weights_must_sum_to_100')
        ->and($response->json('detail'))->toBe(__('vendor_rating.errors.weights_must_sum_to_100'))
        ->and(VendorRatingProfile::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(0);
});

it('refuses thresholds that do not descend', function (): void {
    $payload = ['weights' => ['delivery' => 40, 'quality' => 30, 'price' => 15, 'compliance' => 15], 'thresholds' => ['a' => 70, 'b' => 85, 'c' => 50]];

    expect(vrActAs($this->admin, $this->tenant)->putJson(VR_API.'/profile', $payload)->assertUnprocessable()->json('code'))->toBe('thresholds_must_descend');
});

it('validates the shape of the profile payload', function (): void {
    vrActAs($this->admin, $this->tenant)->putJson(VR_API.'/profile', [])->assertUnprocessable()->assertJsonValidationErrors(['weights', 'thresholds']);

    vrActAs($this->admin, $this->tenant)->putJson(VR_API.'/profile', ['weights' => ['delivery' => 150, 'quality' => 'x', 'price' => 0], 'thresholds' => ['a' => 85, 'b' => 70, 'c' => 50], 'window_months' => 99])
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['weights.delivery', 'weights.quality', 'weights.compliance', 'window_months']);
});

it('shows a supplier only its own rating, with the KPI breakdown and improvement hints', function (): void {
    $response = vrPortal(vrPortalToken($this->tenant, $this->supA))->getJson(VR_PORTAL.'?supplier_id='.$this->supB->id)->assertOk();

    expect($response->json('data.rated'))->toBeTrue()
        ->and($response->json('data.tier'))->toBe('A')
        ->and($response->json('data.total_score'))->toBe('97.50')
        ->and($response->json('data.kpis.*.key'))->toBe(['delivery', 'quality', 'price', 'compliance'])
        ->and($response->json('data.kpis.0.sample.otif_lines'))->toBe(1)
        ->and($response->json('data.thresholds'))->toBe(['a' => '85.00', 'b' => '70.00', 'c' => '50.00'])
        ->and($response->json('data.hints.*.code'))->toContain('WEAKEST_KPI', 'TIP_PRICE')
        ->and($response->json('data.hints.0.message'))->not->toBe('');

    // Supplier B is blocked: the response is still A's.
    expect($response->json('data.blocking_reasons'))->toBe([]);
});

it('never shows a supplier internal data, the profile, the benchmark or another supplier', function (): void {
    $response = vrPortal(vrPortalToken($this->tenant, $this->supA))->getJson(VR_PORTAL)->assertOk();
    $body = json_encode($response->json('data'), JSON_THROW_ON_ERROR);

    foreach (['supplier_id', 'supplier_name', 'profile', 'weights', 'snapshot_id', 'id', 'previous_score', 'trigger'] as $internal) {
        expect(array_key_exists($internal, $response->json('data')))->toBeFalse($internal);
    }

    expect($response->json('data.kpis.2.sample'))->toBe(['invoice_lines' => 0])
        ->and($body)->not->toContain('quoted_price_score')
        ->and($body)->not->toContain('ncr_penalty')
        ->and($body)->not->toContain((string) $this->supB->id)
        ->and($body)->not->toContain('Beta Ricambi');
});

it('shows a blocked supplier its compliance blocks', function (): void {
    VendorRatingFixtures::bindCompliance('40.00', [['requirement_id' => (string) Str::uuid(), 'code' => 'DURC', 'reason' => 'expired']]);
    app(VendorRatingSnapshotService::class)->capture((string) $this->tenant->id, (string) $this->supB->id, VendorRatingTrigger::Manual);

    $response = vrPortal(vrPortalToken($this->tenant, $this->supB))->getJson(VR_PORTAL)->assertOk();

    expect($response->json('data.tier'))->toBe('BLOCKED')
        ->and($response->json('data.blocking_reasons.0.code'))->toBe('DURC')
        ->and($response->json('data.hints.*.code'))->toContain('COMPLIANCE_BLOCKED')
        ->and($response->json('data.hints.*.params.reason'))->toContain('expired');
});

it('lists the documents about to expire as hints', function (): void {
    VendorRatingFixtures::in($this->tenant, function (): void {
        $requirement = DocumentRequirement::create(['tenant_id' => $this->tenant->id, 'code' => 'DURC', 'name' => 'DURC', 'is_mandatory' => true, 'requires_expiry' => true, 'alert_days' => 30, 'is_active' => true]);
        SupplierDocumentSubmission::create(['tenant_id' => $this->tenant->id, 'supplier_id' => $this->supA->id, 'requirement_id' => $requirement->id, 'status' => SupplierDocumentSubmission::Accepted, 'expires_at' => '2028-07-05', 'submitted_via' => 'internal']);
    });

    $response = vrPortal(vrPortalToken($this->tenant, $this->supA))->getJson(VR_PORTAL)->assertOk();
    $hint = collect($response->json('data.hints'))->firstWhere('code', 'DOCUMENT_EXPIRING');

    expect($hint['params'])->toBe(['document' => 'DURC', 'days' => 20, 'date' => '2028-07-05']);
});

it('tells a supplier without a rating that it is not rated yet', function (): void {
    $response = vrPortal(vrPortalToken($this->tenant, $this->supC))->getJson(VR_PORTAL)->assertOk();

    expect($response->json('data.rated'))->toBeFalse()->and($response->json('data.tier'))->toBeNull()->and($response->json('data.hints'))->toBe([]);
});

it('requires a valid supplier token for the supplier rating', function (): void {
    test()->flushHeaders();
    $this->getJson(VR_PORTAL)->assertUnauthorized();

    vrPortal('not-a-token')->getJson(VR_PORTAL)->assertUnauthorized();
});

it('does not give the supplier access to the internal rating endpoints', function (): void {
    vrPortal(vrPortalToken($this->tenant, $this->supA))->getJson(VR_API.'/dashboard')->assertUnauthorized();
});
