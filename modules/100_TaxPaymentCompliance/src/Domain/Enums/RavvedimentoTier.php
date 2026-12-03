<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Enums;

use Modules\TaxPaymentCompliance\Domain\Enums\Concerns\HasValues;

/** Reduction tier of the ravvedimento operoso (Art. 13 D.Lgs. 472/1997, as amended by D.Lgs. 87/2024). */
enum RavvedimentoTier: string
{
    use HasValues;

    case Sprint = 'sprint_within_14_days';
    case Breve = 'breve_15_30_days';
    case Intermedio = 'intermedio_31_90_days';
    case Lungo = 'lungo_within_1_year';
    case Lunghissimo = 'lunghissimo_over_1_year';
}
