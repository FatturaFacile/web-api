<?php

declare(strict_types=1);

use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\Services\ItalianVatDepartments;
use Modules\FiscalPrinters\Domain\Services\LotteryCode;
use Modules\FiscalPrinters\Domain\Services\SwissCashRounding;
use Modules\FiscalPrinters\Domain\Services\SwissUidMwst;
use Modules\FiscalPrinters\Domain\Services\TenderSplitter;
use Modules\FiscalPrinters\Domain\Services\VatBreakdownCalculator;
use Modules\FiscalPrinters\Domain\Strategies\ItalianRegistratoreTelematicoStrategy;
use Modules\FiscalPrinters\Domain\Strategies\SwissPosReceiptStrategy;
use Modules\FiscalPrinters\Domain\ValueObjects\OriginalReceiptReference;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptDraft;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptLine;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

function fpUnitLine(string $rate, string $price = '10.00', ?string $nature = null, string $quantity = '1', string $description = 'Item'): ReceiptLine
{
    return new ReceiptLine($description, $quantity, $price, $rate, $nature);
}

/**
 * @param  array<string, mixed>  $attributes
 */
function fpUnitDevice(string $country, array $attributes = []): FiscalPrinterDevice
{
    return new FiscalPrinterDevice(array_merge(['name' => 'Cassa 1', 'country_code' => $country], $attributes));
}

/**
 * A UID-MWST with the check digit computed for the first eight digits.
 */
function fpUid(string $eight): string
{
    $sum = 0;

    foreach ([5, 4, 3, 2, 7, 6, 5, 4] as $index => $weight) {
        $sum += (int) $eight[$index] * $weight;
    }

    $check = 11 - ($sum % 11);
    $digits = $eight.($check === 11 ? 0 : $check);

    return 'CHE-'.substr($digits, 0, 3).'.'.substr($digits, 3, 3).'.'.substr($digits, 6, 3).' MWST';
}

function fpFails(callable $callback, string $field, string $message): void
{
    try {
        $callback();
    } catch (FiscalComplianceException $e) {
        expect($e->errors())->toHaveKey($field)->and(implode(' ', $e->errors()[$field]))->toContain($message);

        return;
    }

    throw new RuntimeException('Expected a fiscal compliance error on '.$field);
}

test('the Swiss cash rounding goes to the nearest 5 Rappen and records the delta', function (): void {
    $rounding = new SwissCashRounding;

    foreach ([['12.30', '12.30', '0.00'], ['12.31', '12.30', '-0.01'], ['12.32', '12.30', '-0.02'], ['12.33', '12.35', '0.02'], ['12.34', '12.35', '0.01'], ['12.37', '12.35', '-0.02'], ['12.38', '12.40', '0.02'], ['0.02', '0.00', '-0.02'], ['0.03', '0.05', '0.02'], ['99.98', '100.00', '0.02']] as [$amount, $rounded, $delta]) {
        expect($rounding->round($amount))->toBe($rounded)->and($rounding->delta($amount))->toBe($delta);
    }
});

test('the Italian lottery code is exactly eight upper case letters or digits', function (): void {
    foreach (['ABCD1234', '12345678', 'ZZZZZZZZ'] as $valid) {
        expect(LotteryCode::isValid($valid))->toBeTrue();
    }

    foreach (['abcd1234', 'ABCD123', 'ABCD12345', 'ABCD-123', '', 'ABCD 123', 'ÀBCD1234'] as $invalid) {
        expect(LotteryCode::isValid($invalid))->toBeFalse();
    }

    fpFails(fn () => LotteryCode::assertValid('short'), 'lottery_code', '8');
});

test('the UID-MWST is checked with its modulus 11 check digit and written in canonical form', function (): void {
    expect(SwissUidMwst::normalize('CHE-109.322.551'))->toBe('CHE-109.322.551 MWST')
        ->and(SwissUidMwst::normalize(' che-109.322.551 tva '))->toBe('CHE-109.322.551 TVA')
        ->and(SwissUidMwst::normalize(fpUid('12345678')))->toBe(fpUid('12345678'))
        ->and(SwissUidMwst::normalize('CHE-109.322.552 MWST'))->toBeNull()
        ->and(SwissUidMwst::normalize('CHE109322551'))->toBeNull()
        ->and(SwissUidMwst::normalize('IT01234567890'))->toBeNull()
        ->and(SwissUidMwst::isValid('CHE-109.322.551 MWST'))->toBeTrue();
});

test('the tender is split between cash and electronic and always adds up to the total', function (): void {
    $splitter = new TenderSplitter;

    expect($splitter->split('50.00', null, null))->toBe(['cash' => '50.00', 'electronic' => '0.00'])
        ->and($splitter->split('50.00', '20', null))->toBe(['cash' => '20.00', 'electronic' => '30.00'])
        ->and($splitter->split('50.00', null, '50'))->toBe(['cash' => '0.00', 'electronic' => '50.00'])
        ->and($splitter->split('50.00', '12.50', '37.50'))->toBe(['cash' => '12.50', 'electronic' => '37.50']);

    fpFails(fn () => $splitter->split('50.00', '10', '10'), 'cash_amount', '50.00');
    fpFails(fn () => $splitter->split('50.00', '60', null), 'cash_amount', '50.00');
    fpFails(fn () => $splitter->split('50.00', '-5', null), 'cash_amount', 'negative');
});

