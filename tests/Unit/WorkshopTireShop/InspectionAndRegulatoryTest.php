<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Enums\TireCategory;
use Modules\WorkshopTireShop\Domain\Enums\VatRegime;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\Services\InspectionSchedule;
use Modules\WorkshopTireShop\Domain\Strategies\RegulatoryStrategyResolver;
use Modules\WorkshopTireShop\Domain\ValueObjects\PfuBracket;
use Modules\WorkshopTireShop\Domain\ValueObjects\TireLine;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleFacts;

require_once __DIR__.'/WtsUnitSupport.php';

function wtsFacts(string $registration, VehicleClass $class = VehicleClass::PASSENGER): VehicleFacts
{
    return new VehicleFacts($class, CarbonImmutable::parse($registration));
}

test('the Swiss MFK chain is 5-3-2 from the first registration', function (): void {
    $schedule = new InspectionSchedule(5, [3, 2]);
    $dates = array_map(static fn (CarbonImmutable $date): string => $date->toDateString(), $schedule->firstDates(CarbonImmutable::parse('2020-03-10'), 4));

    expect($dates)->toBe(['2025-03-10', '2028-03-10', '2030-03-10', '2032-03-10']);
});

test('the Swiss inspection due date is the first chain date on or after the reference date', function (): void {
    $facts = wtsFacts('2020-03-10');

    expect(wtsCh('2027-01-18')->inspectionDue($facts)?->toDateString())->toBe('2028-03-10')
        ->and(wtsCh('2020-01-01')->inspectionDue($facts)?->toDateString())->toBe('2025-03-10')
        ->and(wtsCh('2025-03-10')->inspectionDue($facts)?->toDateString())->toBe('2025-03-10')
        ->and(wtsCh('2025-03-11')->inspectionDue($facts)?->toDateString())->toBe('2028-03-10')
        ->and(wtsCh('2028-03-10')->inspectionDue($facts)?->toDateString())->toBe('2028-03-10')
        ->and(wtsCh('2028-03-11')->inspectionDue($facts)?->toDateString())->toBe('2030-03-10');
});

test('the Italian revisione chain is 4-2', function (): void {
    $facts = wtsFacts('2020-03-10');

    expect(wtsIt('2020-06-01')->inspectionDue($facts)?->toDateString())->toBe('2024-03-10')
        ->and(wtsIt('2027-01-18')->inspectionDue($facts)?->toDateString())->toBe('2028-03-10')
        ->and(wtsIt('2026-03-10')->inspectionDue($facts)?->toDateString())->toBe('2026-03-10')
        ->and(wtsIt('2026-03-11')->inspectionDue($facts)?->toDateString())->toBe('2028-03-10');
});

test('a registration on 29 February falls on 28 February in the years without a leap day and does not drift', function (): void {
    $facts = wtsFacts('2020-02-29');

    expect(wtsCh('2025-03-01')->inspectionDue($facts)?->toDateString())->toBe('2028-02-29')
        ->and(wtsCh('2020-03-01')->inspectionDue($facts)?->toDateString())->toBe('2025-02-28')
        ->and(wtsCh('2028-03-01')->inspectionDue($facts)?->toDateString())->toBe('2030-02-28')
        ->and(wtsIt('2020-03-01')->inspectionDue($facts)?->toDateString())->toBe('2024-02-29')
        ->and(wtsIt('2024-03-01')->inspectionDue($facts)?->toDateString())->toBe('2026-02-28');
});

test('commercial and special classes follow the configurable override and an unknown first registration has no date', function (): void {
    expect(wtsCh('2027-01-18')->inspectionDue(wtsFacts('2024-06-15', VehicleClass::COMMERCIAL))?->toDateString())->toBe('2027-06-15')
        ->and(wtsIt('2027-01-18')->inspectionDue(wtsFacts('2024-06-15', VehicleClass::SPECIAL))?->toDateString())->toBe('2027-06-15')
        ->and(wtsCh()->inspectionDue(new VehicleFacts(VehicleClass::PASSENGER, null)))->toBeNull();
});

test('the inspection rule indicator keys follow the country and the class', function (): void {
    expect(wtsCh()->inspectionRuleLabelKey())->toBe('workshopTireShop.rule.ch_mfk_5_3_2')
        ->and(wtsIt()->inspectionRuleLabelKey())->toBe('workshopTireShop.rule.it_revisione_4_2')
        ->and(wtsCh()->inspectionRuleCode(VehicleClass::COMMERCIAL))->toBe('ch_mfk_annual')
        ->and(wtsIt()->inspectionRuleCode(VehicleClass::SPECIAL))->toBe('it_revisione_annual');
});

test('the Swiss type approval validator is tolerant and normalises', function (): void {
    $ch = wtsCh();

    expect($ch->parseTypeApproval('1234')->kind)->toBe('swiss_tg_numeric')
        ->and($ch->parseTypeApproval(' 12 34 ')->normalized)->toBe('1234')
        ->and($ch->parseTypeApproval('1ab234')->kind)->toBe('swiss_tg_alphanumeric')
        ->and($ch->parseTypeApproval('AB-CD12')->normalized)->toBe('ABCD12')
        ->and($ch->parseTypeApproval('e1*2007/46*0123*05')->kind)->toBe('eu_wvta')
        ->and($ch->parseTypeApproval('e1*2007/46*0123*05')->normalized)->toBe('E1*2007/46*0123*05')
        ->and($ch->parseTypeApproval('')->issues)->toBe(['type_approval.empty'])
        ->and($ch->parseTypeApproval('AB1')->issues)->toBe(['type_approval.too_short'])
        ->and($ch->parseTypeApproval('ABCD')->issues)->toBe(['type_approval.no_digit'])
        ->and($ch->parseTypeApproval('AB#12')->issues)->toBe(['type_approval.invalid_characters'])
        ->and($ch->parseTypeApproval('ABCDEFGH12345')->issues)->toBe(['type_approval.too_long'])
        ->and($ch->parseTypeApproval('1ab234')->valid)->toBeTrue()
        ->and($ch->parseTypeApproval('ABCD')->valid)->toBeFalse();
});

