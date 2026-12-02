<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Enums;

use Modules\MultiBranch\Domain\Enums\Concerns\HasValues;

enum SequenceDocumentType: string
{
    use HasValues;

    case SalesInvoice = 'SalesInvoice';
    case CreditNote = 'CreditNote';
    case DeliveryNote = 'DeliveryNote_DDT';
    case PosReceipt = 'PosReceipt';
    case InternalTransferInvoice = 'InternalTransferInvoice_Art36';
}
