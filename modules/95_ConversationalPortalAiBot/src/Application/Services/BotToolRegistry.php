<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Modules\ConversationalPortalAiBot\Application\Tools\BotTool;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;

/**
 * The tools the bot knows, by name, and the part of them a party role may use according to the tool matrix of the configuration and of the channel.
 */
final class BotToolRegistry
{
    /**
     * @var array<string, BotTool>
     */
    private array $tools = [];

    /**
     * @param  iterable<BotTool>  $tools
     */
    public function __construct(iterable $tools)
    {
        foreach ($tools as $tool) {
            $this->tools[$tool->name()] = $tool;
        }
    }

    public function find(string $name): ?BotTool
    {
        return $this->tools[$name] ?? null;
    }

    /**
     * @return list<string>
     */
    public function names(): array
    {
        return array_keys($this->tools);
    }

    /**
     * Names the role may call: the global matrix narrowed by the channel's own matrix, never widened by it.
     *
     * @param  array<string, list<string>>|null  $channelMatrix
     * @return list<string>
     */
    public function allowedNames(PartyRole $role, ?array $channelMatrix = null): array
    {
        /** @var list<string> $global */
        $global = (array) config('portal_chatbot.tool_matrix.'.$role->value, []);
        $allowed = array_values(array_filter($global, fn (string $name): bool => isset($this->tools[$name]) && in_array($role, $this->tools[$name]->roles(), true)));

        if ($channelMatrix !== null && array_key_exists($role->value, $channelMatrix)) {
            $allowed = array_values(array_intersect($allowed, $channelMatrix[$role->value]));
        }

        return $allowed;
    }

    /**
     * Tool definitions handed to the model.
     *
     * @param  array<string, list<string>>|null  $channelMatrix
     * @return list<array{name: string, description: string, parameters: array<string, mixed>}>
     */
    public function definitionsFor(PartyRole $role, ?array $channelMatrix = null): array
    {
        return array_map(
            fn (string $name): array => ['name' => $name, 'description' => $this->tools[$name]->description(), 'parameters' => $this->tools[$name]->parameters()],
            $this->allowedNames($role, $channelMatrix),
        );
    }
}
