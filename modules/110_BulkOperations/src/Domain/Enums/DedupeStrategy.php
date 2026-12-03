<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Enums;

enum DedupeStrategy: string
{
    case Skip = 'skip';
    case UpdateExisting = 'update_existing';
    case CreateDuplicate = 'create_duplicate';
    case FlagForReview = 'flag_for_review';
}
