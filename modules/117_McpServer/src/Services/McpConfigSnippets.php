<?php

declare(strict_types=1);

namespace Modules\McpServer\Services;

/**
 * Ready-to-paste client configuration for a connection. Built only when the plain token is known (creation, rotation).
 */
final class McpConfigSnippets
{
    private const string ServerKey = 'fattura-facile';

    /**
     * @return array<string, array{label: string, language: string, file: string|null, content: string}>
     */
    public function build(string $token): array
    {
        $url = url('api/mcp');

        return [
            'claude_desktop' => [
                'label' => 'Claude Desktop',
                'language' => 'json',
                'file' => 'claude_desktop_config.json',
                'content' => $this->json([
                    'mcpServers' => [self::ServerKey => [
                        'command' => 'npx',
                        'args' => ['-y', 'mcp-remote', $url, '--header', 'Authorization:${FATTURA_FACILE_AUTH}'],
                        'env' => ['FATTURA_FACILE_AUTH' => 'Bearer '.$token],
                    ]],
                ]),
            ],
            'claude_code' => [
                'label' => 'Claude Code',
                'language' => 'shell',
                'file' => null,
                'content' => sprintf('claude mcp add --transport http %s %s --header "Authorization: Bearer %s"', self::ServerKey, $url, $token),
            ],
            'cursor' => [
                'label' => 'Cursor',
                'language' => 'json',
                'file' => '.cursor/mcp.json',
                'content' => $this->json([
                    'mcpServers' => [self::ServerKey => ['url' => $url, 'headers' => ['Authorization' => 'Bearer '.$token]]],
                ]),
            ],
            'custom' => [
                'label' => 'curl',
                'language' => 'shell',
                'file' => null,
                'content' => sprintf(
                    "curl -X POST %s \\\n  -H \"Authorization: Bearer %s\" \\\n  -H \"Content-Type: application/json\" \\\n  -H \"Accept: application/json\" \\\n  -d '{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"tools/list\"}'",
                    $url,
                    $token,
                ),
            ],
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function json(array $data): string
    {
        return json_encode($data, JSON_PRETTY_PRINT | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR);
    }
}
