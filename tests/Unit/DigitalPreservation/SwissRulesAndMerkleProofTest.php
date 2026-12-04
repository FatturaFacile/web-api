<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\DigitalPreservation\Domain\Enums\JurisdictionMode;
use Modules\DigitalPreservation\Domain\ValueObjects\SwissGebuevRules;
use Modules\DigitalPreservation\Infrastructure\Services\MerkleTreeHasher;

test('every leaf of trees of any size has a proof that leads to the root and fails for another leaf or root', function (int $size): void {
    $hasher = new MerkleTreeHasher;
    $leaves = array_map(static fn (int $i): string => hash('sha256', "doc-{$i}"), range(1, $size));
    $root = $hasher->root($leaves);

    foreach ($leaves as $index => $leaf) {
        $proof = $hasher->proof($leaves, $index);

        expect($hasher->verifyProof($leaf, $proof, $root))->toBeTrue()
            ->and($hasher->verifyProof(hash('sha256', 'forged'), $proof, $root))->toBeFalse()
            ->and($hasher->verifyProof($leaf, $proof, hash('sha256', 'other root')))->toBeFalse();
    }
})->with([1, 2, 3, 4, 5, 7, 8, 13]);

test('a proof has one step per tree level and an out of range leaf is refused', function (): void {
    $hasher = new MerkleTreeHasher;
    $leaves = array_map(static fn (int $i): string => hash('sha256', "doc-{$i}"), range(1, 5));

    expect($hasher->proof($leaves, 0))->toHaveCount(3)
        ->and($hasher->proof([hash('sha256', 'only')], 0))->toBe([]);
    expect(fn () => $hasher->proof($leaves, 5))->toThrow(OutOfBoundsException::class);
});

test('the Swiss retention is ten years from the end of the business year and never shorter', function (): void {
    $rules = new SwissGebuevRules;
    $periodEnd = CarbonImmutable::parse('2027-06-30');

    expect($rules->retentionUntil($periodEnd)->toDateString())->toBe('2037-12-31')
        ->and($rules->retentionUntil($periodEnd, 3)->toDateString())->toBe('2037-12-31')
        ->and($rules->retentionUntil($periodEnd, 12)->toDateString())->toBe('2039-12-31');
});

test('the jurisdiction decides which retention applies and a dual batch takes the longer lock', function (): void {
    $rules = new SwissGebuevRules;
    $periodEnd = CarbonImmutable::parse('2027-06-30');

    expect($rules->lockUntil(JurisdictionMode::It, $periodEnd, 10)->toDateString())->toBe('2037-06-30')
        ->and($rules->lockUntil(JurisdictionMode::Ch, $periodEnd, 10)->toDateString())->toBe('2037-12-31')
        ->and($rules->lockUntil(JurisdictionMode::Dual, $periodEnd, 10)->toDateString())->toBe('2037-12-31')
        ->and($rules->lockUntil(JurisdictionMode::Dual, CarbonImmutable::parse('2027-12-31'), 10)->toDateString())->toBe('2037-12-31');
});

test('a periodic check is due when it never ran or is older than the interval', function (): void {
    $rules = new SwissGebuevRules(365);
    $now = CarbonImmutable::parse('2028-06-01');

    expect($rules->isCheckDue(null, $now))->toBeTrue()
        ->and($rules->isCheckDue(CarbonImmutable::parse('2027-06-01'), $now))->toBeTrue()
        ->and($rules->isCheckDue(CarbonImmutable::parse('2027-06-03'), $now))->toBeFalse()
        ->and($rules->requiredDossierSections())->toContain('security_measures', 'periodic_check_policy');
});
