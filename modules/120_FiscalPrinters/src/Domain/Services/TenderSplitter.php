<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Services;

use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;

/**
 * Splits the total of a receipt between cash (Contanti) and electronic payment. A tender that is not given is the remainder of the total, and with
 * neither the whole total is cash. The two always add up to the total, to the cent.
 */
final class TenderSplitter
{
    /**
     * @return array{cash: string, electronic: string}
     *
     * @throws FiscalComplianceException
     */
    public function split(string $total, ?string $cash, ?string $electronic): array
    {
        $cash = $cash === null ? null : bcround($cash, 2);
        $electronic = $electronic === null ? null : bcround($electronic, 2);

        foreach ([$cash, $electronic] as $amount) {
            if ($amount !== null && bccomp($amount, '0', 2) < 0) {
                throw FiscalComplianceException::invalid('cash_amount', 'tender_negative');
            }
        }

        if ($cash === null && $electronic === null) {
            return ['cash' => $total, 'electronic' => '0.00'];
        }

        $cash ??= bcsub($total, (string) $electronic, 2);
        $electronic ??= bcsub($total, $cash, 2);

        if (bccomp($cash, '0', 2) < 0 || bccomp($electronic, '0', 2) < 0 || bccomp(bcadd($cash, $electronic, 2), $total, 2) !== 0) {
            throw FiscalComplianceException::invalid('cash_amount', 'tender_mismatch', ['total' => $total]);
        }

        return ['cash' => $cash, 'electronic' => $electronic];
    }
}
