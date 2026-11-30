<?php

declare(strict_types=1);

namespace Modules\Associations\Enums;

/**
 * State of the fee of one member in a campaign.
 */
enum FeeCampaignItemStatus: string
{
    case Pending = 'pending';
    case Invoiced = 'invoiced';
    case Paid = 'paid';
    case Waived = 'waived';
    case Failed = 'failed';
}
