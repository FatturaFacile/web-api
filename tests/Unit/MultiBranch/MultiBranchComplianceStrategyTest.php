<?php

declare(strict_types=1);

use Modules\MultiBranch\Domain\Compliance\ChSuccursaleBurReeZefixStrategy;
use Modules\MultiBranch\Domain\Compliance\ComplianceStrategyResolver;
use Modules\MultiBranch\Domain\Compliance\ItUnitaLocaleReaSezionaliArt36Strategy;
use Modules\MultiBranch\Domain\Enums\BranchType;
use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;
use Modules\MultiBranch\Domain\Services\QrIbanValidator;

/** A valid Swiss QR-IBAN (QR-IID 30000) and an ordinary Swiss IBAN. */
const MB_QR_IBAN = 'CH4431999123000889012';
const MB_PLAIN_IBAN = 'CH9300762011623852957';

/**
 * @param  array<string, mixed>  $overrides
 * @return list<string>
 */
function mbCodes(array $issues): array
{
    return array_map(static fn (array $issue): string => $issue['code'], $issues);
}

test('the resolver picks the strategy from the country of the tenant', function (): void {
    $resolver = ComplianceStrategyResolver::default();

    expect($resolver->forCountry('CH'))->toBeInstanceOf(ChSuccursaleBurReeZefixStrategy::class)
        ->and($resolver->forCountry('li'))->toBeInstanceOf(ChSuccursaleBurReeZefixStrategy::class)
        ->and($resolver->forCountry('IT'))->toBeInstanceOf(ItUnitaLocaleReaSezionaliArt36Strategy::class)
        ->and($resolver->forCountry(null))->toBeInstanceOf(ItUnitaLocaleReaSezionaliArt36Strategy::class)
        ->and(FiscalJurisdiction::fromCountry('CH'))->toBe(FiscalJurisdiction::Ch);
});

test('the QR-IBAN validator accepts only CH / LI IBANs with a QR-IID from 30000 to 31999', function (): void {
    expect(QrIbanValidator::isQrIban(MB_QR_IBAN))->toBeTrue()
        ->and(QrIbanValidator::isQrIban('ch44 3199 9123 0008 8901 2'))->toBeTrue()
        ->and(QrIbanValidator::isQrIban(MB_PLAIN_IBAN))->toBeFalse()
        ->and(QrIbanValidator::isQrIban('CH4431999123000889013'))->toBeFalse()
        ->and(QrIbanValidator::isQrIban('IT60X0542811101000000123456'))->toBeFalse()
        ->and(QrIbanValidator::isIban(MB_PLAIN_IBAN))->toBeTrue();
});

test('a valid Swiss registered branch has no issue', function (): void {
    $strategy = new ChSuccursaleBurReeZefixStrategy;

    $issues = $strategy->validateBranch([
        'branch_type' => BranchType::RegisteredBranch->value,
        'canton_code' => 'TI',
        'default_language' => 'it',
        'address_country' => 'CH',
        'bur_ree_establishment_id' => 'CH-12345678',
        'zefix_branch_uid' => 'CHE-123.456.789',
        'qr_iban' => MB_QR_IBAN,
    ]);

    expect($issues)->toBe([]);
});

test('the Swiss rules reject a wrong canton, language, establishment number, UID and QR-IBAN', function (): void {
    $strategy = new ChSuccursaleBurReeZefixStrategy;

    expect(mbCodes($strategy->validateBranch(['branch_type' => 'RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA', 'canton_code' => 'XX', 'default_language' => 'it', 'bur_ree_establishment_id' => '123', 'zefix_branch_uid' => 'CHE-1', 'qr_iban' => MB_PLAIN_IBAN])))
        ->toBe(['canton_invalid', 'bur_ree_invalid', 'zefix_uid_invalid', 'qr_iban_invalid']);

    // Zurich is German speaking: Italian is not one of its languages.
    expect(mbCodes($strategy->validateBranch(['branch_type' => 'RetailStore', 'canton_code' => 'ZH', 'default_language' => 'it'])))->toBe(['language_not_cantonal']);
    expect($strategy->validateBranch(['branch_type' => 'RetailStore', 'canton_code' => 'BE', 'default_language' => 'fr']))->toBe([]);
    expect(mbCodes($strategy->validateBranch(['branch_type' => 'RetailStore', 'canton_code' => 'TI', 'default_language' => 'it', 'address_country' => 'IT'])))->toBe(['country_not_swiss']);
});

