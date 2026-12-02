<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Tools;

use Modules\ConversationalPortalAiBot\Application\Dto\ToolResult;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;

/**
 * An ERP capability the bot can call. A tool receives the security context built by the backend and only the arguments it declares; whose data it reads
 * always comes from the context, never from the arguments.
 */
interface BotTool
{
    public function name(): string;

    public function description(): string;

    /**
     * JSON schema of the arguments the model may pass.
     *
     * @return array<string, mixed>
     */
    public function parameters(): array;

    /**
     * @return list<PartyRole>
     */
    public function roles(): array;

    /**
     * @param  array<string, mixed>  $arguments  Already stripped of scope arguments.
     */
    public function execute(ActorSecurityContext $actor, array $arguments): ToolResult;
}
