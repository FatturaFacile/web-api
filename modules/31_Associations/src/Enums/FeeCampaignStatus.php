<?php

declare(strict_types=1);

namespace Modules\Associations\Enums;

/**
 * Life of an annual fee campaign.
 */
enum FeeCampaignStatus: string
{
    case Draft = 'draft';
    case Processing = 'processing';
    case Completed = 'completed';
    case PartiallyFailed = 'partially_failed';
}
