<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Adapters;

use App\Actions\Loyalty\ApplyLoyaltyTransaction;
use App\Models\LoyaltyCard;
use App\Models\PosSale;
use Modules\AgentCommissions\Services\CommissionAccrualService;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Contracts\RevenueReversalGateway;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Proportional reversals of a refund. Agent commissions: the commission accrual of the original invoice is recomputed, and the credit note of
 * the refund lowers every commission entry of the invoice in proportion (a commission already settled becomes a negative statement line).
 * Loyalty points: the points earned on the original POS sale are taken back in proportion, up to the balance of the card.
 */
final readonly class AccrualRevenueReversalGateway implements RevenueReversalGateway
{
    public function __construct(private CommissionAccrualService $commissions, private ApplyLoyaltyTransaction $loyalty) {}

    public function reverseCommissions(RmaAuthorization $rma, string $ratio): ?GatewayResult
    {
        if ($rma->original_sales_invoice_id === null) {
            return null;
        }

        $this->commissions->syncInvoice((string) $rma->original_sales_invoice_id);
        $entries = $this->commissions->entriesOfInvoice((string) $rma->original_sales_invoice_id);

        return new GatewayResult((string) $rma->original_sales_invoice_id, $rma->rma_number, null, [
            'ratio' => $ratio,
            'entries' => $entries->count(),
        ]);
    }

    public function reverseLoyaltyPoints(RmaAuthorization $rma, string $ratio): ?GatewayResult
    {
        $sale = $rma->original_pos_order_id === null ? null : PosSale::query()->find($rma->original_pos_order_id);
        $card = $sale === null || $sale->loyalty_card_id === null ? null : LoyaltyCard::query()->find($sale->loyalty_card_id);

        if ($sale === null || $card === null || $card->status !== 'active' || $card->type !== 'loyalty') {
            return null;
        }

        $earned = floor((float) $sale->total_gross);
        $reversible = min((float) Decimal::round(Decimal::mul((string) $earned, $ratio), 0), (float) $card->balance);

        if ($reversible <= 0) {
            return null;
        }

        $transaction = $this->loyalty->execute($card, [
            'type' => 'adjust',
            'amount' => -$reversible,
            'description' => __('rma_errors.settle.loyalty_note', ['rma' => $rma->rma_number]),
        ]);

        return new GatewayResult((string) $transaction->id, (string) $card->card_number, null, ['points' => $reversible, 'ratio' => $ratio]);
    }
}
