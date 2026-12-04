<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Services;

use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptLine;

/**
 * Maps the VAT of a receipt line to the department (reparto IVA) of the Registratore Telematico. The departments are programmed on the device, so each
 * device can carry its own mapping; the defaults are the usual factory layout: 22% 10% 5% 4% on departments 1 to 4 and the natures N1 to N6 on 5 to 10.
 */
final class ItalianVatDepartments
{
    /** @var array<int|string, int> */
    public const array Defaults = ['22' => 1, '10' => 2, '5' => 3, '4' => 4, 'N1' => 5, 'N2' => 6, 'N3' => 7, 'N4' => 8, 'N5' => 9, 'N6' => 10];

    /** @var list<string> */
    public const array Natures = ['N1', 'N2', 'N3', 'N4', 'N5', 'N6'];

    /** The nature a zero-rated line without one is booked under: exempt operation (esente, art. 10). */
    public const string DefaultNature = 'N4';

    /**
     * @param  array<string, int|string>|null  $custom  the mapping saved on the device
     * @return array<int|string, int>
     */
    public static function mapping(?array $custom): array
    {
        $mapping = self::Defaults;

        foreach ($custom ?? [] as $key => $department) {
            if (array_key_exists((string) $key, self::Defaults) && is_numeric($department) && (int) $department >= 1) {
                $mapping[(string) $key] = (int) $department;
            }
        }

        return $mapping;
    }

    /**
     * The nature of a line: N1 to N6 for a zero-rated line (sub-codes such as N2.2 belong to N2), nothing for a taxed one.
     *
     * @throws FiscalComplianceException
     */
    public static function natureOf(ReceiptLine $line): ?string
    {
        if (bccomp($line->taxRate, '0', 2) !== 0) {
            return null;
        }

        $nature = $line->vatNature === null ? self::DefaultNature : strtoupper(substr($line->vatNature, 0, 2));

        if (! in_array($nature, self::Natures, true)) {
            throw FiscalComplianceException::invalid('lines', 'unknown_vat_nature', ['nature' => (string) $line->vatNature]);
        }

        return $nature;
    }

    /**
     * @param  array<int|string, int>  $mapping
     *
     * @throws FiscalComplianceException
     */
    public static function departmentOf(string $rate, ?string $nature, array $mapping): int
    {
        if ($nature !== null) {
            return $mapping[$nature];
        }

        $key = rtrim(rtrim(bcadd($rate, '0', 2), '0'), '.');

        return $mapping[$key] ?? throw FiscalComplianceException::invalid('lines', 'unknown_vat_rate', ['rate' => $key]);
    }
}
