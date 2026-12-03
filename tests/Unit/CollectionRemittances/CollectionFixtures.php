<?php

declare(strict_types=1);

use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\SchemeType;
use Modules\CollectionRemittances\Domain\Services\QrrReference;

const CR_CREDITOR_IBAN_IT = 'IT60X0542811101000000123456';
const CR_CREDITOR_ID_IT = 'IT86ZZZ01234567890';
const CR_DEBTOR_IBAN_DE = 'DE89370400440532013000';
const CR_DEBTOR_IBAN_CH = 'CH9300762011623852957';

/**
 * Context of a batch of an Italian company on the given type.
 *
 * @param  array<string, mixed>  $overrides
 */
function crContext(BatchType $type = BatchType::CBI_RIBA, array $overrides = []): RemittanceContext
{
    return new RemittanceContext(...array_merge([
        'batchType' => $type,
        'accountingMode' => $type->defaultAccountingMode(),
        'batchNumber' => 7,
        'remittanceDate' => '2027-03-01',
        'executionDate' => '2027-03-05',
        'currency' => 'EUR',
        'creditorName' => 'Alfa Servizi Srl',
        'creditorIban' => CR_CREDITOR_IBAN_IT,
        'creditorFiscalId' => 'IT01234567890',
        'creditorCountry' => 'IT',
        'creditorBic' => 'BCITITMM',
        'creditorIdentifier' => CR_CREDITOR_ID_IT,
        'siaCode' => 'A1B2C',
        'creditorAbi' => '05428',
        'creditorCab' => '11101',
        'creditorAccountNumber' => '000000123456',
        'creditorStreet' => 'Via Roma 1',
        'creditorPostalCode' => '20100',
        'creditorCity' => 'Milano',
        'advancePercentage' => '80.00',
        'advanceAmount' => '80.00',
        'factorName' => 'Factor Spa',
        'factorIban' => 'IT60X0542811101000000123456',
        'generatedAt' => '2027-03-01 10:00:00',
    ], $overrides));
}

/**
 * One receivable line.
 *
 * @param  array<string, mixed>  $overrides
 */
function crLine(array $overrides = []): RemittanceLine
{
    return new RemittanceLine(...array_merge([
        'itemId' => 'inst-1',
        'endToEndId' => '0007000001',
        'amount' => '100.00',
        'dueDate' => '2027-04-10',
        'debtorName' => 'Rossi Mario Snc',
        'debtorFiscalId' => 'RSSMRA80A01H501U',
        'debtorIban' => CR_CREDITOR_IBAN_IT,
        'invoiceReference' => 'FT-2027-001',
        'invoiceDate' => '2027-02-10',
        'debtorBic' => 'BCITITMM',
        'debtorStreet' => 'Via Verdi 5',
        'debtorPostalCode' => '00100',
        'debtorCity' => 'Roma',
        'debtorProvince' => 'RM',
        'debtorCountry' => 'IT',
        'debtorAbi' => '05428',
        'debtorCab' => '11101',
    ], $overrides));
}

/**
 * A SEPA direct debit line with its mandate.
 *
 * @param  array<string, mixed>  $overrides
 */
function crSddLine(array $overrides = []): RemittanceLine
{
    return crLine(array_merge([
        'endToEndId' => 'B000007-0001-abcd1234',
        'debtorIban' => CR_DEBTOR_IBAN_DE,
        'mandateReference' => 'UMR-2027-000001',
        'mandateSignedAt' => '2027-01-15',
        'sequenceType' => MandateSequenceType::FRST,
        'scheme' => SchemeType::SEPA_SDD_CORE,
    ], $overrides));
}

/**
 * A Swiss LSV+ line with a valid 27 digit QR reference.
 *
 * @param  array<string, mixed>  $overrides
 */
function crSwissLine(array $overrides = []): RemittanceLine
{
    return crLine(array_merge([
        'endToEndId' => 'B000007-0001-abcd1234',
        'debtorIban' => CR_DEBTOR_IBAN_CH,
        'debtorAbi' => null,
        'debtorCab' => null,
        'debtorCountry' => 'CH',
        'mandateReference' => 'UMR-2027-000002',
        'mandateSignedAt' => '2027-01-15',
        'sequenceType' => MandateSequenceType::RCUR,
        'scheme' => SchemeType::CH_LSV_PLUS,
        'qrrReference' => QrrReference::build('', '1234567890'),
    ], $overrides));
}
