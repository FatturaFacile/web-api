<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Services;

/** Member states of the EU (ISO 3166 alpha-2): the call-off stock regime and the INTRASTAT sections apply between them only. */
final class EuMembership
{
    private const array MEMBERS = [
        'AT', 'BE', 'BG', 'HR', 'CY', 'CZ', 'DK', 'EE', 'FI', 'FR', 'DE', 'GR', 'HU', 'IE', 'IT', 'LV', 'LT', 'LU', 'MT', 'NL', 'PL', 'PT', 'RO', 'SK', 'SI', 'ES', 'SE',
    ];

    public function isMember(?string $country): bool
    {
        return in_array(strtoupper((string) $country), self::MEMBERS, true);
    }

    /** Both countries are member states and they differ. */
    public function isCrossBorder(?string $companyCountry, ?string $partnerCountry): bool
    {
        return $this->isMember($companyCountry) && $this->isMember($partnerCountry) && strtoupper((string) $companyCountry) !== strtoupper((string) $partnerCountry);
    }
}
