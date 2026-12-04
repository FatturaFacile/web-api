<?php

declare(strict_types=1);

namespace Modules\Projects\Enums;

enum PoDerogationStatus: string
{
    case Pending = 'pending';
    case ApprovedDerogation = 'approved_derogation';
    case ConvertedChangeOrder = 'converted_change_order';
    case Rejected = 'rejected';
}
