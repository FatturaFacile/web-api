<?php

declare(strict_types=1);

use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\RTransaction;
use Modules\CollectionRemittances\Domain\Enums\TrafficLight;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator;
use Modules\CollectionRemittances\Domain\Services\BankingIdentifiers;
use Modules\CollectionRemittances\Domain\Services\QrrReference;
use Modules\CollectionRemittances\Domain\Services\ReasonCodeCatalog;
use Modules\CollectionRemittances\Domain\Strategies\BankingCollectionStrategyResolver;
use Modules\CollectionRemittances\Domain\Strategies\ChLsvPlusBddFactoringStrategy;
use Modules\CollectionRemittances\Domain\Strategies\ItCbiRiBaSepaSddAssifactStrategy;

test('the IBAN check accepts valid IBANs of Italy, Germany and Switzerland and refuses a wrong check digit or a typo', function (): void {
    expect(BankingIdentifiers::isValidIban('IT60 X054 2811 1010 0000 0123 456'))->toBeTrue()
        ->and(BankingIdentifiers::isValidIban('DE89370400440532013000'))->toBeTrue()
        ->and(BankingIdentifiers::isValidIban('CH9300762011623852957'))->toBeTrue()
        ->and(BankingIdentifiers::isValidIban('IT61X0542811101000000123456'))->toBeFalse()
        ->and(BankingIdentifiers::isValidIban('IT60X0542811101000000123457'))->toBeFalse()
        ->and(BankingIdentifiers::isValidIban('not an iban'))->toBeFalse();
});

test('the BIC accepts 8 and 11 characters only', function (): void {
    expect(BankingIdentifiers::isValidBic('BCITITMM'))->toBeTrue()
        ->and(BankingIdentifiers::isValidBic('bcititmm100'))->toBeTrue()
        ->and(BankingIdentifiers::isValidBic('BCITITM'))->toBeFalse()
        ->and(BankingIdentifiers::isValidBic('1234ITMM'))->toBeFalse();
});

test('the SEPA creditor identifier is checked with its mod 97 check digits', function (): void {
    expect(BankingIdentifiers::isValidSepaCreditorId('IT86ZZZ01234567890'))->toBeTrue()
        ->and(BankingIdentifiers::isValidSepaCreditorId('IT87ZZZ01234567890'))->toBeFalse()
        ->and(BankingIdentifiers::isValidSepaCreditorId('IT86'))->toBeFalse();
});

test('ABI and CAB are read from an Italian IBAN and the clearing number from a Swiss one', function (): void {
    expect(BankingIdentifiers::abiCabFromIban('IT60X0542811101000000123456'))->toBe(['abi' => '05428', 'cab' => '11101'])
        ->and(BankingIdentifiers::abiCabFromIban('DE89370400440532013000'))->toBeNull()
        ->and(BankingIdentifiers::accountFromIban('IT60X0542811101000000123456'))->toBe('000000123456')
        ->and(BankingIdentifiers::swissClearingFromIban('CH9300762011623852957'))->toBe('00762')
        ->and(BankingIdentifiers::isQrIban('CH4431999123000889012'))->toBeTrue()
        ->and(BankingIdentifiers::isQrIban('CH9300762011623852957'))->toBeFalse();
});

test('the QR reference carries the modulo 10 recursive check digit', function (): void {
    // The SIX example reference: body 21000000000313947143000901, check digit 7.
    expect(QrrReference::checkDigit('21000000000313947143000901'))->toBe(7)
        ->and(QrrReference::isValid('210000000003139471430009017'))->toBeTrue()
        ->and(QrrReference::isValid('210000000003139471430009018'))->toBeFalse()
        ->and(QrrReference::isValid('12345'))->toBeFalse();

    $reference = QrrReference::build('77', '123456');

    expect($reference)->toHaveLength(27)
        ->and(QrrReference::isValid($reference))->toBeTrue()
        ->and(QrrReference::format('210000000003139471430009017'))->toBe('21 00000 00003 13947 14300 09017');
});

