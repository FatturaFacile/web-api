<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

/**
 * What a handler produced: a summary (shown in the task center) and, optionally, the stored artifact and the downloadable error report.
 */
final readonly class TaskResult
{
    /**
     * @param  array<string, mixed>  $summary
     */
    public function __construct(
        public array $summary = [],
        public ?string $artifactPath = null,
        public ?string $artifactName = null,
        public ?string $artifactMime = null,
        public ?string $errorReportPath = null,
    ) {}
}
