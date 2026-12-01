<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\VendorRatingTier;
use Modules\SupplierPortal\Enums\VendorRatingTrigger;
use Modules\SupplierPortal\Events\VendorRatingTierChanged;
use Modules\SupplierPortal\Exceptions\VendorRatingException;
use Modules\SupplierPortal\Listeners\NotifyPurchasingOfRatingDowngrade;
use Modules\SupplierPortal\Models\VendorRatingProfile;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;
use Modules\SupplierPortal\Notifications\VendorRatingTierDowngradedNotification;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingProfileService;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingReader;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingSnapshotService;
use Tests\Support\VendorRatingFixtures;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2028-06-15 10:00:00');
    $this->tenant = VendorRatingFixtures::tenant();
    $this->supplier = VendorRatingFixtures::supplier($this->tenant);
    VendorRatingFixtures::bindCompliance('100.00');
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * One order line delivered on time and in full and fully accepted: delivery 100, quality 100.
 */
function vrDeliverPerfectly(Tenant $tenant, Supplier $supplier, string $due = '2028-05-01'): void
{
    $order = VendorRatingFixtures::order($tenant, $supplier, [['quantity' => 10, 'due' => $due]]);
    VendorRatingFixtures::receive($tenant, $order, [1 => 10], '2028-04-28');
}

function vrSnapshots(): VendorRatingSnapshotService
{
    return app(VendorRatingSnapshotService::class);
}

/**
 * Tries to save a profile that must be refused and returns the refusal.
 *
 * @param  array<string, int>  $weights
 * @param  array<string, int>  $thresholds
 */
function vrRefusedProfile(Tenant $tenant, array $weights, array $thresholds, ?int $window = null): VendorRatingException
{
    try {
        VendorRatingFixtures::in($tenant, static fn () => app(VendorRatingProfileService::class)->update((string) $tenant->id, ['weights' => $weights, 'thresholds' => $thresholds, 'window_months' => $window], null));
    } catch (VendorRatingException $exception) {
        return $exception;
    }

    throw new RuntimeException('The profile was accepted.');
}

it('stores a scheduled snapshot with the breakdown, the score and the tier', function (): void {
    vrDeliverPerfectly($this->tenant, $this->supplier);

    $snapshot = vrSnapshots()->capture((string) $this->tenant->id, (string) $this->supplier->id, VendorRatingTrigger::Scheduled);

    expect($snapshot)->not->toBeNull()
        ->and($snapshot->total_score)->toBe('100.00')
        ->and($snapshot->tier)->toBe('A')
        ->and($snapshot->trigger)->toBe('SCHEDULED')
        ->and($snapshot->idempotency_key)->toBe('scheduled:2028-06-15')
        ->and($snapshot->period_from->toDateString())->toBe('2027-06-16')
        ->and($snapshot->period_to->toDateString())->toBe('2028-06-15')
        ->and($snapshot->is_latest)->toBeTrue()
        ->and($snapshot->previous_score)->toBeNull()
        ->and($snapshot->score_delta)->toBeNull()
        ->and($snapshot->kpis['delivery']['value'])->toBe('100.00')
        ->and($snapshot->kpis['delivery']['sample']['lines'])->toBe(1)
        ->and($snapshot->kpis['price']['data_available'])->toBeFalse()
        ->and($snapshot->kpis['price']['effective_weight'])->toBeNull()
        ->and($snapshot->kpis['compliance']['value'])->toBe('100.00')
        ->and($snapshot->weights['weights'])->toBe(['delivery' => '40.00', 'quality' => '30.00', 'price' => '15.00', 'compliance' => '15.00'])
        ->and($snapshot->blocking_reasons)->toBe([]);
});

