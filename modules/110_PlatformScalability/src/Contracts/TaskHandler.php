<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Contracts;

use Modules\PlatformScalability\Support\TaskContext;
use Modules\PlatformScalability\Support\TaskResult;

/**
 * A kind of heavy operation that runs as a tracked background task (export, import, report, bulk transmission). Other modules register their own
 * handlers on the TaskRegistry; the queue, retries, progress, cancellation, quotas and artifact storage are provided by the platform.
 */
interface TaskHandler
{
    /** Stable task type, e.g. "export" or "import.contacts". */
    public function type(): string;

    /** One of the queues of config/scalability.php. */
    public function queue(): string;

    /** Number of rows the task will process, when it can be told before the run (used for the batch ceiling and the progress percentage). */
    public function estimateRows(array $parameters): ?int;

    /**
     * Runs the operation. Reports progress through the context and stops early when $context->shouldStop() is true.
     */
    public function handle(TaskContext $context): TaskResult;
}