test('the QR reference refuses a body that is not numeric or too long', function (): void {
    expect(fn () => QrrReference::checkDigit('12A'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => QrrReference::build(str_repeat('1', 20), str_repeat('2', 10)))->toThrow(InvalidArgumentException::class);
});

test('the advance, the interest and the utilisation use exact decimals', function (): void {
    expect(AdvanceCalculator::advance('1000.00', '80'))->toBe('800.00')
        ->and(AdvanceCalculator::advance('33.33', '80'))->toBe('26.66')
        ->and(AdvanceCalculator::halfUp('0.005'))->toBe('0.01')
        // 800 x 6% x 90 / 360 = 12.00 on the EUR basis (360); the CHF basis is 365.
        ->and(AdvanceCalculator::interest('800.00', '6', '2027-03-05', '2027-06-03', 'EUR'))->toBe('12.00')
        ->and(AdvanceCalculator::interest('800.00', '6', '2027-03-05', '2027-06-03', 'CHF'))->toBe('11.84')
        ->and(AdvanceCalculator::interest('800.00', '6', '2027-03-05', '2027-03-01', 'EUR'))->toBe('0.00')
        ->and(AdvanceCalculator::utilizationPercentage('50000.00', '100000.00'))->toBe(50.0)
        ->and(AdvanceCalculator::utilizationPercentage('10.00', '0.00'))->toBe(0.0);
});

test('the traffic light turns amber from 70 percent and red from 90 percent', function (): void {
    expect(TrafficLight::forPercentage(69.9))->toBe(TrafficLight::GREEN)
        ->and(TrafficLight::forPercentage(70.0))->toBe(TrafficLight::AMBER)
        ->and(TrafficLight::forPercentage(89.9))->toBe(TrafficLight::AMBER)
        ->and(TrafficLight::forPercentage(90.0))->toBe(TrafficLight::RED);
});

test('the mandate sequence moves from FRST to RCUR and one-off or final mandates close', function (): void {
    expect(MandateSequenceType::FRST->afterCollection())->toBe(MandateSequenceType::RCUR)
        ->and(MandateSequenceType::RCUR->afterCollection())->toBe(MandateSequenceType::RCUR)
        ->and(MandateSequenceType::OOFF->closesMandate())->toBeTrue()
        ->and(MandateSequenceType::FNAL->closesMandate())->toBeTrue()
        ->and(MandateSequenceType::RCUR->closesMandate())->toBeFalse();
});

test('CBI causali and LSV+ codes map to their ISO 20022 equivalent', function (): void {
    expect(ReasonCodeCatalog::toIso('01', 'CBI'))->toBe('AM04')
        ->and(ReasonCodeCatalog::toIso('02', 'CBI'))->toBe('AC04')
        ->and(ReasonCodeCatalog::toIso('03', 'LSV'))->toBe('MD01')
        ->and(ReasonCodeCatalog::toIso('ms02', 'ISO'))->toBe('MS02')
        ->and(ReasonCodeCatalog::toIso('', 'ISO'))->toBe('NARR')
        ->and(ReasonCodeCatalog::toIso('99', 'CBI'))->toBe('99')
        ->and(ReasonCodeCatalog::isCustomerFault('AM04'))->toBeTrue()
        ->and(ReasonCodeCatalog::isCustomerFault('MD02'))->toBeFalse()
        ->and(ReasonCodeCatalog::isRetryable('AM04'))->toBeTrue()
        ->and(ReasonCodeCatalog::rTransactionFor('MD06'))->toBe(RTransaction::REFUND)
        ->and(ReasonCodeCatalog::rTransactionFor('SP01'))->toBe(RTransaction::REVOCATION)
        ->and(ReasonCodeCatalog::rTransactionFor('AM04'))->toBe(RTransaction::RETURN);
});

test('the catalogue lists every ISO code and the CBI and LSV codes with their ISO equivalent', function (): void {
    $rows = collect(ReasonCodeCatalog::rows());

    expect($rows->where('source', 'ISO')->pluck('code')->all())->toContain('AM04', 'MS02', 'MS03', 'MD01', 'MD02', 'MD06', 'AC04', 'AC06', 'AG01', 'SL01')
        ->and($rows->where('source', 'CBI')->every(fn (array $row): bool => $row['iso_equivalent'] !== null && isset(ReasonCodeCatalog::ISO[$row['iso_equivalent']])))->toBeTrue()
        ->and($rows->where('source', 'LSV')->every(fn (array $row): bool => isset(ReasonCodeCatalog::ISO[$row['iso_equivalent']])))->toBeTrue();
});

test('the resolver picks the strategy by the country of the company and the batch type', function (): void {
    $resolver = new BankingCollectionStrategyResolver;

    expect($resolver->resolve('IT', BatchType::CBI_RIBA))->toBeInstanceOf(ItCbiRiBaSepaSddAssifactStrategy::class)
        ->and($resolver->resolve('IT', BatchType::SEPA_SDD_PAIN_008))->toBeInstanceOf(ItCbiRiBaSepaSddAssifactStrategy::class)
        ->and($resolver->resolve('IT', BatchType::FACTORING_PRO_SOLUTO))->toBeInstanceOf(ItCbiRiBaSepaSddAssifactStrategy::class)
        ->and($resolver->resolve('CH', BatchType::CH_LSV_PLUS))->toBeInstanceOf(ChLsvPlusBddFactoringStrategy::class)
        ->and($resolver->resolve('li', BatchType::CH_POSTFINANCE_BDD))->toBeInstanceOf(ChLsvPlusBddFactoringStrategy::class)
        ->and($resolver->resolve('CH', BatchType::FACTORING_PRO_SOLVENDO))->toBeInstanceOf(ChLsvPlusBddFactoringStrategy::class)
        ->and($resolver->resolveForFormat('IT', 'cbi'))->toBeInstanceOf(ItCbiRiBaSepaSddAssifactStrategy::class)
        ->and($resolver->resolveForFormat('CH', 'lsv'))->toBeInstanceOf(ChLsvPlusBddFactoringStrategy::class)
        ->and($resolver->typesFor('CH'))->not->toContain(BatchType::CBI_RIBA)
        ->and($resolver->typesFor('IT'))->not->toContain(BatchType::CH_LSV_PLUS);
});

test('the resolver refuses a type the country cannot generate and a return format it cannot read', function (): void {
    $resolver = new BankingCollectionStrategyResolver;

    expect(fn () => $resolver->resolve('CH', BatchType::CBI_RIBA))->toThrow(CollectionException::class)
        ->and(fn () => $resolver->resolve('IT', BatchType::CH_LSV_PLUS))->toThrow(CollectionException::class)
        ->and(fn () => $resolver->resolveForFormat('IT', 'lsv'))->toThrow(CollectionException::class);
});
