<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Services;

use Carbon\CarbonInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\FiscalRetail\Models\RetailGiftCard;
use Modules\FiscalRetail\Models\RetailGiftCardTransaction;

/**
 * Gift cards, vouchers and store credit (the "buono reso"): a prepaid balance that is issued, redeemed as a payment
 * method at the till and topped up again. Every change of the balance is a row of the card ledger, written under a lock
 * on the card so two tills cannot spend the same balance twice.
 */
final class GiftCardService
{
    public function issue(
        string $type,
        string $amount,
        ?string $contactId = null,
        ?CarbonInterface $expiresAt = null,
        ?string $code = null,
        ?string $userId = null,
        ?string $saleId = null,
        ?string $returnId = null,
    ): RetailGiftCard {
        $amount = bcadd($amount, '0', 2);

        if (bccomp($amount, '0', 2) <= 0) {
            throw ValidationException::withMessages(['amount' => __('pos.gift_card_amount_invalid')]);
        }

        return DB::transaction(function () use ($type, $amount, $contactId, $expiresAt, $code, $userId, $saleId, $returnId): RetailGiftCard {
            $code = $code !== null ? Str::upper(trim($code)) : $this->generateCode($type);

            if (RetailGiftCard::query()->where('code', $code)->exists()) {
                throw ValidationException::withMessages(['code' => __('pos.gift_card_code_taken')]);
            }

            $card = RetailGiftCard::create([
                'code' => $code,
                'type' => $type,
                'initial_amount' => $amount,
                'balance' => $amount,
                'status' => 'active',
                'contact_id' => $contactId,
                'expires_at' => $expiresAt,
                'issued_pos_sale_id' => $saleId,
                'source_return_id' => $returnId,
            ]);

            $this->log($card, 'issue', $amount, $saleId, $userId, null);

            return $card;
        });
    }

    /**
     * Spends part of the balance. Fails, changing nothing, when the card is unknown, not active, expired or short.
     */
    public function redeem(string $code, string $amount, ?string $saleId = null, ?string $userId = null): RetailGiftCard
    {
        $amount = bcadd($amount, '0', 2);

        return DB::transaction(function () use ($code, $amount, $saleId, $userId): RetailGiftCard {
            $card = $this->lock($code);

            if ($card->status !== 'active') {
                throw ValidationException::withMessages(['payments' => __('pos.gift_card_not_active')]);
            }

            if ($card->expires_at !== null && $card->expires_at->isPast()) {
                $card->update(['status' => 'expired']);

                throw ValidationException::withMessages(['payments' => __('pos.gift_card_expired')]);
            }

            if (bccomp((string) $card->balance, $amount, 2) < 0) {
                throw ValidationException::withMessages(['payments' => __('pos.gift_card_insufficient')]);
            }

            $balance = bcsub((string) $card->balance, $amount, 2);
            $card->update(['balance' => $balance, 'status' => bccomp($balance, '0', 2) === 0 ? 'redeemed' : 'active']);
            $this->log($card, 'redeem', $amount, $saleId, $userId, null);

            return $card->refresh();
        });
    }

    /**
     * Puts value back on a card (a voided sale paid with it).
     */
    public function refund(string $code, string $amount, ?string $saleId = null, ?string $userId = null): RetailGiftCard
    {
        $amount = bcadd($amount, '0', 2);

        return DB::transaction(function () use ($code, $amount, $saleId, $userId): RetailGiftCard {
            $card = $this->lock($code);
            $balance = bcadd((string) $card->balance, $amount, 2);
            $card->update(['balance' => $balance, 'status' => $card->status === 'cancelled' ? 'cancelled' : 'active']);
            $this->log($card, 'refund', $amount, $saleId, $userId, null);

            return $card->refresh();
        });
    }

    public function cancel(RetailGiftCard $card, ?string $userId = null): RetailGiftCard
    {
        return DB::transaction(function () use ($card, $userId): RetailGiftCard {
            $card = $this->lock($card->code);
            $this->log($card, 'adjust', '0.00', null, $userId, 'cancelled');
            $card->update(['status' => 'cancelled']);

            return $card->refresh();
        });
    }

    public function find(string $code): RetailGiftCard
    {
        $card = RetailGiftCard::query()->where('code', Str::upper(trim($code)))->first();

        if ($card === null) {
            throw ValidationException::withMessages(['payments' => __('pos.gift_card_unknown')]);
        }

        return $card;
    }

    private function lock(string $code): RetailGiftCard
    {
        $card = RetailGiftCard::query()->where('code', Str::upper(trim($code)))->lockForUpdate()->first();

        if ($card === null) {
            throw ValidationException::withMessages(['payments' => __('pos.gift_card_unknown')]);
        }

        return $card;
    }

    private function log(RetailGiftCard $card, string $type, string $amount, ?string $saleId, ?string $userId, ?string $note): void
    {
        RetailGiftCardTransaction::create([
            'gift_card_id' => $card->id,
            'type' => $type,
            'amount' => $amount,
            'balance_after' => (string) $card->balance,
            'pos_sale_id' => $saleId,
            'user_id' => $userId,
            'note' => $note,
        ]);
    }

    private function generateCode(string $type): string
    {
        $prefix = match ($type) {
            'voucher' => 'VC',
            'store_credit' => 'SC',
            default => 'GC',
        };

        do {
            $code = $prefix.'-'.Str::upper(Str::random(4)).'-'.Str::upper(Str::random(4));
        } while (RetailGiftCard::query()->where('code', $code)->exists());

        return $code;
    }
}