test('the VAT breakdown groups lines by rate and nature, highest rate first', function (): void {
    $lines = [fpUnitLine('10', '10.00'), fpUnitLine('22', '10.00'), fpUnitLine('22', '5.00', quantity: '2'), fpUnitLine('0', '3.00', 'N4')];
    $rows = (new VatBreakdownCalculator)->calculate($lines, ItalianVatDepartments::natureOf(...), static fn (string $rate, ?string $nature): int => ItalianVatDepartments::departmentOf($rate, $nature, ItalianVatDepartments::Defaults));

    expect($rows)->toHaveCount(3)
        ->and($rows[0])->toMatchArray(['rate' => '22.00', 'nature' => null, 'department' => 1, 'net' => '20.00', 'vat' => '4.40', 'gross' => '24.40'])
        ->and($rows[1])->toMatchArray(['rate' => '10.00', 'department' => 2, 'net' => '10.00', 'vat' => '1.00', 'gross' => '11.00'])
        ->and($rows[2])->toMatchArray(['rate' => '0.00', 'nature' => 'N4', 'department' => 8, 'net' => '3.00', 'vat' => '0.00', 'gross' => '3.00'])
        ->and((new VatBreakdownCalculator)->total($lines))->toBe('38.40');
});

test('the Italian strategy maps VAT rates and natures to the RT departments', function (): void {
    $strategy = new ItalianRegistratoreTelematicoStrategy;
    $lines = [fpUnitLine('22'), fpUnitLine('10'), fpUnitLine('5'), fpUnitLine('4'), fpUnitLine('0', nature: 'N1'), fpUnitLine('0', nature: 'N2.2'), fpUnitLine('0', nature: 'N3'), fpUnitLine('0'), fpUnitLine('0', nature: 'N5'), fpUnitLine('0', nature: 'N6')];

    $prepared = $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, $lines), fpUnitDevice('IT', ['matricola_rt' => '99IEC000123']));

    expect($prepared->lineDepartments)->toBe([1, 2, 3, 4, 5, 6, 7, 8, 9, 10])
        ->and($prepared->cashRoundingDelta)->toBe('0.00')
        ->and($prepared->uidMwst)->toBeNull();

    $custom = $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('22')]), fpUnitDevice('IT', ['vat_department_mapping_json' => ['22' => 7]]));
    expect($custom->lineDepartments)->toBe([7]);

    fpFails(fn () => $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('21')]), fpUnitDevice('IT')), 'lines', '21');
    fpFails(fn () => $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('0', nature: 'N9')]), fpUnitDevice('IT')), 'lines', 'N9');
});

test('the Italian strategy splits cash and electronic payment and keeps the amounts exact', function (): void {
    $strategy = new ItalianRegistratoreTelematicoStrategy;
    $prepared = $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('22', '40.98')], electronicAmount: '30.00'), fpUnitDevice('IT'));

    expect($prepared->totalAmount)->toBe('50.00')->and($prepared->electronicAmount)->toBe('30.00')->and($prepared->cashAmount)->toBe('20.00')->and($prepared->cashRoundingDelta)->toBe('0.00');
});

test('the Italian lottery code needs an electronic payment and never goes on a void or a return', function (): void {
    $strategy = new ItalianRegistratoreTelematicoStrategy;
    $device = fpUnitDevice('IT');
    $sale = static fn (?string $lottery, ?string $electronic) => new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('22', '10.00')], null, $electronic, $lottery);

    expect($strategy->prepare($sale('ABCD1234', '12.20'), $device)->lotteryCode)->toBe('ABCD1234')
        ->and($strategy->prepare($sale(null, null), $device)->lotteryCode)->toBeNull();

    fpFails(fn () => $strategy->prepare($sale('abcd1234', '12.20'), $device), 'lottery_code', '8 upper case');
    fpFails(fn () => $strategy->prepare($sale('ABCD1234', null), $device), 'lottery_code', 'electronic payment');

    $reference = new OriginalReceiptReference('e1', '99IEC000123', '2027-01-18', 12, 23);
    fpFails(fn () => $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::ReturnReceipt, [fpUnitLine('22')], null, '12.20', 'ABCD1234', null, $reference), $device), 'lottery_code', 'void or a return');
});

