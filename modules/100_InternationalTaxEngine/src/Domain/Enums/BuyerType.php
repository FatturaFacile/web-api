<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Enums;

use Modules\InternationalTaxEngine\Domain\Enums\Concerns\HasValues;

/**
 * Fiscal profile of the buyer used by the decision matrix.
 */
enum BuyerType: string
{
    use HasValues;

    case B2bValidViesOrUid = 'B2B_ValidViesOrUid';
    case B2cPrivateConsumer = 'B2C_PrivateConsumer';
    case PublicAdminSplitPayment = 'PublicAdmin_SplitPayment';
    case HabitualExporterLetteraIntento = 'HabitualExporter_LetteraIntento';
}