test('the Italian homologation number accepts the European format and national codes', function (): void {
    $it = wtsIt();

    expect($it->parseTypeApproval('e3*2007/46*0123*07')->kind)->toBe('eu_wvta')
        ->and($it->parseTypeApproval('AB12/34')->kind)->toBe('it_omologazione')
        ->and($it->parseTypeApproval('AB1')->issues)->toBe(['type_approval.too_short'])
        ->and($it->parseTypeApproval('AB 12 #')->issues)->toBe(['type_approval.invalid_characters']);
});

test('the PFU contribution is mapped from the weight of each new tire to its bracket, one line per bracket', function (): void {
    $lines = wtsIt()->invoiceLines([
        new TireLine(2, 8.5, TireCategory::PASSENGER),
        new TireLine(2, 9.0, TireCategory::PASSENGER),
        new TireLine(4, 2.5, TireCategory::MOTORCYCLE),
    ]);

    expect($lines)->toHaveCount(2)
        ->and($lines[0]->code)->toBe('PFU')
        ->and($lines[0]->descriptionKey)->toBe('invoice.pfu_line')
        ->and($lines[0]->descriptionParams)->toBe(['weight_range' => '7.00-12.00'])
        ->and($lines[0]->quantity)->toBe(4)
        ->and($lines[0]->unitPrice)->toBe('2.87')
        ->and($lines[0]->vatRate)->toBe('22.00')
        ->and($lines[1]->quantity)->toBe(4)
        ->and($lines[1]->unitPrice)->toBe('0.46');
});

test('the PFU bracket boundaries are (min, max] and the first bracket includes zero', function (): void {
    expect(wtsIt()->invoiceLines([new TireLine(1, 7.0, TireCategory::PASSENGER)])[0]->unitPrice)->toBe('1.56')
        ->and(wtsIt()->invoiceLines([new TireLine(1, 7.01, TireCategory::PASSENGER)])[0]->unitPrice)->toBe('2.87')
        ->and(wtsIt()->invoiceLines([new TireLine(1, 3.0, TireCategory::PASSENGER)])[0]->unitPrice)->toBe('0.46')
        ->and(wtsIt()->invoiceLines([new TireLine(1, 0.0, TireCategory::PASSENGER)])[0]->unitPrice)->toBe('0.46');
});

test('used tires and empty quantities carry no PFU and a weight outside every bracket is refused', function (): void {
    expect(wtsIt()->invoiceLines([new TireLine(4, 8.5, TireCategory::PASSENGER, false), new TireLine(0, 8.5, TireCategory::PASSENGER)]))->toBe([]);

    expect(fn () => wtsIt()->invoiceLines([new TireLine(1, 600.0, TireCategory::TRUCK)]))->toThrow(WorkshopTireShopException::class);
});

test('the PFU VAT regime comes from the bracket row', function (): void {
    $tariffs = wtsTariffs([new PfuBracket('PFU_X', 0.0, 20.0, '3.00', VatRegime::EXEMPT)]);

    expect(wtsIt('2027-01-18', $tariffs)->invoiceLines([new TireLine(1, 8.0, TireCategory::PASSENGER)])[0]->vatRate)->toBe('0.00');
});

test('the Swiss vRG line is generated per tire category at the Swiss VAT rate', function (): void {
    $lines = wtsCh()->invoiceLines([
        new TireLine(4, 8.5, TireCategory::PASSENGER),
        new TireLine(2, 3.0, TireCategory::MOTORCYCLE),
        new TireLine(2, 8.5, TireCategory::PASSENGER),
        new TireLine(4, 8.5, TireCategory::PASSENGER, false),
    ]);

    expect($lines)->toHaveCount(2)
        ->and($lines[0]->code)->toBe('VRG')
        ->and($lines[0]->descriptionParams)->toBe(['category' => 'passenger'])
        ->and($lines[0]->quantity)->toBe(6)
        ->and($lines[0]->unitPrice)->toBe('3.00')
        ->and($lines[0]->vatRate)->toBe('8.10')
        ->and($lines[1]->descriptionParams)->toBe(['category' => 'motorcycle'])
        ->and($lines[1]->unitPrice)->toBe('1.50');

    expect(fn () => wtsCh()->invoiceLines([new TireLine(1, 40.0, TireCategory::TRUCK)]))->toThrow(WorkshopTireShopException::class);
});

test('the resolver picks the strategy by country and falls back to the company then the default country', function (): void {
    $resolver = new RegulatoryStrategyResolver([wtsCh(), wtsIt()], CountryCode::CH);

    expect($resolver->forCountry('IT')->country())->toBe(CountryCode::IT)
        ->and($resolver->forCountry('it')->country())->toBe(CountryCode::IT)
        ->and($resolver->forCountry('FR', 'IT')->country())->toBe(CountryCode::IT)
        ->and($resolver->forCountry(null, null)->country())->toBe(CountryCode::CH)
        ->and($resolver->forInspection('CH', 'IT')->country())->toBe(CountryCode::CH)
        ->and($resolver->forInvoicing(null, 'IT')->country())->toBe(CountryCode::IT);
});
