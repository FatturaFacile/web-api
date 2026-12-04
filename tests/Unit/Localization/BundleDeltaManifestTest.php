<?php

declare(strict_types=1);

use Modules\Platform\Localization\Customizer\Domain\Services\BundleDeltaManifest;

beforeEach(function (): void {
    $this->manifests = new BundleDeltaManifest;
    $this->system = ['a.title' => 'Alpha', 'b.title' => 'Beta', 'c.title' => 'Gamma'];
});

it('records only the texts that differ from the system dictionary', function (): void {
    $effective = ['a.title' => 'Alpha custom', 'b.title' => 'Beta', 'c.title' => 'Gamma', 'new.key' => 'Extra'];

    $manifest = $this->manifests->build(null, $effective, $this->system, 1, 'hash-1', 1000);

    expect(array_keys($manifest['keys']))->toBe(['a.title', 'new.key'])
        ->and($manifest['keys']['a.title']['c'])->toBe(1)
        ->and($manifest['revision'])->toBe(1)
        ->and($manifest['version'])->toBe('hash-1')
        ->and($manifest['history'])->toHaveKey('hash-1');
});

it('keeps the manifest of an unchanged version', function (): void {
    $first = $this->manifests->build(null, ['a.title' => 'X'], $this->system, 1, 'hash-1', 1000);

    expect($this->manifests->build($first, ['a.title' => 'X'], $this->system, 1, 'hash-1', 2000))->toBe($first);
});

it('serves added, updated and deleted keys since the version of the client', function (): void {
    $v1 = $this->manifests->build(null, ['a.title' => 'A1'], $this->system, 1, 'hash-1', 1000);
    $v2 = $this->manifests->build($v1, ['a.title' => 'A2', 'b.title' => 'B1'], $this->system, 1, 'hash-2', 2000);
    $v3 = $this->manifests->build($v2, ['b.title' => 'B1'], $this->system, 1, 'hash-3', 3000);

    $effective = ['a.title' => 'Alpha', 'b.title' => 'B1', 'c.title' => 'Gamma'];

    $sinceV1 = $this->manifests->delta($v3, $effective, 'hash-1', null);

    expect($sinceV1['added'])->toBe(['b.title' => 'B1'])
        ->and($sinceV1['updated'])->toBe([])
        ->and($sinceV1['deleted'])->toBe(['a.title']);

    $sinceV2 = $this->manifests->delta($v3, $effective, 'hash-2', null);

    expect($sinceV2['added'])->toBe([])
        ->and($sinceV2['deleted'])->toBe(['a.title']);
});

it('reports an updated key when it existed before the client version', function (): void {
    $v1 = $this->manifests->build(null, ['a.title' => 'A1'], $this->system, 1, 'hash-1', 1000);
    $v2 = $this->manifests->build($v1, ['a.title' => 'A2'], $this->system, 1, 'hash-2', 2000);

    $delta = $this->manifests->delta($v2, ['a.title' => 'A2'], 'hash-1', null);

    expect($delta['updated'])->toBe(['a.title' => 'A2'])
        ->and($delta['added'])->toBe([]);
});

it('answers an empty delta for the current version', function (): void {
    $v1 = $this->manifests->build(null, ['a.title' => 'A1'], $this->system, 1, 'hash-1', 1000);

    expect($this->manifests->delta($v1, ['a.title' => 'A1'], 'hash-1', null))->toBe(['added' => [], 'updated' => [], 'deleted' => []]);
});

it('asks for a full resync when the version is unknown or the system dictionary changed', function (): void {
    $v1 = $this->manifests->build(null, ['a.title' => 'A1'], $this->system, 1, 'hash-1', 1000);

    expect($this->manifests->delta($v1, ['a.title' => 'A1'], 'never-seen', null))->toBeNull();

    $afterSystemChange = $this->manifests->build($v1, ['a.title' => 'A1'], $this->system, 2, 'hash-2', 2000);

    expect($afterSystemChange['system_changed_at'])->toBe(2000)
        ->and($this->manifests->delta($afterSystemChange, ['a.title' => 'A1'], 'hash-1', null))->toBeNull()
        ->and($this->manifests->delta($afterSystemChange, ['a.title' => 'A1'], null, 1500))->toBeNull();
});

it('serves a delta by timestamp', function (): void {
    $v1 = $this->manifests->build(null, ['a.title' => 'A1'], $this->system, 1, 'hash-1', 1000);
    $v2 = $this->manifests->build($v1, ['a.title' => 'A1', 'b.title' => 'B1'], $this->system, 1, 'hash-2', 2000);

    $delta = $this->manifests->delta($v2, ['a.title' => 'A1', 'b.title' => 'B1'], null, 1500);

    expect($delta['added'])->toBe(['b.title' => 'B1'])
        ->and($this->manifests->delta($v2, [], null, null))->toBeNull();
});

it('forgets tombstones after the retention period', function (): void {
    $v1 = $this->manifests->build(null, ['a.title' => 'A1'], $this->system, 1, 'hash-1', 1000);
    $v2 = $this->manifests->build($v1, [], $this->system, 1, 'hash-2', 2000);

    expect($v2['tombstones'])->toHaveKey('a.title');

    $later = $this->manifests->build($v2, ['b.title' => 'B1'], $this->system, 1, 'hash-3', 2000 + 2592000 + 10);

    expect($later['tombstones'])->not->toHaveKey('a.title');
});