test('a registered Swiss branch needs the BUR / REE number and the ZEFIX UID', function (): void {
    $issues = (new ChSuccursaleBurReeZefixStrategy)->validateBranch(['branch_type' => 'RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA', 'canton_code' => 'GE', 'default_language' => 'fr']);

    expect(mbCodes($issues))->toBe(['bur_ree_required', 'zefix_uid_required']);
});

test('the Swiss strategy resolves the letterhead, the cantonal language and the QR-IBAN of the branch', function (): void {
    $letterhead = (new ChSuccursaleBurReeZefixStrategy)->resolveLetterhead([
        'name' => 'Succursale Lugano',
        'canton_code' => 'ti',
        'default_language' => 'de',
        'address_street' => 'Via Nassa 1',
        'address_postal_code' => '6900',
        'address_city' => 'Lugano',
        'bur_ree_establishment_id' => '12345678',
        'zefix_branch_uid' => 'CHE-123.456.789',
        'qr_iban' => 'ch44 3199 9123 0008 8901 2',
        'bank_account_id' => 'bank-1',
    ]);

    // German is not an official language of Ticino: the language falls back to Italian.
    expect($letterhead['language'])->toBe('it')
        ->and($letterhead['qr_iban'])->toBe(MB_QR_IBAN)
        ->and($letterhead['bank_account_id'])->toBe('bank-1')
        ->and($letterhead['header_html'])->toContain('Succursale Lugano')->toContain('6900 Lugano')
        ->and($letterhead['footer_html'])->toContain('CHE-123.456.789')->toContain('12345678')
        ->and($letterhead['registry']['canton'])->toBe('TI');

    $custom = (new ChSuccursaleBurReeZefixStrategy)->resolveLetterhead(['name' => 'X', 'canton_code' => 'ZH', 'default_language' => 'de', 'letterhead_header_html' => '<b>Mio</b>', 'letterhead_footer_html' => 'Piede']);

    expect($custom['header_html'])->toBe('<b>Mio</b>')->and($custom['footer_html'])->toBe('Piede');
});

test('the Swiss strategy knows neither separate activities nor internal transfer invoices', function (): void {
    $strategy = new ChSuccursaleBurReeZefixStrategy;

    expect(mbCodes($strategy->validateSequence(['document_type' => 'InternalTransferInvoice_Art36'], [], ['is_active' => true], [])))->toBe(['art36_not_applicable_ch', 'internal_transfer_not_applicable_ch'])
        ->and($strategy->documentTypeCode(SequenceDocumentType::SalesInvoice))->toBeNull();
});

test('a valid Italian local unit has no issue', function (): void {
    $issues = (new ItUnitaLocaleReaSezionaliArt36Strategy)->validateBranch([
        'branch_type' => BranchType::RegisteredBranch->value,
        'rea_office_province' => 'MI',
        'rea_local_unit_number' => '123456',
        'address_country' => 'IT',
        'default_language' => 'it',
    ]);

    expect($issues)->toBe([]);
});

test('the Italian rules need the REA province and unit number of a registered local unit and reject a wrong one', function (): void {
    $strategy = new ItUnitaLocaleReaSezionaliArt36Strategy;

    expect(mbCodes($strategy->validateBranch(['branch_type' => 'RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA'])))->toBe(['rea_province_required', 'rea_unit_required'])
        ->and(mbCodes($strategy->validateBranch(['branch_type' => 'RetailStore', 'rea_office_province' => 'ZZ', 'rea_local_unit_number' => 'A1'])))->toBe(['rea_province_invalid', 'rea_unit_invalid'])
        ->and($strategy->validateBranch(['branch_type' => 'WarehouseHub']))->toBe([])
        ->and(mbCodes($strategy->validateBranch(['branch_type' => 'WarehouseHub', 'address_country' => 'CH'])))->toBe(['country_not_italian']);
});

