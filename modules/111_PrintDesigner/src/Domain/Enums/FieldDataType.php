<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Enums;

use Modules\PrintDesigner\Domain\Enums\Concerns\HasValues;

/**
 * Data type of a binding field: decides how the render engine formats the value.
 */
enum FieldDataType: string
{
    use HasValues;

    case STRING = 'string';
    case CURRENCY = 'currency';
    case DATE = 'date';
    case NUMBER = 'number';
    case QR_CODE = 'qr_code';
    case BARCODE = 'barcode';
    case IMAGE = 'image';
    case HTML_RICH_TEXT = 'html_rich_text';
    case BOOLEAN = 'boolean';
}
