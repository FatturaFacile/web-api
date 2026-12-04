<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageMath;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageRuleResolver;
use Modules\ReturnableTransportItems\Domain\Services\FifoMatcher;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiDemurrageRule;

const RTI_TYPE_A = '0198f5f0-0000-7000-8000-00000000000a';
const RTI_TYPE_B = '0198f5f0-0000-7000-8000-00000000000b';
const RTI_CUSTOMER_1 = '0198f5f0-0000-7000-8000-0000000000c1';
const RTI_CUSTOMER_2 = '0198f5f0-0000-7000-8000-0000000000c2';

function rtiTypeModel(string $id = RTI_TYPE_A): RtiContainerType
{
    $type = new RtiContainerType(['id' => $id, 'code' => 'T', 'name' => 'Type', 'default_free_days' => 30, 'default_daily_demurrage_rate' => 1.5, 'replacement_value' => 100, 'currency' => 'CHF']);

    return $type;
}

/**
 * @param  array<string, mixed>  $attributes
 */
function rtiRuleModel(array $attributes): RtiDemurrageRule
{
    return new RtiDemurrageRule($attributes + ['counterparty_type' => CounterpartyType::Customer->value, 'free_days' => 1, 'daily_demurrage_rate' => 1, 'grace_period_days' => 0, 'currency' => 'EUR', 'is_active' => true]);
}

describe('rule resolution', function (): void {
    $on = CarbonImmutable::parse('2026-06-15');

    test('without a rule the defaults of the container type apply', function () use ($on): void {
        $terms = (new DemurrageRuleResolver)->resolve([], rtiTypeModel(), CounterpartyType::Customer, RTI_CUSTOMER_1, $on);

        expect($terms->freeDays)->toBe(30)->and($terms->dailyRate)->toBe(1.5)->and($terms->graceDays)->toBe(0)->and($terms->buyoutThresholdDays)->toBeNull()->and($terms->replacementPrice)->toBe(100.0)->and($terms->currency)->toBe('CHF')->and($terms->source)->toBe(DemurrageRuleResolver::SOURCE_TYPE_DEFAULT);
    });

    test('the order of precedence is customer and type, customer, tier and type, tier', function () use ($on): void {
        $rules = [
            rtiRuleModel(['free_days' => 4]),
            rtiRuleModel(['free_days' => 3, 'rti_container_type_id' => RTI_TYPE_A]),
            rtiRuleModel(['free_days' => 2, 'counterparty_id' => RTI_CUSTOMER_1]),
            rtiRuleModel(['free_days' => 1, 'counterparty_id' => RTI_CUSTOMER_1, 'rti_container_type_id' => RTI_TYPE_A]),
        ];
        $resolver = new DemurrageRuleResolver;
        $type = rtiTypeModel();

        expect($resolver->resolve($rules, $type, CounterpartyType::Customer, RTI_CUSTOMER_1, $on)->source)->toBe(DemurrageRuleResolver::SOURCE_CUSTOMER_TYPE);
        expect($resolver->resolve(array_slice($rules, 0, 3), $type, CounterpartyType::Customer, RTI_CUSTOMER_1, $on)->source)->toBe(DemurrageRuleResolver::SOURCE_CUSTOMER_ANY);
        expect($resolver->resolve(array_slice($rules, 0, 2), $type, CounterpartyType::Customer, RTI_CUSTOMER_1, $on)->source)->toBe(DemurrageRuleResolver::SOURCE_TIER_TYPE);
        expect($resolver->resolve(array_slice($rules, 0, 1), $type, CounterpartyType::Customer, RTI_CUSTOMER_1, $on)->source)->toBe(DemurrageRuleResolver::SOURCE_TIER_ANY);
    });

    test('a rule of another customer or another type never applies', function () use ($on): void {
        $rules = [
            rtiRuleModel(['free_days' => 1, 'counterparty_id' => RTI_CUSTOMER_2, 'rti_container_type_id' => RTI_TYPE_A]),
            rtiRuleModel(['free_days' => 2, 'counterparty_id' => RTI_CUSTOMER_1, 'rti_container_type_id' => RTI_TYPE_B]),
            rtiRuleModel(['free_days' => 3, 'counterparty_type' => CounterpartyType::Supplier->value]),
        ];

        expect((new DemurrageRuleResolver)->resolve($rules, rtiTypeModel(), CounterpartyType::Customer, RTI_CUSTOMER_1, $on)->source)->toBe(DemurrageRuleResolver::SOURCE_TYPE_DEFAULT);
    });

    test('an inactive rule and a rule outside its validity window are ignored', function () use ($on): void {
        $rules = [
            rtiRuleModel(['free_days' => 1, 'is_active' => false]),
            rtiRuleModel(['free_days' => 2, 'valid_to' => '2026-06-14']),
            rtiRuleModel(['free_days' => 3, 'valid_from' => '2026-06-16']),
        ];
        $resolver = new DemurrageRuleResolver;

        expect($resolver->resolve($rules, rtiTypeModel(), CounterpartyType::Customer, RTI_CUSTOMER_1, $on)->source)->toBe(DemurrageRuleResolver::SOURCE_TYPE_DEFAULT);
        expect($resolver->resolve($rules, rtiTypeModel(), CounterpartyType::Customer, RTI_CUSTOMER_1, CarbonImmutable::parse('2026-06-14'))->freeDays)->toBe(2);
        expect($resolver->resolve($rules, rtiTypeModel(), CounterpartyType::Customer, RTI_CUSTOMER_1, CarbonImmutable::parse('2026-06-16'))->freeDays)->toBe(3);
    });

    test('between rules of the same rank the newest valid_from wins', function () use ($on): void {
        $rules = [rtiRuleModel(['free_days' => 10, 'valid_from' => '2026-01-01']), rtiRuleModel(['free_days' => 20, 'valid_from' => '2026-05-01']), rtiRuleModel(['free_days' => 15, 'valid_from' => '2026-03-01'])];

        expect((new DemurrageRuleResolver)->resolve($rules, rtiTypeModel(), CounterpartyType::Customer, RTI_CUSTOMER_1, $on)->freeDays)->toBe(20);
    });

    test('the rule carries grace days, buyout threshold and replacement price, which falls back to the type', function () use ($on): void {
        $terms = (new DemurrageRuleResolver)->resolve([rtiRuleModel(['free_days' => 20, 'grace_period_days' => 3, 'buyout_threshold_days' => 90, 'replacement_unit_price' => 250])], rtiTypeModel(), CounterpartyType::Customer, null, $on);

        expect($terms->exemptDays())->toBe(23)->and($terms->buyoutThresholdDays)->toBe(90)->and($terms->replacementPrice)->toBe(250.0)->and($terms->currency)->toBe('EUR');

        $fallback = (new DemurrageRuleResolver)->resolve([rtiRuleModel(['free_days' => 20])], rtiTypeModel(), CounterpartyType::Customer, null, $on);
        expect($fallback->replacementPrice)->toBe(100.0);
    });
});