it('is idempotent for scheduled snapshots of the same period end', function (): void {
    vrDeliverPerfectly($this->tenant, $this->supplier);

    $first = vrSnapshots()->capture((string) $this->tenant->id, (string) $this->supplier->id, VendorRatingTrigger::Scheduled);
    $second = vrSnapshots()->capture((string) $this->tenant->id, (string) $this->supplier->id, VendorRatingTrigger::Scheduled);

    expect($second->id)->toBe($first->id)
        ->and(VendorRatingSnapshot::withoutGlobalScopes()->where('supplier_id', $this->supplier->id)->count())->toBe(1);

    $this->travelTo('2028-06-16 10:00:00');
    $third = vrSnapshots()->capture((string) $this->tenant->id, (string) $this->supplier->id, VendorRatingTrigger::Scheduled);

    expect($third->id)->not->toBe($first->id)
        ->and(VendorRatingSnapshot::withoutGlobalScopes()->where('supplier_id', $this->supplier->id)->count())->toBe(2)
        ->and(VendorRatingSnapshot::withoutGlobalScopes()->where('supplier_id', $this->supplier->id)->where('is_latest', true)->count())->toBe(1);
});

it('keeps one event snapshot per supplier and day and every manual one', function (): void {
    vrDeliverPerfectly($this->tenant, $this->supplier);
    $tenantId = (string) $this->tenant->id;
    $supplierId = (string) $this->supplier->id;

    $eventA = vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Event);
    $eventB = vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Event);
    vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Manual);
    vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Manual);

    expect($eventB->id)->toBe($eventA->id)
        ->and(VendorRatingSnapshot::withoutGlobalScopes()->where('supplier_id', $supplierId)->where('trigger', 'EVENT')->count())->toBe(1)
        ->and(VendorRatingSnapshot::withoutGlobalScopes()->where('supplier_id', $supplierId)->where('trigger', 'MANUAL')->count())->toBe(2)
        ->and(VendorRatingSnapshot::withoutGlobalScopes()->where('supplier_id', $supplierId)->where('is_latest', true)->count())->toBe(1);
});

it('records the previous score and tier and the delta against the previous snapshot', function (): void {
    vrDeliverPerfectly($this->tenant, $this->supplier);
    $tenantId = (string) $this->tenant->id;
    $supplierId = (string) $this->supplier->id;

    vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Scheduled);

    // A second line due and nothing delivered: delivery drops to 50.
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'due' => '2028-06-01']]);
    $this->travelTo('2028-06-15 12:00:00');

    $snapshot = vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Manual);

    // (50*40 + 100*30 + 100*15) / 85
    expect($snapshot->total_score)->toBe('76.47')
        ->and($snapshot->tier)->toBe('B')
        ->and($snapshot->previous_score)->toBe('100.00')
        ->and($snapshot->previous_tier)->toBe('A')
        ->and($snapshot->score_delta)->toBe('-23.53')
        ->and(app(VendorRatingReader::class)->current($tenantId, $supplierId)?->id)->toBe($snapshot->id)
        ->and(app(VendorRatingReader::class)->trend($tenantId, $supplierId))->toHaveCount(2);
});

it('forces the tier BLOCKED for a compliance block whatever the score', function (): void {
    vrDeliverPerfectly($this->tenant, $this->supplier);
    VendorRatingFixtures::bindCompliance('100.00', [['requirement_id' => (string) Str::uuid(), 'code' => 'DURC', 'reason' => 'missing']]);

    $snapshot = vrSnapshots()->capture((string) $this->tenant->id, (string) $this->supplier->id, VendorRatingTrigger::Scheduled);

    expect($snapshot->total_score)->toBe('100.00')
        ->and($snapshot->tier)->toBe(VendorRatingTier::Blocked->value)
        ->and($snapshot->blocking_reasons)->toHaveCount(1)
        ->and($snapshot->blocking_reasons[0]['code'])->toBe('DURC');
});

it('blocks a supplier without KPI data when its dossier has a critical block', function (): void {
    VendorRatingFixtures::bindCompliance(null, [['requirement_id' => (string) Str::uuid(), 'code' => 'ANTIMAFIA', 'reason' => 'expired']]);

    $snapshot = vrSnapshots()->capture((string) $this->tenant->id, (string) $this->supplier->id, VendorRatingTrigger::Scheduled);

    expect($snapshot)->not->toBeNull()->and($snapshot->total_score)->toBeNull()->and($snapshot->tier)->toBe('BLOCKED');
});

