<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Domain\Enums;

/** Fiscal regime of the legal entity that sold the goods: Italy (TD04, Art. 26 DPR 633/72) or Switzerland (Gutschrift, MWST, camt refund). */
enum FiscalCountry: string
{
    case IT = 'IT';
    case CH = 'CH';

    public static function fromJurisdiction(?string $value): self
    {
        return strtoupper((string) $value) === 'CH' ? self::CH : self::IT;
    }
}
