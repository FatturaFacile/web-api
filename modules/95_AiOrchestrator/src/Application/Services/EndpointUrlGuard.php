<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Services;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;

/**
 * The endpoint of a policy is a URL the server calls, so it is checked on save and before a connectivity test: http(s) only, no
 * credentials in the URL, a host, https for a cloud vendor, and never a link-local address (the cloud metadata service lives on
 * 169.254.169.254). A private address is allowed: an on-premise Ollama or vLLM server is exactly that.
 */
final class EndpointUrlGuard
{
    public function assertValid(?string $url, AiProvider $provider): void
    {
        if ($url === null || trim($url) === '') {
            return;
        }

        $url = trim($url);
        $parts = parse_url($url);

        if (strlen($url) > 500 || $parts === false || ! isset($parts['scheme'], $parts['host']) || isset($parts['user']) || isset($parts['pass'])) {
            throw AiOrchestratorException::because('endpoint_invalid');
        }

        $scheme = strtolower($parts['scheme']);

        if (! in_array($scheme, ['http', 'https'], true) || ($provider->isCloud() && $scheme !== 'https')) {
            throw AiOrchestratorException::because('endpoint_invalid');
        }

        $host = trim($parts['host'], '[]');

        if (filter_var($host, FILTER_VALIDATE_IP) !== false && $this->isLinkLocal($host)) {
            throw AiOrchestratorException::because('endpoint_invalid');
        }
    }

    private function isLinkLocal(string $ip): bool
    {
        if (str_contains($ip, ':')) {
            $lower = strtolower($ip);

            return str_starts_with($lower, 'fe80:') || str_starts_with($lower, 'fd00:ec2:');
        }

        return str_starts_with($ip, '169.254.');
    }
}
