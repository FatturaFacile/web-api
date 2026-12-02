<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Collects the lines of an entry. A negative amount turns a debit into a credit and the other way round; a zero amount adds nothing.
 */
final class EntryBuilder
{
    /** @var list<ProposedEntryLine> */
    private array $lines = [];

    public function debit(HedgingAccountRole $role, string $amount, string $description): self
    {
        $value = Dec::money($amount);

        if (Dec::isZero($value)) {
            return $this;
        }

        $this->lines[] = Dec::isNegative($value)
            ? new ProposedEntryLine($role, '0.00', Dec::money(Dec::abs($value)), $description)
            : new ProposedEntryLine($role, $value, '0.00', $description);

        return $this;
    }

    public function credit(HedgingAccountRole $role, string $amount, string $description): self
    {
        return $this->debit($role, Dec::neg($amount), $description);
    }

    /** A gain (positive) is credited to the derivative gain account, a loss (negative) debited to the loss account. */
    public function result(string $amount, string $description): self
    {
        $value = Dec::money($amount);

        return Dec::isNegative($value)
            ? $this->debit(HedgingAccountRole::DerivativeLoss, Dec::abs($value), $description)
            : $this->credit(HedgingAccountRole::DerivativeGain, $value, $description);
    }

    /**
     * Books the change of the carrying amount of the derivative: a positive carrying amount is an asset (replacement value), a negative one a
     * liability. When the sign does not change the difference is booked on the same account, otherwise the old position is closed and the new
     * one opened.
     */
    public function position(string $previous, string $new, string $description): self
    {
        $previous = Dec::money($previous);
        $new = Dec::money($new);
        $bothAssets = Dec::cmp($previous, '0') >= 0 && Dec::cmp($new, '0') >= 0;
        $bothLiabilities = Dec::cmp($previous, '0') <= 0 && Dec::cmp($new, '0') <= 0;

        if ($bothAssets) {
            return $this->debit(HedgingAccountRole::DerivativeAsset, Dec::sub($new, $previous), $description);
        }

        if ($bothLiabilities) {
            return $this->credit(HedgingAccountRole::DerivativeLiability, Dec::sub($previous, $new), $description);
        }

        $this->release($previous, $description);

        return Dec::isPositive($new)
            ? $this->debit(HedgingAccountRole::DerivativeAsset, $new, $description)
            : $this->credit(HedgingAccountRole::DerivativeLiability, Dec::abs($new), $description);
    }

    /** Derecognises a carrying amount: an asset is credited, a liability debited. */
    public function release(string $carrying, string $description): self
    {
        $value = Dec::money($carrying);

        return Dec::isPositive($value)
            ? $this->credit(HedgingAccountRole::DerivativeAsset, $value, $description)
            : $this->debit(HedgingAccountRole::DerivativeLiability, Dec::abs($value), $description);
    }

    /**
     * @return list<ProposedEntryLine>
     */
    public function lines(): array
    {
        return $this->lines;
    }
}