it('classifies a low score as BLOCKED without a compliance block', function (): void {
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'due' => '2028-06-01']]);
    VendorRatingFixtures::bindCompliance('20.00');

    $snapshot = vrSnapshots()->capture((string) $this->tenant->id, (string) $this->supplier->id, VendorRatingTrigger::Scheduled);

    // (0*40 + 20*15) / 55 = 5.45
    expect($snapshot->total_score)->toBe('5.45')->and($snapshot->tier)->toBe('BLOCKED')->and($snapshot->blocking_reasons)->toBe([]);
});

it('stores nothing for a supplier without data unless asked to', function (): void {
    VendorRatingFixtures::bindCompliance(null);
    $tenantId = (string) $this->tenant->id;
    $supplierId = (string) $this->supplier->id;

    expect(vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Scheduled))->toBeNull()
        ->and(VendorRatingSnapshot::withoutGlobalScopes()->count())->toBe(0);

    $manual = vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Manual, null, true);

    expect($manual)->not->toBeNull()->and($manual->tier)->toBeNull()->and($manual->total_score)->toBeNull();
});

it('rates every supplier of the company and skips the ones without data', function (): void {
    vrDeliverPerfectly($this->tenant, $this->supplier);
    VendorRatingFixtures::supplier($this->tenant);

    expect(vrSnapshots()->captureAll((string) $this->tenant->id, VendorRatingTrigger::Scheduled))->toBe(1);
});

it('never rates a supplier of another company', function (): void {
    $other = VendorRatingFixtures::tenant('Altra Azienda');
    vrDeliverPerfectly($this->tenant, $this->supplier);

    expect(vrSnapshots()->capture((string) $other->id, (string) $this->supplier->id, VendorRatingTrigger::Manual, null, true))->toBeNull()
        ->and(vrSnapshots()->capture('00000000-0000-0000-0000-000000000000', (string) $this->supplier->id, VendorRatingTrigger::Manual, null, true))->toBeNull()
        ->and(VendorRatingSnapshot::withoutGlobalScopes()->count())->toBe(0);
});

it('dispatches a tier change event on the first rating and on every change only', function (): void {
    Event::fake([VendorRatingTierChanged::class]);
    vrDeliverPerfectly($this->tenant, $this->supplier);
    $tenantId = (string) $this->tenant->id;
    $supplierId = (string) $this->supplier->id;

    vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Scheduled);
    vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Manual);

    Event::assertDispatchedTimes(VendorRatingTierChanged::class, 1);
    Event::assertDispatched(VendorRatingTierChanged::class, static fn (VendorRatingTierChanged $event): bool => $event->previousTier === null && $event->tier === 'A' && $event->supplierId === $supplierId);

    VendorRatingFixtures::bindCompliance('100.00', [['requirement_id' => (string) Str::uuid(), 'code' => 'DURC', 'reason' => 'expired']]);
    vrSnapshots()->capture($tenantId, $supplierId, VendorRatingTrigger::Manual);

    Event::assertDispatchedTimes(VendorRatingTierChanged::class, 2);
    Event::assertDispatched(VendorRatingTierChanged::class, static fn (VendorRatingTierChanged $event): bool => $event->previousTier === 'A' && $event->tier === 'BLOCKED');
});

it('alerts the purchasing staff of a downgrade to C or BLOCKED only', function (): void {
    Notification::fake();
    $buyer = VendorRatingFixtures::member($this->tenant, 'purchasing');
    $clerk = VendorRatingFixtures::member($this->tenant, 'member');
    $listener = app(NotifyPurchasingOfRatingDowngrade::class);
    $make = fn (?string $from, ?string $to): VendorRatingTierChanged => new VendorRatingTierChanged((string) $this->tenant->id, (string) $this->supplier->id, $from, $to, '40.00', (string) Str::uuid());

    $listener->handle($make('A', 'B'));
    $listener->handle($make('C', 'A'));
    $listener->handle($make('BLOCKED', 'BLOCKED'));
    Notification::assertNothingSent();

    $listener->handle($make('B', 'C'));
    $listener->handle($make(null, 'BLOCKED'));

    Notification::assertSentToTimes($buyer, VendorRatingTierDowngradedNotification::class, 2);
    Notification::assertNotSentTo($clerk, VendorRatingTierDowngradedNotification::class);
});

