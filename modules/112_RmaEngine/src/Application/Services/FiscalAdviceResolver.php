<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use App\Models\Invoice;
use App\Models\PosSale;
use Illuminate\Support\Carbon;
use Modules\RmaEngine\Application\Support\FiscalAdvice;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Fiscal treatment of the refund of a return.
 *
 * Italy: the credit note is an electronic FatturaPA TD04 whose DatiFattureCollegate carries number and date of the original invoice. Art. 26
 * DPR 633/72: the VAT variation can be made without time limit only for the events of paragraph 2; for a commercial return (customer remorse) it
 * is lost once one year has passed from the original operation, so the credit note is issued outside the VAT recovery (nature N2.2, rate 0).
 * A POS sale is refunded with a Documento Commerciale di Reso referencing the original RT receipt.
 * Switzerland: MWST compliant Gutschrift referencing the original invoice (Art. 41 MWSTG documentary traceability of the reduced consideration).
 */
final class FiscalAdviceResolver
{
    public function resolve(RmaAuthorization $rma, bool $hasCommercialCreditLine): FiscalAdvice
    {
        if ($rma->original_pos_order_id !== null) {
            return $this->pos($rma);
        }

        $invoice = $rma->original_sales_invoice_id === null ? null : Invoice::query()->find($rma->original_sales_invoice_id);

        if ($invoice === null) {
            return new FiscalAdvice($rma->fiscal_country, FiscalAdvice::DocumentNone, null, null, 0, false, true, null, null, null, []);
        }

        $country = FiscalCountry::fromJurisdiction($invoice->jurisdiction);
        $issued = Carbon::parse((string) $invoice->date)->startOfDay();
        $today = Carbon::parse(now()->toDateString());
        $days = max(0, (int) $issued->diffInDays($today, false));
        $exceeded = $issued->copy()->addYear()->lt($today);
        $blocked = $country === FiscalCountry::IT && $exceeded && $hasCommercialCreditLine;
        $linked = ['id_documento' => (string) $invoice->invoice_number, 'data' => $issued->toDateString(), 'rma_number' => $rma->rma_number];

        if ($country === FiscalCountry::CH) {
            return new FiscalAdvice($country, FiscalAdvice::DocumentGutschrift, (string) $invoice->invoice_number, $issued->toDateString(), $days, false, true, null, 'CH_MWST_TRACEABILITY', __('rma_errors.fiscal.ch_mwst_notice', ['invoice' => (string) $invoice->invoice_number]), $linked);
        }

        return new FiscalAdvice(
            $country,
            FiscalAdvice::DocumentTd04,
            (string) $invoice->invoice_number,
            $issued->toDateString(),
            $days,
            $exceeded,
            ! $blocked,
            $blocked ? 'N2.2' : null,
            $blocked ? 'IT_ART26_OVER_ONE_YEAR_N2_2' : null,
            $blocked ? __('rma_errors.fiscal.art26_over_one_year', ['invoice' => (string) $invoice->invoice_number, 'date' => $issued->toDateString(), 'days' => $days]) : null,
            $linked,
        );
    }

    private function pos(RmaAuthorization $rma): FiscalAdvice
    {
        $sale = PosSale::query()->find($rma->original_pos_order_id);
        $number = $sale === null ? null : (string) $sale->receipt_number;
        $date = $sale === null ? null : Carbon::parse((string) $sale->created_at)->toDateString();
        $days = $date === null ? 0 : max(0, (int) Carbon::parse($date)->diffInDays(Carbon::parse(now()->toDateString()), false));

        return new FiscalAdvice($rma->fiscal_country, FiscalAdvice::DocumentPosReturn, $number, $date, $days, false, true, null, null, null, ['receipt_number' => $number, 'date' => $date]);
    }
}
