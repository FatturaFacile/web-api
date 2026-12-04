<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Institutional export of the registrar office.
 */
enum ExportKind: string
{
    use HasValues;

    private const string LABEL_GROUP = 'EXPORT_KIND';

    case AnsMur = 'ans_mur';
    case Precompilato730 = 'precompilato_730';
    case SiusShis = 'sius_shis';
    case CiuInvoice = 'ciu_invoice';
}