it('generates the scheduled snapshots with the command, once per day, and seeds the default profile', function (): void {
    vrDeliverPerfectly($this->tenant, $this->supplier);

    $this->artisan('vendor-rating:snapshot', ['--tenant' => (string) $this->tenant->id])->expectsOutputToContain('written: 1')->assertSuccessful();
    $this->artisan('vendor-rating:snapshot', ['--tenant' => (string) $this->tenant->id])->expectsOutputToContain('written: 1')->assertSuccessful();

    expect(VendorRatingSnapshot::withoutGlobalScopes()->where('supplier_id', $this->supplier->id)->count())->toBe(1)
        ->and(VendorRatingProfile::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(1);

    $this->artisan('vendor-rating:snapshot', ['--supplier' => (string) $this->supplier->id])->assertFailed();
});

it('is registered in the scheduler', function (): void {
    $commands = collect(app(Schedule::class)->events())->map(fn ($event): string => (string) $event->command);

    expect($commands->contains(fn (string $command): bool => str_contains($command, 'vendor-rating:snapshot')))->toBeTrue();
});

it('seeds the default profile once and uses it', function (): void {
    $service = app(VendorRatingProfileService::class);
    $tenantId = (string) $this->tenant->id;

    expect($service->forTenant($tenantId)->weights)->toBe(['delivery' => '40.00', 'quality' => '30.00', 'price' => '15.00', 'compliance' => '15.00']);

    VendorRatingFixtures::in($this->tenant, function () use ($service, $tenantId): void {
        $first = $service->ensureDefault($tenantId);
        $second = $service->ensureDefault($tenantId);

        expect($second->id)->toBe($first->id)->and(VendorRatingProfile::query()->count())->toBe(1);
    });
});

it('updates the profile and rates with the new weights, thresholds and window', function (): void {
    vrDeliverPerfectly($this->tenant, $this->supplier);
    VendorRatingFixtures::bindCompliance('60.00');
    $tenantId = (string) $this->tenant->id;

    VendorRatingFixtures::in($this->tenant, fn () => app(VendorRatingProfileService::class)->update($tenantId, [
        'weights' => ['delivery' => 10, 'quality' => 10, 'price' => 10, 'compliance' => 70],
        'thresholds' => ['a' => 95, 'b' => 80, 'c' => 60],
        'window_months' => 6,
    ], null));

    $snapshot = vrSnapshots()->capture($tenantId, (string) $this->supplier->id, VendorRatingTrigger::Scheduled);

    // (100*10 + 100*10 + 60*70) / 90 = 68.89 -> C with thresholds 95/80/60
    expect($snapshot->total_score)->toBe('68.89')
        ->and($snapshot->tier)->toBe('C')
        ->and($snapshot->period_from->toDateString())->toBe('2027-12-16')
        ->and($snapshot->weights['thresholds'])->toBe(['a' => '95.00', 'b' => '80.00', 'c' => '60.00']);
});

it('refuses a profile whose weights do not add up to 100 or whose thresholds do not descend', function (): void {
    $sum = vrRefusedProfile($this->tenant, ['delivery' => 40, 'quality' => 30, 'price' => 15, 'compliance' => 10], ['a' => 85, 'b' => 70, 'c' => 50]);
    $order = vrRefusedProfile($this->tenant, ['delivery' => 40, 'quality' => 30, 'price' => 15, 'compliance' => 15], ['a' => 70, 'b' => 85, 'c' => 50]);
    $window = vrRefusedProfile($this->tenant, ['delivery' => 40, 'quality' => 30, 'price' => 15, 'compliance' => 15], ['a' => 85, 'b' => 70, 'c' => 50], 99);

    expect($sum->errorCode())->toBe('weights_must_sum_to_100')
        ->and($order->errorCode())->toBe('thresholds_must_descend')
        ->and($window->errorCode())->toBe('window_out_of_range')
        ->and(VendorRatingProfile::withoutGlobalScopes()->count())->toBe(0);
});
