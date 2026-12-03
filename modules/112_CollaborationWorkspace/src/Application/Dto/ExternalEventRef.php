<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

/**
 * The id and the version tag (etag) of an event the calendar provider created or changed.
 */
final readonly class ExternalEventRef
{
    public function __construct(
        public string $id,
        public ?string $etag = null,
    ) {}
}
