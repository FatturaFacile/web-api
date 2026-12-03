<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

/**
 * Transport of a certified mailbox: Italian PEC / European REM, or one of the Swiss recognized electronic delivery platforms.
 */
enum ProviderType: string
{
    case PecIt = 'pec_it';
    case IncaMailCh = 'incamail_ch';
    case PrivaSphereCh = 'privasphere_ch';

    public function jurisdiction(): Jurisdiction
    {
        return $this === self::PecIt ? Jurisdiction::Italy : Jurisdiction::Switzerland;
    }

    public function isSwissPlatform(): bool
    {
        return $this !== self::PecIt;
    }
}
