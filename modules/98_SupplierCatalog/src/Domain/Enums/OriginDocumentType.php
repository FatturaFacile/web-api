<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Enums;

use Modules\SupplierCatalog\Domain\Enums\Concerns\HasValues;

/**
 * Proofs of preferential origin a supplier can hold: the EUR.1 movement certificate, the REX (registered exporter) declaration
 * and the approved exporter authorisation.
 */
enum OriginDocumentType: string
{
    use HasValues;

    case EUR1 = 'eur1';
    case REX_DECLARATION = 'rex_declaration';
    case APPROVED_EXPORTER = 'approved_exporter';
}
