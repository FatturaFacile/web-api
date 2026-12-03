<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * Funding scheme of a subsidised project.
 */
enum ProjectType: string
{
    case Transition50It = 'Transition50_IT';
    case Industria40It = 'Industria40_IT';
    case RdTaxCreditIt = 'RdTaxCredit_IT';
    case InnosuisseCh = 'Innosuisse_CH';
    case SefriHorizonCh = 'SefriHorizon_CH';
    case RegionalGrantCup = 'RegionalGrant_CUP';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /** The CUP (Codice Unico di Progetto) is mandatory for the Italian schemes bound to public funds. */
    public function requiresCup(): bool
    {
        return in_array($this, [self::Transition50It, self::Industria40It, self::RegionalGrantCup], true);
    }

    public function isSwiss(): bool
    {
        return in_array($this, [self::InnosuisseCh, self::SefriHorizonCh], true);
    }

    /** F24 tax code (codice tributo) of the credit of the scheme, null when the scheme gives no F24 credit. */
    public function f24TaxCode(): ?string
    {
        return match ($this) {
            self::Transition50It => '7072',
            self::Industria40It => '6936',
            self::RdTaxCreditIt => '6938',
            default => null,
        };
    }

    /** Annual quotas the credit is split in. */
    public function defaultInstallments(): int
    {
        return match ($this) {
            self::Transition50It => 5,
            default => 3,
        };
    }
}
