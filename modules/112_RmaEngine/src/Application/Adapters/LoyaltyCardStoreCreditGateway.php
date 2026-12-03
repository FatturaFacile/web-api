<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Adapters;

use App\Actions\Loyalty\ApplyLoyaltyTransaction;
use App\Models\LoyaltyCard;
use App\Services\Sales\DocumentNumberingService;
use Modules\RmaEngine\Application\Contracts\StoreCreditGateway;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Store credit of the customer on a prepaid gift card: the active prepaid card of the customer is topped up, a first one is issued otherwise.
 */
final readonly class LoyaltyCardStoreCreditGateway implements StoreCreditGateway
{
    public function __construct(private ApplyLoyaltyTransaction $transactions, private DocumentNumberingService $numbering) {}

    public function credit(RmaAuthorization $rma, string $amount): GatewayResult
    {
        $card = LoyaltyCard::query()
            ->where('tenant_id', $rma->tenant_id)
            ->where('contact_id', $rma->customer_id)
            ->where('type', 'prepaid')
            ->where('status', 'active')
            ->first();

        $issued = false;

        if ($card === null) {
            $card = LoyaltyCard::create([
                'tenant_id' => (string) $rma->tenant_id,
                'contact_id' => (string) $rma->customer_id,
                'card_number' => $this->numbering->next('loyalty_card')['number'],
                'type' => 'prepaid',
                'balance' => 0,
                'currency' => $rma->currency,
                'status' => 'active',
            ]);
            $issued = true;
        }

        $transaction = $this->transactions->execute($card, [
            'type' => 'topup',
            'amount' => $amount,
            'description' => __('rma_errors.settle.store_credit_note', ['rma' => $rma->rma_number]),
        ]);

        return new GatewayResult((string) $transaction->id, (string) $card->card_number, $amount, [
            'card_id' => (string) $card->id,
            'card_issued' => $issued,
            'balance_after' => (string) $transaction->balance_after,
        ]);
    }
}
