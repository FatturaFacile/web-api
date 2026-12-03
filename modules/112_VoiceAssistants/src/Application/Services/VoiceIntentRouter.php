<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use InvalidArgumentException;
use Modules\VoiceAssistants\Application\Contracts\VoiceIntentHandlerInterface;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Registry of the intent handlers: one handler per business intent, resolved by the intent enum.
 */
final class VoiceIntentRouter
{
    /** @var array<string, VoiceIntentHandlerInterface> */
    private array $handlers = [];

    /**
     * @param  iterable<VoiceIntentHandlerInterface>  $handlers
     */
    public function __construct(iterable $handlers = [])
    {
        foreach ($handlers as $handler) {
            $this->register($handler);
        }
    }

    public function register(VoiceIntentHandlerInterface $handler): void
    {
        $this->handlers[$handler->intent()->value] = $handler;
    }

    public function handlerFor(VoiceIntent $intent): VoiceIntentHandlerInterface
    {
        return $this->handlers[$intent->value] ?? throw new InvalidArgumentException("No voice handler registered for [{$intent->value}].");
    }

    public function supports(VoiceIntent $intent): bool
    {
        return isset($this->handlers[$intent->value]);
    }

    /**
     * @return list<VoiceIntent>
     */
    public function registered(): array
    {
        return array_values(array_map(static fn (VoiceIntentHandlerInterface $handler): VoiceIntent => $handler->intent(), $this->handlers));
    }
}