test('a void or a return carries the matricola, date, Z number and number of the original receipt', function (): void {
    $strategy = new ItalianRegistratoreTelematicoStrategy;
    $device = fpUnitDevice('IT');
    $reference = new OriginalReceiptReference('e1', '99IEC000123', '2027-01-18', 12, 23);

    $void = $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::VoidReceipt, [fpUnitLine('22')], original: $reference), $device);
    $return = $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::ReturnReceipt, [fpUnitLine('22')], original: $reference), $device);

    expect($void->originalReferenceText)->toBe('VOID 0012 0023 18012027 99IEC000123')
        ->and($return->originalReferenceText)->toBe('REFUND 0012 0023 18012027 99IEC000123');

    fpFails(fn () => $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::VoidReceipt, [fpUnitLine('22')]), $device), 'original_emission_id', 'original receipt');
    fpFails(fn () => $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::VoidReceipt, [fpUnitLine('22')], original: new OriginalReceiptReference('e1', null, '2027-01-18', 12, 23)), $device), 'original_emission_id', 'serial number');
    fpFails(fn () => $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::VoidReceipt, [fpUnitLine('22')], original: new OriginalReceiptReference('e1', '99IEC000123', '2027-01-18', null, 23)), $device), 'original_emission_id', 'Z closure');
});

test('the customer tax id of an invoice request is a Codice Fiscale or a Partita IVA', function (): void {
    $strategy = new ItalianRegistratoreTelematicoStrategy;
    $draft = static fn (string $taxId) => new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('22')], customerTaxId: $taxId);

    expect($strategy->prepare($draft('rssmra80a01h501u'), fpUnitDevice('IT'))->customerTaxId)->toBe('RSSMRA80A01H501U')
        ->and($strategy->prepare($draft('01234567897'), fpUnitDevice('IT'))->customerTaxId)->toBe('01234567897');

    fpFails(fn () => $strategy->prepare($draft('12345'), fpUnitDevice('IT')), 'customer_tax_id', 'Codice Fiscale');
});

test('the Swiss strategy rounds only the cash share and keeps the card exact', function (): void {
    $strategy = new SwissPosReceiptStrategy;
    $device = fpUnitDevice('CH', ['uid_mwst' => fpUid('10932255')]);

    // 12.34 net at 8.1% is 13.34 gross: 5.00 by card, 8.34 in cash which rounds to 8.35.
    $mixed = $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('8.1', '12.34')], null, '5.00'), $device);
    expect($mixed->totalAmount)->toBe('13.34')->and($mixed->electronicAmount)->toBe('5.00')->and($mixed->cashAmount)->toBe('8.35')->and($mixed->cashRoundingDelta)->toBe('0.01');

    $card = $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('8.1', '12.34')], '0.00', '13.34'), $device);
    expect($card->electronicAmount)->toBe('13.34')->and($card->cashAmount)->toBe('0.00')->and($card->cashRoundingDelta)->toBe('0.00');

    $cash = $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('0', '12.32')]), $device);
    expect($cash->cashAmount)->toBe('12.30')->and($cash->cashRoundingDelta)->toBe('-0.02')->and($cash->totalAmount)->toBe('12.32');
});

test('the Swiss strategy writes the MWST breakdown with the UID-MWST', function (): void {
    $strategy = new SwissPosReceiptStrategy;
    $prepared = $strategy->prepare(
        new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('8.1', '100.00'), fpUnitLine('2.6', '100.00'), fpUnitLine('3.8', '100.00'), fpUnitLine('0', '10.00')]),
        fpUnitDevice('CH', ['uid_mwst' => 'che-109.322.551']),
    );

    expect($prepared->uidMwst)->toBe('CHE-109.322.551 MWST')
        ->and(array_column($prepared->vatBreakdown, 'rate'))->toBe(['8.10', '3.80', '2.60', '0.00'])
        ->and($prepared->vatBreakdown[0])->toMatchArray(['net' => '100.00', 'vat' => '8.10', 'gross' => '108.10', 'department' => null])
        ->and($prepared->vatBreakdown[1])->toMatchArray(['vat' => '3.80'])
        ->and($prepared->vatBreakdown[2])->toMatchArray(['vat' => '2.60'])
        ->and($prepared->vatBreakdown[3])->toMatchArray(['vat' => '0.00', 'gross' => '10.00'])
        ->and($prepared->totalAmount)->toBe('324.50');
});

test('the Swiss strategy refuses a missing or wrong UID-MWST, an unknown rate and a lottery code', function (): void {
    $strategy = new SwissPosReceiptStrategy;
    $draft = new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('8.1')]);

    fpFails(fn () => $strategy->prepare($draft, fpUnitDevice('CH')), 'uid_mwst', 'required');
    fpFails(fn () => $strategy->prepare($draft, fpUnitDevice('CH', ['uid_mwst' => 'CHE-109.322.552 MWST'])), 'uid_mwst', 'check digit');

    $device = fpUnitDevice('CH', ['uid_mwst' => fpUid('10932255')]);
    fpFails(fn () => $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('7.7')]), $device), 'lines', '7.7');
    fpFails(fn () => $strategy->prepare(new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [fpUnitLine('8.1')], lotteryCode: 'ABCD1234'), $device), 'lottery_code', 'Swiss');
});
