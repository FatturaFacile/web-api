<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Enums;

enum UpdateMode: string
{
    /** Only the non-empty values of the file are written; empty cells keep the stored value. */
    case MergeNonEmpty = 'merge_non_empty';
    case Overwrite = 'overwrite';
}
