<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use Modules\FiscalRetail\Models\DailyCorrispettivo;

/**
 * Enters the VAT summary of a Z closure in the corrispettivi register (Mod 029, `daily_corrispettivi`): one row per day, VAT rate and nature. The rows
 * the printers write carry the gateway `fiscal_printers`, so a second device closing the same day adds to them. A row that the commercial documents
 * already closed for that day (another gateway) is left as it is: those documents are the takings of the same till, counting them again would double
 * the register.
 */
final class CorrispettiviRegisterWriter
{
    public const string Gateway = 'fiscal_printers';

    public const string Status = 'registered';

    /**
     * @return string|null the id of the register row of the highest VAT rate of the closure, null when the closure has no VAT row
     */
    public function register(DailyCorrispettiviClosure $closure): ?string
    {
        $date = $closure->closure_date->toDateString();
        $firstId = null;

        foreach ($closure->total_vat_breakdown_json ?? [] as $index => $row) {
            $nature = (string) ($row['nature'] ?? '');
            $entry = DailyCorrispettivo::query()
                ->whereDate('business_date', $date)
                ->where('tax_rate', $row['rate'])
                ->where('vat_nature', $nature)
                ->first();

            if ($entry === null) {
                $entry = DailyCorrispettivo::query()->create([
                    'business_date' => $date,
                    'tax_rate' => $row['rate'],
                    'vat_nature' => $nature,
                    'sales_net' => $row['net'],
                    'sales_tax' => $row['vat'],
                    'sales_gross' => $row['gross'],
                    'voided_gross' => '0.00',
                    'returned_gross' => '0.00',
                    'total_net' => $row['net'],
                    'total_tax' => $row['vat'],
                    'total_gross' => $row['gross'],
                    'document_count' => $index === 0 ? $closure->receipts_count : 0,
                    'gateway' => self::Gateway,
                    'gateway_status' => self::Status,
                    'gateway_reference' => $closure->id,
                    'closed_at' => now(),
                ]);
            } elseif ($entry->gateway === self::Gateway) {
                $entry->forceFill([
                    'sales_net' => bcadd((string) $entry->sales_net, $row['net'], 2),
                    'sales_tax' => bcadd((string) $entry->sales_tax, $row['vat'], 2),
                    'sales_gross' => bcadd((string) $entry->sales_gross, $row['gross'], 2),
                    'total_net' => bcadd((string) $entry->total_net, $row['net'], 2),
                    'total_tax' => bcadd((string) $entry->total_tax, $row['vat'], 2),
                    'total_gross' => bcadd((string) $entry->total_gross, $row['gross'], 2),
                    'document_count' => $entry->document_count + ($index === 0 ? $closure->receipts_count : 0),
                ])->save();
            }

            $firstId ??= (string) $entry->id;
        }

        return $firstId;
    }
}
