<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use Modules\CollectionRemittances\Domain\Enums\RTransaction;

/**
 * The return reason codes: ISO 20022 external reason codes used by SEPA R-transactions and camt.054 / pain.002, the CBI numeric causali of the Ri.Ba.
 * unpaid flows and the SIX LSV+ / BDD rejection codes, each mapped to its ISO equivalent. The labels live in the translation seeders under
 * `collections.reason.<code>`; the customer fault flag drives the credit rating and the penalty rebill, the retryable flag the re-presentation hint.
 */
final class ReasonCodeCatalog
{
    /**
     * ISO 20022 code => [customer fault, retryable].
     *
     * @var array<string, array{0: bool, 1: bool}>
     */
    public const array ISO = [
        'AM04' => [true, true],   // insufficient funds
        'MS02' => [true, false],  // refused by the debtor
        'MS03' => [true, false],  // reason not specified
        'MD01' => [true, false],  // no mandate
        'MD02' => [false, true],  // missing or incorrect mandatory mandate information
        'MD06' => [true, false],  // refund request by the end customer
        'MD07' => [true, false],  // debtor deceased
        'AC01' => [false, true],  // incorrect account number
        'AC04' => [true, false],  // closed account
        'AC06' => [true, true],   // blocked account
        'AG01' => [true, false],  // transaction forbidden
        'AG02' => [false, true],  // invalid bank operation code
        'AM05' => [false, false], // duplication
        'BE05' => [false, true],  // unrecognised initiating party
        'FF01' => [false, true],  // invalid file format
        'RR01' => [false, true],  // missing debtor account or identification
        'SL01' => [true, false],  // specific service offered by the debtor bank
        'SP01' => [true, false],  // payment stopped by the payer
        'SP02' => [true, false],  // previously stopped by the payer
        'NARR' => [true, false],  // narrative
    ];

    /**
     * CBI numeric causali of the Ri.Ba. return flow => ISO equivalent.
     *
     * @var array<string, string>
     */
    public const array CBI = [
        '01' => 'AM04', '02' => 'AC04', '03' => 'AC06', '04' => 'MS02', '05' => 'AG01',
        '06' => 'SP01', '07' => 'MD01', '08' => 'MS03', '09' => 'AC01', '10' => 'MD07',
        '11' => 'AM05', '12' => 'RR01', '13' => 'SL01', '14' => 'MD02',
    ];

    /**
     * SIX LSV+ / PostFinance BDD rejection codes => ISO equivalent.
     *
     * @var array<string, string>
     */
    public const array LSV = [
        '01' => 'AM04', '02' => 'AC04', '03' => 'MD01', '04' => 'MS02', '05' => 'AM05',
        '06' => 'AC01', '07' => 'SP01', '08' => 'AC06', '09' => 'MD06',
    ];

    /**
     * ISO code of a source code; unknown codes are kept as they come (`NARR` when empty).
     */
    public static function toIso(string $code, string $source): string
    {
        $code = strtoupper(trim($code));

        return match (strtoupper($source)) {
            'CBI' => self::CBI[$code] ?? ($code === '' ? 'NARR' : $code),
            'LSV' => self::LSV[$code] ?? ($code === '' ? 'NARR' : $code),
            default => $code === '' ? 'NARR' : $code,
        };
    }

    public static function isCustomerFault(string $isoCode): bool
    {
        return (self::ISO[strtoupper($isoCode)] ?? [true, false])[0];
    }

    public static function isRetryable(string $isoCode): bool
    {
        return (self::ISO[strtoupper($isoCode)] ?? [true, false])[1];
    }

    /**
     * The SEPA R-transaction a reason code points at when the file does not say it (a refund request is MD06, a stopped payment a revocation).
     */
    public static function rTransactionFor(string $isoCode, ?RTransaction $fallback = null): RTransaction
    {
        return match (strtoupper($isoCode)) {
            'MD06' => RTransaction::REFUND,
            'SP01', 'SP02' => RTransaction::REVOCATION,
            default => $fallback ?? RTransaction::RETURN,
        };
    }

    /**
     * Every code of the catalogue as rows for the reference seeder: source, code, ISO equivalent, label key, customer fault, retryable.
     *
     * @return list<array{source: string, code: string, iso_equivalent: string|null, label_key: string, is_customer_fault: bool, is_retryable: bool}>
     */
    public static function rows(): array
    {
        $rows = [];

        foreach (self::ISO as $code => [$fault, $retry]) {
            $rows[] = ['source' => 'ISO', 'code' => $code, 'iso_equivalent' => $code, 'label_key' => 'collections.reason.'.$code, 'is_customer_fault' => $fault, 'is_retryable' => $retry];
        }

        foreach (['CBI' => self::CBI, 'LSV' => self::LSV] as $source => $map) {
            foreach ($map as $code => $iso) {
                $rows[] = [
                    'source' => $source, 'code' => (string) $code, 'iso_equivalent' => $iso, 'label_key' => 'collections.reason.'.$iso,
                    'is_customer_fault' => self::isCustomerFault($iso), 'is_retryable' => self::isRetryable($iso),
                ];
            }
        }

        return $rows;
    }
}
