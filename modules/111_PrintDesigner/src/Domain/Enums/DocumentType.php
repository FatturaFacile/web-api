<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Enums;

use Modules\PrintDesigner\Domain\Enums\Concerns\HasValues;

/**
 * Kind of printed document a template is designed for.
 */
enum DocumentType: string
{
    use HasValues;

    case INVOICE = 'invoice';
    case QUOTE = 'quote';
    case DELIVERY_NOTE_DDT = 'delivery_note_ddt';
    case DUNNING_LETTER = 'dunning_letter';
    case PAYSLIP = 'payslip';
    case ZPL_LABEL = 'zpl_label';
    case FUNERAL_POSTER = 'funeral_poster';

    /** Documents rendered from a stored tenant record (the others only from the sample dataset). */
    public function hasLiveSource(): bool
    {
        return in_array($this, [self::INVOICE, self::DELIVERY_NOTE_DDT], true);
    }

    /** The default output of the document type. */
    public function defaultFormat(): OutputFormat
    {
        return $this === self::ZPL_LABEL ? OutputFormat::ZPL : OutputFormat::PDF;
    }
}
