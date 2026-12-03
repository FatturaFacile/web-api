<?php

declare(strict_types=1);

use Modules\PluginMarketplace\Domain\Enums\CircuitState;
use Modules\PluginMarketplace\Domain\Services\CircuitBreakerPolicy;
use Modules\PluginMarketplace\Domain\ValueObjects\CircuitSnapshot;

test('failures in a row open the circuit at the threshold', function (): void {
    $policy = new CircuitBreakerPolicy(3, 60);
    $now = new DateTimeImmutable('2027-03-01 10:00:00');
    $snapshot = CircuitSnapshot::closed();

    $snapshot = $policy->onFailure($snapshot, $now);
    expect($snapshot->state)->toBe(CircuitState::Closed)->and($snapshot->consecutiveFailures)->toBe(1);

    $snapshot = $policy->onFailure($snapshot, $now);
    expect($snapshot->state)->toBe(CircuitState::Closed)->and($snapshot->consecutiveFailures)->toBe(2);

    $snapshot = $policy->onFailure($snapshot, $now);
    expect($snapshot->state)->toBe(CircuitState::Open)->and($snapshot->consecutiveFailures)->toBe(3)->and($snapshot->openedAt)->toEqual($now);
});

test('a success closes the circuit and clears the failures', function (): void {
    $policy = new CircuitBreakerPolicy(3, 60);
    $snapshot = $policy->onFailure($policy->onFailure(CircuitSnapshot::closed(), new DateTimeImmutable), new DateTimeImmutable);

    expect($policy->onSuccess())->toEqual(CircuitSnapshot::closed())
        ->and($snapshot->consecutiveFailures)->toBe(2);
});

test('an open circuit is skipped until the cool-down, then it is probed half open', function (): void {
    $policy = new CircuitBreakerPolicy(1, 60);
    $opened = new DateTimeImmutable('2027-03-01 10:00:00');
    $snapshot = $policy->onFailure(CircuitSnapshot::closed(), $opened);

    expect($snapshot->state)->toBe(CircuitState::Open)
        ->and($policy->isAvailable($snapshot, $opened->modify('+59 seconds')))->toBeFalse()
        ->and($policy->beforeCall($snapshot, $opened->modify('+59 seconds'))->state)->toBe(CircuitState::Open)
        ->and($policy->isAvailable($snapshot, $opened->modify('+60 seconds')))->toBeTrue();

    $probe = $policy->beforeCall($snapshot, $opened->modify('+61 seconds'));

    expect($probe->state)->toBe(CircuitState::HalfOpen)->and($probe->consecutiveFailures)->toBe(1);
});

test('the half open probe closes the circuit on success and reopens it on failure', function (): void {
    $policy = new CircuitBreakerPolicy(5, 30);
    $opened = new DateTimeImmutable('2027-03-01 10:00:00');
    $halfOpen = new CircuitSnapshot(CircuitState::HalfOpen, 5, $opened);

    expect($policy->onSuccess()->state)->toBe(CircuitState::Closed);

    $later = $opened->modify('+90 seconds');
    $reopened = $policy->onFailure($halfOpen, $later);

    expect($reopened->state)->toBe(CircuitState::Open)->and($reopened->openedAt)->toEqual($later)->and($reopened->consecutiveFailures)->toBe(6)
        ->and($policy->isAvailable($reopened, $later->modify('+10 seconds')))->toBeFalse();
});

test('a closed circuit is always available and exposes its settings', function (): void {
    $policy = new CircuitBreakerPolicy(5, 300);

    expect($policy->isAvailable(CircuitSnapshot::closed(), new DateTimeImmutable))->toBeTrue()
        ->and($policy->failureThreshold())->toBe(5)
        ->and($policy->cooldownSeconds())->toBe(300);
});
