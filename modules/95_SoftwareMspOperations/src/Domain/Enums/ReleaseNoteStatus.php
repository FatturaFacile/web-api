<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Publication state of a release note.
 */
enum ReleaseNoteStatus: string
{
    use HasValues;

    case DRAFT = 'draft';
    case PUBLISHED = 'published';
}
