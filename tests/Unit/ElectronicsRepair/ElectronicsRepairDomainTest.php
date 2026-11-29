<?php

declare(strict_types=1);

use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\DealerServiceType;
use Modules\ElectronicsRepair\Domain\Enums\PriceTier;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\Services\DealerPriceResolver;
use Modules\ElectronicsRepair\Domain\Services\UnclaimedReminderPolicy;
use Modules\ElectronicsRepair\Domain\ValueObjects\DiagnosticPoints;
use Modules\ElectronicsRepair\Domain\ValueObjects\ImeiNumber;
use Modules\ElectronicsRepair\Domain\ValueObjects\UnlockPattern;

test('the Luhn check accepts a valid IMEI and rejects a mistyped one', function (): void {
    expect(ImeiNumber::luhn('490154203237518'))->toBeTrue()
        ->and(ImeiNumber::luhn('490154203237519'))->toBeFalse()
        ->and(ImeiNumber::luhn(''))->toBeFalse()
        ->and(ImeiNumber::luhn('49015X'))->toBeFalse();
});

test('an IMEI is normalised and gives its TAC while a serial number is kept as typed', function (): void {
    $imei = ImeiNumber::from(' 49-0154 20/3237518 ');
    expect($imei->isImei)->toBeTrue()->and($imei->luhnValid)->toBeTrue()->and($imei->isAcceptable())->toBeTrue()
        ->and($imei->value)->toBe('490154203237518')->and($imei->tac())->toBe('49015420');

    $bad = ImeiNumber::from('490154203237519');
    expect($bad->isImei)->toBeTrue()->and($bad->isAcceptable())->toBeFalse();

    $serial = ImeiNumber::from('f2lxk3');
    expect($serial->isImei)->toBeFalse()->and($serial->value)->toBe('F2LXK3')->and($serial->isAcceptable())->toBeTrue()->and($serial->tac())->toBeNull();
    expect(ImeiNumber::from('  ')->isAcceptable())->toBeFalse();
});

test('an unlock pattern joins at least four distinct dots without jumping over an unvisited one', function (): void {
    expect(UnlockPattern::tryFrom([0, 1, 2, 5]))->not->toBeNull()
        ->and(UnlockPattern::tryFrom([0, 1, 2, 5])?->toJson())->toBe('[0,1,2,5]')
        ->and(UnlockPattern::tryFrom([1, 0, 3, 4]))->not->toBeNull()
        ->and(UnlockPattern::tryFrom([0, 1, 2]))->toBeNull()
        ->and(UnlockPattern::tryFrom([0, 1, 0, 3]))->toBeNull()
        ->and(UnlockPattern::tryFrom([0, 2, 5, 8]))->toBeNull()
        ->and(UnlockPattern::tryFrom([0, 9, 2, 5]))->toBeNull();
});

test('the diagnostic checklist has twenty points and tells the missing and the failed ones', function (): void {
    expect(DiagnosticPoints::KEYS)->toHaveCount(20)->and(array_unique(DiagnosticPoints::KEYS))->toHaveCount(20);

    $all = array_fill_keys(DiagnosticPoints::KEYS, 'ok');
    expect(DiagnosticPoints::isComplete($all))->toBeTrue();

    $partial = $all;
    unset($partial['wifi']);
    $partial['haptic'] = 'fail';
    $partial['bluetooth'] = 'maybe';
    $partial['unknown_point'] = 'ok';

    expect(DiagnosticPoints::missing($partial))->toBe(['wifi', 'bluetooth'])
        ->and(DiagnosticPoints::failed($partial))->toBe(['haptic'])
        ->and(DiagnosticPoints::sanitize($partial))->not->toHaveKey('unknown_point')
        ->and(DiagnosticPoints::isComplete($partial))->toBeFalse();
});

test('a ticket moves by hand only between the open stations and never out of a closed one', function (): void {
    expect(TicketStatus::INTAKE->canMoveTo(TicketStatus::IN_MICROSOLDERING))->toBeTrue()
        ->and(TicketStatus::INTAKE->canMoveTo(TicketStatus::DELIVERED))->toBeFalse()
        ->and(TicketStatus::INTAKE->canMoveTo(TicketStatus::READY_FOR_PICKUP))->toBeFalse()
        ->and(TicketStatus::READY_FOR_PICKUP->canMoveTo(TicketStatus::IN_PROGRESS))->toBeTrue()
        ->and(TicketStatus::DELIVERED->manualTargets())->toBe([])
        ->and(TicketStatus::ABANDONED->manualTargets())->toBe([])
        ->and(TicketStatus::DELIVERED->isOpen())->toBeFalse()
        ->and(TicketStatus::READY_FOR_PICKUP->isOpen())->toBeTrue()
        ->and(TicketStatus::READY_FOR_PICKUP->isOnBench())->toBeFalse()
        ->and(TicketStatus::WAITING_QUOTE_APPROVAL->isOnBench())->toBeTrue();
});

test('the unclaimed ladder reaches every step already passed and flags the last one', function (): void {
    $policy = new UnclaimedReminderPolicy([15, 30, 60, 90, 180]);
    $ready = Carbon::parse('2028-01-01 10:00:00');

    expect($policy->reachedSteps($ready, Carbon::parse('2028-01-14 10:00:00')))->toBe([])
        ->and($policy->reachedSteps($ready, Carbon::parse('2028-01-16 10:00:00')))->toBe([15])
        ->and($policy->reachedSteps($ready, Carbon::parse('2028-03-05 10:00:00')))->toBe([15, 30])
        ->and($policy->reachedSteps($ready, Carbon::parse('2028-12-31 10:00:00')))->toBe([15, 30, 60, 90, 180])
        ->and($policy->isFinalStep(180))->toBeTrue()
        ->and($policy->isFinalStep(90))->toBeFalse()
        ->and((new UnclaimedReminderPolicy([]))->isFinalStep(15))->toBeFalse();
});

test('a B2B price is the list price less the tier discount and the agreed extra discount', function (): void {
    $resolver = new DealerPriceResolver(['CPU_REBALLING' => 120, 'OTHER' => 60], ['STANDARD' => 0, 'SILVER' => 7.5, 'GOLD' => 15]);

    expect($resolver->listPrice(DealerServiceType::CPU_REBALLING))->toBe(120.0)
        ->and($resolver->listPrice(DealerServiceType::NAND_DATA_RECOVERY))->toBe(0.0)
        ->and($resolver->price(DealerServiceType::CPU_REBALLING, PriceTier::STANDARD, 0))->toBe(120.0)
        ->and($resolver->price(DealerServiceType::CPU_REBALLING, PriceTier::SILVER, 2.5))->toBe(108.0)
        ->and($resolver->price(DealerServiceType::OTHER, PriceTier::GOLD, -5))->toBe(51.0)
        ->and($resolver->price(DealerServiceType::OTHER, PriceTier::GOLD, 500))->toBe(0.0);
});
