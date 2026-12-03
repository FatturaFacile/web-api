<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Closure;
use Illuminate\Support\Facades\Http;
use Modules\PluginMarketplace\Domain\Contracts\PluginHttpClient;
use Modules\PluginMarketplace\Domain\Exceptions\PluginSandboxViolation;

/**
 * Outbound HTTP proxy of a plugin. Only HTTPS requests to a host declared in `allowed_outbound_domains` (exact match, no wildcard, no IP literal, default
 * port, no credentials in the URL) pass, and only when the plugin holds the OutboundHttpDomains scope. Redirects are not followed (the target could be an
 * undeclared host), the timeout never exceeds the time left of the execution and the answer is capped. Everything else throws a PluginSandboxViolation.
 */
final class SandboxedHttpClient implements PluginHttpClient
{
    private const array METHODS = ['GET', 'POST', 'PUT', 'PATCH', 'DELETE'];

    private const int MAX_TIMEOUT_SECONDS = 30;

    private const int MAX_BODY_BYTES = 2_097_152;

    /**
     * @param  list<string>  $allowedDomains
     * @param  Closure(): int  $remainingMilliseconds
     */
    public function __construct(
        private readonly array $allowedDomains,
        private readonly bool $hasOutboundScope,
        private readonly Closure $remainingMilliseconds,
    ) {}

    public function request(string $method, string $url, array $options = []): array
    {
        $method = strtoupper($method);

        if (! in_array($method, self::METHODS, true)) {
            throw PluginSandboxViolation::because('http_method_forbidden', 'The HTTP method '.$method.' is not allowed for plugins.');
        }

        if (! $this->hasOutboundScope) {
            throw PluginSandboxViolation::because('http_scope_missing', 'The plugin did not declare the OutboundHttpDomains permission.');
        }

        $host = $this->assertAllowedUrl($url);
        $remaining = ($this->remainingMilliseconds)();

        if ($remaining <= 0) {
            throw PluginSandboxViolation::because('timeout', 'The execution time budget is spent before the request to '.$host.'.');
        }

        $pending = Http::timeout(max(1, min(self::MAX_TIMEOUT_SECONDS, (int) ceil($remaining / 1000))))
            ->withoutRedirecting()
            ->withHeaders($options['headers'] ?? [])
            ->withOptions(['allow_redirects' => false]);

        $response = $pending->send($method, $url, array_filter([
            'query' => $options['query'] ?? null,
            'json' => $options['json'] ?? null,
            'body' => $options['body'] ?? null,
        ], static fn (mixed $value): bool => $value !== null));

        $headers = [];

        foreach ($response->headers() as $name => $values) {
            $headers[strtolower((string) $name)] = implode(', ', (array) $values);
        }

        return ['status' => $response->status(), 'headers' => $headers, 'body' => substr($response->body(), 0, self::MAX_BODY_BYTES)];
    }

    /**
     * @throws PluginSandboxViolation
     */
    private function assertAllowedUrl(string $url): string
    {
        $parts = parse_url($url);

        if ($parts === false || ! isset($parts['scheme'], $parts['host'])) {
            throw PluginSandboxViolation::because('http_url_invalid', 'The request URL is not valid.');
        }

        if (strtolower($parts['scheme']) !== 'https') {
            throw PluginSandboxViolation::because('http_not_https', 'Only HTTPS requests are allowed for plugins.');
        }

        if (isset($parts['user']) || isset($parts['pass'])) {
            throw PluginSandboxViolation::because('http_url_credentials', 'Credentials inside the URL are not allowed.');
        }

        if (isset($parts['port']) && $parts['port'] !== 443) {
            throw PluginSandboxViolation::because('http_port_forbidden', 'Only the default HTTPS port is allowed.');
        }

        $host = strtolower(rtrim($parts['host'], '.'));

        if (filter_var(trim($host, '[]'), FILTER_VALIDATE_IP) !== false || ! in_array($host, array_map('strtolower', $this->allowedDomains), true)) {
            throw PluginSandboxViolation::because('http_domain_blocked', 'The host '.$host.' is not declared in the plugin manifest.');
        }

        return $host;
    }
}
