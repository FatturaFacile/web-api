<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use App\Models\LoyaltyCard;
use App\Models\PosSale;
use Modules\AgentCommissions\Services\CommissionAccrualService;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Support\ReturnSource;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Application\Support\SettlementPlan;
use Modules\RmaEngine\Domain\Enums\FinancialResolution;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaAuthorizationLine;

/**
 * Computes the financial settlement of an inspected return: per line the refundable quantity (the smaller of approved and received), the value at
 * the price the customer paid, the restocking fee (only on commercial returns, never when the seller is at fault), the net refund, the VAT (none
 * when Art. 26 DPR 633/72 blocks the variation) and the proportional commission and loyalty clawbacks.
 */
final readonly class SettlementPlanner
{
    public function __construct(
        private FiscalAdviceResolver $fiscal,
        private ReturnSourceRepository $sources,
        private CommissionAccrualService $commissions,
    ) {}

    /**
     * @param  list<array<string, mixed>>  $resolutions  rows {line_id, financial_resolution, restocking_fee_percent?, replacement_product_id?}
     */
    public function plan(RmaAuthorization $rma, array $resolutions): SettlementPlan
    {
        $rma->loadMissing('lines');

        if ($rma->status !== RmaStatus::Inspected) {
            throw RmaError::on('status', 'settle.not_inspected');
        }

        $input = collect($resolutions)->keyBy(static fn (array $row): string => (string) $row['line_id']);

        foreach ($input->keys() as $lineId) {
            if (! $rma->lines->contains('id', $lineId)) {
                throw RmaError::on('lines', 'settle.line_not_of_rma');
            }
        }

        $decided = [];

        foreach ($rma->lines as $line) {
            $decided[] = $this->decide($line, $input->get((string) $line->id));
        }

        $hasCommercialCredit = collect($decided)->contains(static fn (array $row): bool => $row['resolution'] === FinancialResolution::CreditNoteRefund && $row['commercial']);
        $advice = $this->fiscal->resolve($rma, $hasCommercialCredit);
        $needsCreditNote = collect($decided)->contains(static fn (array $row): bool => $row['resolution'] === FinancialResolution::CreditNoteRefund);

        if ($needsCreditNote && $advice->documentType === 'none') {
            throw RmaError::on('lines', 'settle.original_invoice_required');
        }

        $lines = [];
        $totals = ['base' => '0', 'fee' => '0', 'net' => '0', 'vat' => '0', 'gross' => '0', 'credit_note_gross' => '0', 'store_credit_gross' => '0', 'revenue_base' => '0'];

        foreach ($decided as $row) {
            $blocked = $advice->natura !== null && $row['resolution'] === FinancialResolution::CreditNoteRefund && $row['commercial'];
            $rate = $blocked ? '0.00' : $row['tax_rate'];
            $vat = Decimal::round(Decimal::div(Decimal::mul($row['net'], $rate), '100'), 2);
            $gross = Decimal::add($row['net'], $vat);

            if ($row['resolution'] === FinancialResolution::CreditNoteRefund) {
                $totals['credit_note_gross'] = Decimal::add($totals['credit_note_gross'], $gross);
            }

            if ($row['resolution'] === FinancialResolution::StoreCreditGiftCard) {
                $totals['store_credit_gross'] = Decimal::add($totals['store_credit_gross'], $gross);
            }

            if ($row['resolution']->reversesRevenue()) {
                $totals['revenue_base'] = Decimal::add($totals['revenue_base'], $row['base']);
            }

            foreach (['base' => $row['base'], 'fee' => $row['fee'], 'net' => $row['net'], 'vat' => $vat, 'gross' => $gross] as $key => $value) {
                $totals[$key] = Decimal::add($totals[$key], $value);
            }

            $lines[] = [
                'line_id' => (string) $row['line']->id,
                'product_id' => (string) $row['line']->product_id,
                'description' => (string) $row['line']->description,
                'quantity' => $row['quantity'],
                'financial_resolution' => $row['resolution']->value,
                'restocking_fee_percent' => $row['percent'],
                'restocking_fee_amount' => Decimal::round($row['fee'], 2),
                'base_amount' => Decimal::round($row['base'], 2),
                'net_refund_amount' => Decimal::round($row['net'], 2),
                'tax_rate' => $rate,
                'vat_amount' => $vat,
                'gross_refund_amount' => Decimal::round($gross, 2),
                'natura' => $blocked ? $advice->natura : null,
                'replacement_product_id' => $row['replacement_product_id'],
            ];
        }

        return new SettlementPlan($lines, array_map(static fn (string $value): string => Decimal::round($value, 2), $totals), $advice, $this->clawbacks($rma, $totals['revenue_base']));
    }

    /**
     * @param  array<string, mixed>|null  $input
     * @return array<string, mixed>
     */
    private function decide(RmaAuthorizationLine $line, ?array $input): array
    {
        $quantity = Decimal::compare($line->received_qty, $line->approved_qty) < 0 ? $line->received_qty : $line->approved_qty;
        $resolution = ! Decimal::isPositive($quantity)
            ? FinancialResolution::RejectNoRefund
            : (isset($input['financial_resolution']) ? FinancialResolution::from((string) $input['financial_resolution']) : $line->financial_resolution);

        if ($resolution === null) {
            throw RmaError::on('lines', 'settle.resolution_required', ['line' => (string) $line->description]);
        }

        $commercial = $line->return_reason_code->isCommercial();
        $percent = '0.00';

        if ($commercial && $resolution->reversesRevenue()) {
            $percent = Decimal::round($input['restocking_fee_percent'] ?? $line->restocking_fee_percent, 2);

            if (Decimal::compare($percent, '0') < 0 || Decimal::compare($percent, '100') > 0) {
                throw RmaError::on('lines', 'settle.fee_invalid', ['line' => (string) $line->description]);
            }
        }

        $replacement = $input['replacement_product_id'] ?? $line->replacement_product_id ?? $line->product_id;
        $base = $resolution->reversesRevenue() ? Decimal::round(Decimal::mul($quantity, $line->unit_price), 2) : '0.00';
        $fee = Decimal::round(Decimal::div(Decimal::mul($base, $percent), '100'), 2);

        return [
            'line' => $line,
            'quantity' => Decimal::round($quantity, 4),
            'resolution' => $resolution,
            'commercial' => $commercial,
            'percent' => $percent,
            'base' => $base,
            'fee' => $fee,
            'net' => Decimal::sub($base, $fee),
            'tax_rate' => Decimal::round($line->tax_rate, 2),
            'replacement_product_id' => (string) $replacement,
        ];
    }

    /**
     * The proportional reversals: the refunded share of the value of the original sale applies to the agent commissions accrued on the invoice and
     * to the loyalty points earned on the POS receipt.
     *
     * @return array<string, mixed>
     */
    private function clawbacks(RmaAuthorization $rma, string $revenueBase): array
    {
        $type = $rma->original_pos_order_id !== null ? ReturnSource::PosSale : ($rma->original_sales_invoice_id !== null ? ReturnSource::Invoice : ReturnSource::SalesOrder);
        $id = (string) ($rma->original_pos_order_id ?? $rma->original_sales_invoice_id ?? $rma->original_sales_order_id);
        $source = $this->sources->find((string) $rma->tenant_id, $type, $id);
        $original = '0';

        foreach ($source->lines ?? [] as $line) {
            $original = Decimal::add($original, Decimal::mul($line['quantity'], $line['unit_price']));
        }

        $ratio = Decimal::isPositive($original) ? Decimal::round(min('1', Decimal::div($revenueBase, $original)), 4) : '0.0000';
        $entries = $rma->original_sales_invoice_id === null ? 0 : $this->commissions->entriesOfInvoice((string) $rma->original_sales_invoice_id)->count();
        $points = 0;

        if ($rma->original_pos_order_id !== null) {
            $sale = PosSale::query()->find($rma->original_pos_order_id);
            $card = $sale === null || $sale->loyalty_card_id === null ? null : LoyaltyCard::query()->find($sale->loyalty_card_id);

            if ($sale !== null && $card !== null && $card->type === 'loyalty') {
                $points = (int) min(round(floor((float) $sale->total_gross) * (float) $ratio), (float) $card->balance);
            }
        }

        return ['ratio' => $ratio, 'commission_entries' => $entries, 'loyalty_points' => $points];
    }
}
