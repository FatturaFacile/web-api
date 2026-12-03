<?php

declare(strict_types=1);

namespace Modules\Associations\Support;

use Modules\Associations\Enums\DonationChannel;
use Modules\Associations\Enums\NonProfitJurisdiction;
use Modules\Associations\Models\Donation;

/**
 * Whether a donation can appear in the annual tax certificate of the donor.
 *
 * Italy (art. 83 D.Lgs. 117/2017, Codice del Terzo Settore): the deduction or tax credit of a monetary gift requires a traceable payment, so cash is never
 * deductible; the gift is still recorded as income of its fund. Gifts in kind are valued by the association and stay deductible.
 * Switzerland (cantonal and federal rules on gifts to tax-exempt bodies): every monetary gift counts, gifts in kind do not.
 */
final class DonationTaxRule
{
    public const string CashNotTraceable = 'cash_not_traceable_art_83';

    public const string InKindNotDeductibleInSwitzerland = 'in_kind_not_deductible_ch';

    /**
     * @return array{deductible: bool, reason: ?string}
     */
    public static function evaluate(NonProfitJurisdiction $jurisdiction, ?DonationChannel $channel, string $kind): array
    {
        if ($kind === Donation::InKind) {
            return $jurisdiction === NonProfitJurisdiction::Switzerland
                ? ['deductible' => false, 'reason' => self::InKindNotDeductibleInSwitzerland]
                : ['deductible' => true, 'reason' => null];
        }

        if ($jurisdiction === NonProfitJurisdiction::Italy && $channel === DonationChannel::Cash) {
            return ['deductible' => false, 'reason' => self::CashNotTraceable];
        }

        return ['deductible' => true, 'reason' => null];
    }

    /**
     * The legacy payment method of the donation (cash or bank) for a channel.
     */
    public static function paymentMethod(?DonationChannel $channel): ?string
    {
        return match ($channel) {
            null => null,
            DonationChannel::Cash => 'cash',
            default => 'bank',
        };
    }
}
