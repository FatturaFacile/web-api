<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * VAT regime of a returnable container deposit while the container is expected back: Italy excludes it (art. 15 c. 1 n. 4 DPR 633/72, SDI nature N1),
 * Switzerland treats it as a deposit outside the consideration (art. 18 LIVA, Info IVA 04 AFC). Both become a taxable supply when the container is not returned.
 */
enum DepositRegime: string
{
    use HasValues;

    case ItArt15N1 = 'IT_ART_15_N1';
    case ChArt18LivaInfo04 = 'CH_ART_18_LIVA_INFO04';

    public function country(): string
    {
        return $this === self::ItArt15N1 ? 'IT' : 'CH';
    }

    /** SDI nature of the deposit line (Italy only). */
    public function sdiNature(): ?string
    {
        return $this === self::ItArt15N1 ? 'N1' : null;
    }
}