test('an Italian invoice sequence needs its own SDI series, distinct from the series already in use', function (): void {
    $strategy = new ItUnitaLocaleReaSezionaliArt36Strategy;
    $branch = ['separate_vat_activity_art36_id' => null];

    expect(mbCodes($strategy->validateSequence(['document_type' => 'SalesInvoice'], $branch, null, [])))->toBe(['sdi_series_required'])
        ->and(mbCodes($strategy->validateSequence(['document_type' => 'SalesInvoice', 'sdi_series_code' => 'MI 1'], $branch, null, [])))->toBe(['sdi_series_invalid'])
        ->and(mbCodes($strategy->validateSequence(['document_type' => 'SalesInvoice', 'sdi_series_code' => 'mi'], $branch, null, ['MI', 'RM'])))->toBe(['sdi_series_duplicate'])
        ->and($strategy->validateSequence(['document_type' => 'SalesInvoice', 'sdi_series_code' => 'MI'], $branch, null, ['RM']))->toBe([])
        // A delivery note carries no SDI series.
        ->and($strategy->validateSequence(['document_type' => 'DeliveryNote_DDT'], $branch, null, []))->toBe([]);
});

test('the sequences of a branch tied to a separate VAT activity belong to that activity (Art. 36)', function (): void {
    $strategy = new ItUnitaLocaleReaSezionaliArt36Strategy;
    $branch = ['separate_vat_activity_art36_id' => 'act-1'];

    expect(mbCodes($strategy->validateSequence(['document_type' => 'SalesInvoice', 'sdi_series_code' => 'A'], $branch, null, [])))->toBe(['art36_activity_required'])
        ->and(mbCodes($strategy->validateSequence(['document_type' => 'SalesInvoice', 'sdi_series_code' => 'A', 'separate_vat_activity_art36_id' => 'act-2'], $branch, ['is_active' => true], [])))->toBe(['art36_activity_branch_mismatch'])
        ->and($strategy->validateSequence(['document_type' => 'SalesInvoice', 'sdi_series_code' => 'A', 'separate_vat_activity_art36_id' => 'act-1'], $branch, ['is_active' => true], []))->toBe([])
        ->and(mbCodes($strategy->validateSequence(['document_type' => 'InternalTransferInvoice_Art36', 'sdi_series_code' => 'T'], ['separate_vat_activity_art36_id' => null], null, [])))->toBe(['art36_activity_required'])
        ->and(mbCodes($strategy->validateSequence(['document_type' => 'CreditNote', 'sdi_series_code' => 'N', 'separate_vat_activity_art36_id' => 'act-1'], $branch, ['is_active' => false], [])))->toBe(['art36_activity_inactive']);
});

test('the Italian strategy maps the sequence document types to the SDI document types and builds the REA footer', function (): void {
    $strategy = new ItUnitaLocaleReaSezionaliArt36Strategy;

    expect($strategy->documentTypeCode(SequenceDocumentType::SalesInvoice))->toBe('TD01')
        ->and($strategy->documentTypeCode(SequenceDocumentType::CreditNote))->toBe('TD04')
        ->and($strategy->documentTypeCode(SequenceDocumentType::InternalTransferInvoice))->toBe('TD27')
        ->and($strategy->documentTypeCode(SequenceDocumentType::PosReceipt))->toBeNull();

    $letterhead = $strategy->resolveLetterhead(['name' => 'Filiale Roma', 'rea_office_province' => 'rm', 'rea_local_unit_number' => '77', 'default_language' => 'it', 'address_city' => 'Roma']);

    expect($letterhead['footer_html'])->toBe('REA RM-77')->and($letterhead['registry']['rea'])->toBe('RM-77')->and($letterhead['qr_iban'])->toBeNull();
});
