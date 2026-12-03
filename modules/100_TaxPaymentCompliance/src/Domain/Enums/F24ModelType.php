<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Enums;

use Modules\TaxPaymentCompliance\Domain\Enums\Concerns\HasValues;

/** Layout of the Modello F24: ordinary, simplified (no offsets, only Erario / local taxes) and excise. */
enum F24ModelType: string
{
    use HasValues;

    case Ordinario = 'ordinario';
    case Semplificato = 'semplificato';
    case Accise = 'accise';

    /** @return list<F24Section> sections the layout allows */
    public function allowedSections(): array
    {
        return match ($this) {
            self::Ordinario => F24Section::cases(),
            self::Semplificato => [F24Section::Erario, F24Section::Regioni, F24Section::ImuAndLocalTaxes],
            self::Accise => [F24Section::Erario],
        };
    }

    public function allowsOffsets(): bool
    {
        return $this === self::Ordinario;
    }
}
