<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Actions\Loyalty\ApplyLoyaltyTransaction;
use App\Models\LoyaltyCard;
use Illuminate\Validation\ValidationException;
use Modules\PosTerminal\Domain\Enums\TenderType;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Domain\Services\PosMoney;

/**
 * Gift cards and loyalty points (Mod 088 cards): validation before the payment is accepted, redemption when the order is stored and the points
 * earned by the sale. A gift card is a loyalty card of type voucher or prepaid (balance in currency); loyalty points are the balance of the
 * loyalty card of the customer (1 point = the point value of the terminal).
 */
final readonly class PosTenderService
{
    public const array GIFT_CARD_TYPES = ['voucher', 'prepaid'];

    public function __construct(private ApplyLoyaltyTransaction $cards) {}

    /**
     * @return array{code: string, balance: string, currency: string, status: string, expires_at: ?string}
     */
    public function lookupGiftCard(string $code): array
    {
        $card = $this->giftCard($code);

        return [
            'code' => (string) $card->card_number,
            'balance' => PosMoney::norm((string) $card->getRawOriginal('balance')),
            'currency' => (string) $card->currency,
            'status' => (string) $card->status,
            'expires_at' => $card->expires_at?->toDateString(),
        ];
    }

    /**
     * @return array{card_number: string, points: string, point_value: string, currency_value: string}
     */
    public function lookupLoyalty(string $customerId, string $pointValue): array
    {
        $card = $this->loyaltyCard($customerId);
        $points = PosMoney::norm((string) $card->getRawOriginal('balance'));

        return [
            'card_number' => (string) $card->card_number,
            'points' => $points,
            'point_value' => $pointValue,
            'currency_value' => PosMoney::mul($points, $pointValue),
        ];
    }

    /**
     * Normalises and checks the gift card and loyalty tenders of an order: the card must exist, be active and cover the amount. Loyalty lines get
     * the points they redeem (amount ÷ point value) when the client did not state them. With `$lenient` (a sale already made at an offline
     * counter) a card that cannot cover the amount does not refuse the order: the line is kept, not redeemed, and reported as a conflict.
     *
     * @param  list<array{tender_type: TenderType, amount: string, cash_tendered?: ?string, terminal_transaction_ref?: ?string, gift_card_code?: ?string, loyalty_points_redeemed?: ?string}>  $payments
     * @return array{payments: list<array{tender_type: TenderType, amount: string, cash_tendered?: ?string, terminal_transaction_ref?: ?string, gift_card_code?: ?string, loyalty_points_redeemed?: ?string, unverified?: bool}>, conflicts: list<array{code: string, message: string}>}
     */
    public function prepare(array $payments, ?string $customerId, string $pointValue, bool $lenient = false): array
    {
        $conflicts = [];

        foreach ($payments as $index => $payment) {
            try {
                if ($payment['tender_type'] === TenderType::GIFT_CARD) {
                    $card = $this->giftCard((string) ($payment['gift_card_code'] ?? ''));
                    $this->assertCovers((string) $card->getRawOriginal('balance'), $payment['amount'], 'gift_card_balance');
                }

                if ($payment['tender_type'] === TenderType::LOYALTY_POINTS) {
                    $customerId ?? throw PosException::because('customer_required_for_tender');
                    $points = $payment['loyalty_points_redeemed'] ?? bcdiv($payment['amount'], $pointValue, 2);
                    $payments[$index]['loyalty_points_redeemed'] = PosMoney::norm($points);
                    $payments[$index]['amount'] = PosMoney::mul($points, $pointValue);
                    $this->assertCovers((string) $this->loyaltyCard($customerId)->getRawOriginal('balance'), $points, 'loyalty_balance');
                }

                if ($payment['tender_type'] === TenderType::CUSTOMER_ACCOUNT && $customerId === null) {
                    throw PosException::because('customer_required_for_tender');
                }
            } catch (PosException $e) {
                if (! $lenient || ! in_array($payment['tender_type'], [TenderType::GIFT_CARD, TenderType::LOYALTY_POINTS], true)) {
                    throw $e;
                }

                $payments[$index]['unverified'] = true;
                $conflicts[] = ['code' => $e->errorCode(), 'message' => $e->detail()];
            }
        }

        return ['payments' => $payments, 'conflicts' => $conflicts];
    }

    /**
     * Takes the redeemed value off the cards. Called inside the transaction of the order.
     *
     * @param  list<array{tender_type: TenderType, amount: string, gift_card_code: ?string, loyalty_points_redeemed: ?string, unverified?: bool}>  $payments
     */
    public function redeem(array $payments, ?string $customerId, string $orderNumber): void
    {
        foreach ($payments as $payment) {
            if ($payment['unverified'] ?? false) {
                continue;
            }

            try {
                if ($payment['tender_type'] === TenderType::GIFT_CARD) {
                    $this->cards->execute($this->giftCard((string) $payment['gift_card_code']), ['type' => 'redeem', 'amount' => $payment['amount'], 'description' => __('pos_terminal.notes.redeem', ['number' => $orderNumber])]);
                }

                if ($payment['tender_type'] === TenderType::LOYALTY_POINTS && $customerId !== null) {
                    $this->cards->execute($this->loyaltyCard($customerId), ['type' => 'redeem', 'amount' => $payment['loyalty_points_redeemed'] ?? '0', 'description' => __('pos_terminal.notes.redeem', ['number' => $orderNumber])]);
                }
            } catch (ValidationException $e) {
                throw PosException::because('card_redemption_failed', ['message' => collect($e->errors())->flatten()->first()]);
            }
        }
    }

    /**
     * One point per whole currency unit paid with money (not with gift cards or points), on the loyalty card of the customer.
     */
    public function earn(?string $customerId, string $paidInMoney, string $orderNumber): ?string
    {
        if ($customerId === null) {
            return null;
        }

        $card = LoyaltyCard::query()->where('contact_id', $customerId)->where('type', 'loyalty')->where('status', 'active')->first();
        // Whole units only: bcdiv truncates.
        $points = bcdiv(PosMoney::norm($paidInMoney), '1', 0);

        if ($card === null || bccomp($points, '0', 0) <= 0) {
            return null;
        }

        $this->cards->execute($card, ['type' => 'earn', 'amount' => $points, 'description' => __('pos_terminal.notes.earn', ['number' => $orderNumber])]);

        return $points;
    }

    private function giftCard(string $code): LoyaltyCard
    {
        $card = LoyaltyCard::query()->where('card_number', $code)->whereIn('type', self::GIFT_CARD_TYPES)->first();

        if (! $card instanceof LoyaltyCard) {
            throw PosException::because('gift_card_not_found', ['code' => $code], 404);
        }

        if ($card->status !== 'active' || ($card->expires_at !== null && $card->expires_at->lt(today()))) {
            throw PosException::because('gift_card_inactive', ['code' => $code]);
        }

        return $card;
    }

    private function loyaltyCard(string $customerId): LoyaltyCard
    {
        $card = LoyaltyCard::query()->where('contact_id', $customerId)->where('type', 'loyalty')->where('status', 'active')->first();

        if (! $card instanceof LoyaltyCard) {
            throw PosException::because('loyalty_card_not_found', [], 404);
        }

        return $card;
    }

    private function assertCovers(string $balance, string $needed, string $code): void
    {
        if (PosMoney::cmp(PosMoney::norm($balance), PosMoney::norm($needed)) < 0) {
            throw PosException::because($code, ['balance' => PosMoney::norm($balance), 'needed' => PosMoney::norm($needed)]);
        }
    }
}
