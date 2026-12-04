<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Services;

use Modules\GeneralLedger\Services\Tax\Decimal;

/**
 * Split payment (scissione dei pagamenti, art. 17-ter DPR 633/72): the VAT of a sale to a public administration is paid by the buyer straight to the tax
 * authority (EsigibilitaIVA "S"). It does not apply to reverse charge sales, to operations without VAT, nor to fees subject to withholding tax.
 * The decision names the reason it does not apply, so the document can state it and the user can override it where the law allows.
 */
final class SplitPaymentPolicy
{
    public const string REVERSE_CHARGE = 'reverse_charge';

    public const string NO_VAT = 'no_vat';

    public const string WITHHOLDING = 'withholding';

    public const string NOT_PUBLIC_ADMINISTRATION = 'not_public_administration';

    public const string REGISTRY_EXCLUDED = 'registry_excluded';

    /**
     * @param  bool  $registryApplicable  the split payment flag of the IPA registry for the office, null when the registry does not state it
     * @return array{applies: bool, reason: ?string}
     */
    public function decide(bool $isPublicAdministration, bool $reverseCharge, bool $hasVat, bool $withholding, ?bool $registryApplicable = null): array
    {
        return match (true) {
            ! $isPublicAdministration => ['applies' => false, 'reason' => self::NOT_PUBLIC_ADMINISTRATION],
            $reverseCharge => ['applies' => false, 'reason' => self::REVERSE_CHARGE],
            ! $hasVat => ['applies' => false, 'reason' => self::NO_VAT],
            $withholding => ['applies' => false, 'reason' => self::WITHHOLDING],
            $registryApplicable === false => ['applies' => false, 'reason' => self::REGISTRY_EXCLUDED],
            default => ['applies' => true, 'reason' => null],
        };
    }

    /**
     * The net payable of a document: the total less the split payment VAT and the withholding tax, both paid by the buyer to third parties.
     */
    public function netPayable(string $gross, string $vat, string $withholding, bool $splitPayment): string
    {
        $due = Decimal::sub($gross, $withholding);

        if ($splitPayment) {
            $due = Decimal::sub($due, $vat);
        }

        return Decimal::round2($due);
    }
}
