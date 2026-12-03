<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

use Illuminate\Contracts\Container\Container;
use Modules\PlatformScalability\Contracts\TaskHandler;

/**
 * The task types the platform can run. A handler is registered by class name and built on demand, so a queue worker only loads the handler it runs.
 */
final class TaskRegistry
{
    /** @var array<string, class-string<TaskHandler>> */
    private array $handlers = [];

    public function __construct(private readonly Container $container) {}

    /**
     * @param  class-string<TaskHandler>  $handler
     */
    public function register(string $type, string $handler): void
    {
        $this->handlers[$type] = $handler;
    }

    public function has(string $type): bool
    {
        return isset($this->handlers[$type]);
    }

    public function resolve(string $type): TaskHandler
    {
        if (! isset($this->handlers[$type])) {
            throw ScalabilityException::unknownTask($type);
        }

        return $this->container->make($this->handlers[$type]);
    }

    /**
     * @return list<string>
     */
    public function types(): array
    {
        return array_keys($this->handlers);
    }
}
