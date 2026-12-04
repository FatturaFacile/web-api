<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\ValueObjects;

/**
 * Outcome of the input firewall: whether the message may reach the model and which patterns matched.
 */
final readonly class InjectionVerdict
{
    /**
     * @param  list<string>  $reasons  Pattern families that matched (jailbreak, prompt_extraction, role_override, parameter_smuggling, cross_tenant_probe).
     */
    public function __construct(public bool $blocked, public array $reasons = []) {}

    public static function clean(): self
    {
        return new self(false);
    }
}
