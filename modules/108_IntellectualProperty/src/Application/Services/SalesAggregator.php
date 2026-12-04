<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Services;

use App\Enums\InvoiceStatus;
use App\Models\Contact;
use App\Models\Product;
use Carbon\CarbonInterface;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesInvoiceItem;

/**
 * Sales of the ERP for a set of catalog SKUs in a period: posted invoices of the agreement currency (credit notes are the returns), the unconditional line
 * discounts, the freight charge lines of the invoices that sell a covered SKU, the units and the customer territories (country of the customer).
 * Invoices in another currency are not converted: they are counted in `skipped_other_currency` so the statement shows what it left out.
 */
final class SalesAggregator
{
    /**
     * @param  list<string>  $skus
     * @param  list<string>  $territories  ISO country codes of the customers; empty = every territory
     * @return array{gross: float, returns: float, discounts: float, freight: float, units: float, invoices: int, skipped_other_currency: int, by_sku: array<string, array{gross: float, units: float}>}
     */
    public function aggregate(array $skus, array $territories, string $currency, CarbonInterface $from, CarbonInterface $to): array
    {
        $empty = ['gross' => 0.0, 'returns' => 0.0, 'discounts' => 0.0, 'freight' => 0.0, 'units' => 0.0, 'invoices' => 0, 'skipped_other_currency' => 0, 'by_sku' => []];

        if ($skus === []) {
            return $empty;
        }

        $productIds = Product::query()->whereIn('sku', $skus)->pluck('sku', 'id')->all();

        if ($productIds === []) {
            return $empty;
        }

        $territories = array_map('strtoupper', $territories);
        $items = SalesInvoiceItem::query()
            ->whereIn('product_id', array_keys($productIds))
            ->whereHas('invoice', function ($invoice) use ($from, $to, $territories): void {
                $invoice->where('status', InvoiceStatus::Posted->value)
                    ->whereIn('invoice_type', ['standard', 'debit_note', 'credit_note'])
                    ->whereBetween('date', [$from->toDateString(), $to->toDateString()]);

                if ($territories !== []) {
                    $invoice->whereIn('contact_id', Contact::query()->whereIn('country', $territories)->select('id'));
                }
            })
            ->get();
        $invoices = SalesInvoice::query()->whereIn('id', $items->pluck('invoice_id')->unique()->all())->get(['id', 'invoice_type', 'currency'])->keyBy('id');

        $result = $empty;
        $invoiceIds = [];

        foreach ($items as $item) {
            $invoice = $invoices->get($item->invoice_id);

            if ($invoice === null) {
                continue;
            }

            if (strtoupper((string) $invoice->currency) !== strtoupper($currency)) {
                $result['skipped_other_currency']++;

                continue;
            }

            $sku = (string) ($productIds[$item->product_id] ?? '');
            $quantity = (float) $item->quantity;
            $lineGross = $quantity * (float) $item->unit_price;
            $lineNet = (float) $item->line_total;
            $invoiceIds[(string) $invoice->id] = true;

            if ($invoice->invoice_type === 'credit_note') {
                $result['returns'] += abs($lineNet);
                $result['units'] -= abs($quantity);
                $result['by_sku'][$sku]['units'] = ($result['by_sku'][$sku]['units'] ?? 0.0) - abs($quantity);

                continue;
            }

            $result['gross'] += $lineGross;
            $result['discounts'] += max(0.0, $lineGross - $lineNet);
            $result['units'] += $quantity;
            $result['by_sku'][$sku] = [
                'gross' => ($result['by_sku'][$sku]['gross'] ?? 0.0) + $lineGross,
                'units' => ($result['by_sku'][$sku]['units'] ?? 0.0) + $quantity,
            ];
        }

        $result['freight'] = $invoiceIds === [] ? 0.0 : (float) SalesInvoiceItem::query()
            ->whereIn('invoice_id', array_keys($invoiceIds))
            ->whereNotNull('product_charge_type_id')
            ->whereHas('invoice', fn ($invoice) => $invoice->where('invoice_type', '!=', 'credit_note'))
            ->sum('line_total');

        $result['invoices'] = count($invoiceIds);

        foreach (['gross', 'returns', 'discounts', 'freight', 'units'] as $key) {
            $result[$key] = round($result[$key], $key === 'units' ? 4 : 2);
        }

        return $result;
    }

    /**
     * Net revenue (line totals of posted standard invoices) of the SKUs in the period, per invoice currency.
     *
     * @param  list<string>  $skus
     * @return array<string, float>
     */
    public function revenueByCurrency(array $skus, CarbonInterface $from, CarbonInterface $to): array
    {
        if ($skus === []) {
            return [];
        }

        $productIds = Product::query()->whereIn('sku', $skus)->pluck('id')->all();

        if ($productIds === []) {
            return [];
        }

        $revenue = [];
        $currencies = SalesInvoice::query()->where('status', InvoiceStatus::Posted->value)->whereIn('invoice_type', ['standard', 'debit_note'])
            ->whereBetween('date', [$from->toDateString(), $to->toDateString()])->pluck('currency', 'id')->all();

        SalesInvoiceItem::query()
            ->whereIn('product_id', $productIds)
            ->whereHas('invoice', fn ($invoice) => $invoice->where('status', InvoiceStatus::Posted->value)
                ->whereIn('invoice_type', ['standard', 'debit_note'])
                ->whereBetween('date', [$from->toDateString(), $to->toDateString()]))
            ->get()
            ->each(function (SalesInvoiceItem $item) use (&$revenue, $currencies): void {
                $currency = strtoupper((string) ($currencies[$item->invoice_id] ?? 'EUR'));
                $revenue[$currency] = round(($revenue[$currency] ?? 0.0) + (float) $item->line_total, 2);
            });

        return $revenue;
    }
}
