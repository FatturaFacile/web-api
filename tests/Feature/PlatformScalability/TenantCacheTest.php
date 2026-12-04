<?php

declare(strict_types=1);

use Modules\PlatformScalability\Services\CachedAggregates;
use Modules\PlatformScalability\Support\TenantCache;

require_once __DIR__.'/ScaleSupport.php';

beforeEach(function (): void {
    psSetUp($this);
});

test('a cached value is built once and then served from the cache', function (): void {
    $cache = app(TenantCache::class);
    $calls = 0;

    $resolver = function () use (&$calls): array {
        $calls++;

        return ['n' => $calls];
    };

    expect($cache->remember($this->tenant->id, 'lookups', 'k', $resolver))->toBe(['n' => 1])
        ->and($cache->remember($this->tenant->id, 'lookups', 'k', $resolver))->toBe(['n' => 1])
        ->and($calls)->toBe(1);
});

test('a null value is cached too, the resolver is not asked again', function (): void {
    $cache = app(TenantCache::class);
    $calls = 0;

    $resolver = function () use (&$calls): ?string {
        $calls++;

        return null;
    };

    $cache->remember($this->tenant->id, 'lookups', 'nothing', $resolver);
    $cache->remember($this->tenant->id, 'lookups', 'nothing', $resolver);

    expect($calls)->toBe(1);
});

test('the entries of two tenants never mix, even under the same group and key', function (): void {
    $cache = app(TenantCache::class);

    $cache->remember($this->tenant->id, 'settings', 'same', fn (): string => 'alfa');
    $cache->remember($this->otherTenant->id, 'settings', 'same', fn (): string => 'beta');

    expect($cache->remember($this->tenant->id, 'settings', 'same', fn (): string => 'x'))->toBe('alfa')
        ->and($cache->remember($this->otherTenant->id, 'settings', 'same', fn (): string => 'x'))->toBe('beta')
        ->and($cache->key($this->tenant->id, 'settings', 'same'))->not->toBe($cache->key($this->otherTenant->id, 'settings', 'same'));
});

test('invalidating a group rebuilds only that group of that tenant', function (): void {
    $cache = app(TenantCache::class);

    $cache->remember($this->tenant->id, 'settings', 'k', fn (): string => 'old');
    $cache->remember($this->tenant->id, 'dashboard', 'k', fn (): string => 'old');
    $cache->remember($this->otherTenant->id, 'settings', 'k', fn (): string => 'old');

    $cache->invalidate($this->tenant->id, 'settings');

    expect($cache->remember($this->tenant->id, 'settings', 'k', fn (): string => 'new'))->toBe('new')
        ->and($cache->remember($this->tenant->id, 'dashboard', 'k', fn (): string => 'new'))->toBe('old')
        ->and($cache->remember($this->otherTenant->id, 'settings', 'k', fn (): string => 'new'))->toBe('old');
});

test('invalidating a global group makes the group stale for every tenant', function (): void {
    $cache = app(TenantCache::class);

    $cache->remember($this->tenant->id, 'lookups', 'k', fn (): string => 'old');
    $cache->remember($this->otherTenant->id, 'lookups', 'k', fn (): string => 'old');

    $cache->invalidate(null, 'lookups');

    expect($cache->remember($this->tenant->id, 'lookups', 'k', fn (): string => 'new'))->toBe('new')
        ->and($cache->remember($this->otherTenant->id, 'lookups', 'k', fn (): string => 'new'))->toBe('new');
});

test('a stampede lock held by another process does not fail the caller, it computes the value itself', function (): void {
    $cache = app(TenantCache::class);
    config(['scalability.cache.lock_wait_seconds' => 0]);

    $lockKey = $cache->key($this->tenant->id, 'dashboard', 'heavy').':lock';
    $held = Cache::lock($lockKey, 30);
    expect($held->get())->toBeTrue();

    $value = $cache->remember($this->tenant->id, 'dashboard', 'heavy', fn (): string => 'computed');

    $held->release();

    expect($value)->toBe('computed');
});

test('writing a contact makes the dashboard figures of its tenant stale, and only of that tenant', function (): void {
    $aggregates = app(CachedAggregates::class);

    $before = $aggregates->dashboardKpis($this->tenant->id);
    $otherBefore = $aggregates->dashboardKpis($this->otherTenant->id);

    psContact($this->tenant);

    $after = $aggregates->dashboardKpis($this->tenant->id);
    $otherAfter = $aggregates->dashboardKpis($this->otherTenant->id);

    expect($after['contacts'])->toBe($before['contacts'] + 1)
        ->and($otherAfter['generated_at'])->toBe($otherBefore['generated_at']);
});

test('a soft deleted product makes the figures stale at once', function (): void {
    $aggregates = app(CachedAggregates::class);
    $product = psProduct($this->tenant);

    expect($aggregates->dashboardKpis($this->tenant->id)['products'])->toBe(1);

    treasuryInTenant($this->tenant, fn () => $product->delete());

    expect($aggregates->dashboardKpis($this->tenant->id)['products'])->toBe(0);
});