describe('day counting and money', function (): void {
    test('a day of custody is a calendar day whatever the time', function (): void {
        $math = new DemurrageMath;

        expect($math->daysHeld(CarbonImmutable::parse('2026-05-01 23:59'), CarbonImmutable::parse('2026-05-31 00:01')))->toBe(30)
            ->and($math->daysHeld(CarbonImmutable::parse('2026-05-01'), CarbonImmutable::parse('2026-05-01')))->toBe(0)
            ->and($math->daysHeld(CarbonImmutable::parse('2026-05-10'), CarbonImmutable::parse('2026-05-01')))->toBe(0);
    });

    test('only the days beyond the free days and the grace days are overdue', function (): void {
        $math = new DemurrageMath;

        expect($math->overdueDays(30, 30))->toBe(0)->and($math->overdueDays(31, 30))->toBe(1)->and($math->overdueDays(40, 30, 5))->toBe(5)->and($math->overdueDays(3, 30))->toBe(0);
    });

    test('days already billed are deducted and never go below zero', function (): void {
        $math = new DemurrageMath;

        expect($math->billableDays(60, 10, 0, 20))->toBe(30)->and($math->billableDays(60, 10, 0, 50))->toBe(0)->and($math->billableDays(60, 10, 0, 80))->toBe(0);
    });

    test('the amount is quantity times days times rate, rounded to cents', function (): void {
        $math = new DemurrageMath;

        expect($math->amount(100, 20, 0.5))->toBe(1000.0)->and($math->amount(3, 7, 0.3333))->toBe(7.0)->and($math->amount(2.5, 3, 0.2))->toBe(1.5)->and($math->amount(10, 0, 5))->toBe(0.0);
    });

    test('the free period ends the given number of days after the movement and the days left count down', function (): void {
        $math = new DemurrageMath;
        $from = CarbonImmutable::parse('2026-05-01 14:00');

        expect($math->freeUntil($from, 10)->toDateString())->toBe('2026-05-11')
            ->and($math->freeDaysRemaining($from, 10, CarbonImmutable::parse('2026-05-04'), 0))->toBe(7)
            ->and($math->freeDaysRemaining($from, 10, CarbonImmutable::parse('2026-05-15'), 2))->toBe(-2);
    });

    test('a buyout is due only after the threshold, and never without one', function (): void {
        $math = new DemurrageMath;

        expect($math->buyoutDue(90, 90))->toBeFalse()->and($math->buyoutDue(91, 90))->toBeTrue()->and($math->buyoutDue(1000, null))->toBeFalse()->and($math->buyoutDue(1000, 0))->toBeFalse();
    });
});

describe('FIFO matching', function (): void {
    test('a return closes the oldest lots first', function (): void {
        $lots = [['id' => 'a', 'remaining' => 100.0], ['id' => 'b', 'remaining' => 50.0], ['id' => 'c', 'remaining' => 30.0]];

        $match = (new FifoMatcher)->match($lots, 120.0);

        expect($match['allocations'])->toBe([['movement_id' => 'a', 'quantity' => 100.0], ['movement_id' => 'b', 'quantity' => 20.0]])->and($match['unmatched'])->toBe(0.0);
    });

    test('a quantity above the open lots leaves an unmatched rest', function (): void {
        $match = (new FifoMatcher)->match([['id' => 'a', 'remaining' => 10.0], ['id' => 'b', 'remaining' => 5.0]], 20.0);

        expect($match['allocations'])->toHaveCount(2)->and($match['unmatched'])->toBe(5.0);
    });

    test('lots without a rest are skipped and decimals do not drift', function (): void {
        $match = (new FifoMatcher)->match([['id' => 'a', 'remaining' => 0.0], ['id' => 'b', 'remaining' => 0.1], ['id' => 'c', 'remaining' => 0.2]], 0.3);

        expect($match['allocations'])->toBe([['movement_id' => 'b', 'quantity' => 0.1], ['movement_id' => 'c', 'quantity' => 0.2]])->and($match['unmatched'])->toBe(0.0);
    });

    test('nothing is matched for a zero quantity', function (): void {
        expect((new FifoMatcher)->match([['id' => 'a', 'remaining' => 10.0]], 0.0))->toBe(['allocations' => [], 'unmatched' => 0.0]);
    });
});
