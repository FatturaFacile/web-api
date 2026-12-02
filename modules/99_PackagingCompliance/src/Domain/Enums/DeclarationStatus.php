<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a periodic declaration.
 */
enum DeclarationStatus: string
{
    use HasValues;

    case Draft = 'DRAFT';
    case Finalized = 'FINALIZED';
    case Exported = 'EXPORTED';
}
