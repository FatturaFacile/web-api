<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

use Illuminate\Http\UploadedFile;

/**
 * Attaches the receipt (image or PDF) to a line of an expense report that can still be changed.
 */
final readonly class UploadExpenseReceiptCommand
{
    public function __construct(
        public string $reportId,
        public string $itemId,
        public UploadedFile $file,
        public string $actorId,
    ) {}
}
