<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Infrastructure\Sinkhole;

use App\Contracts\Sandbox\SandboxGuard;
use GuzzleHttp\Promise\Create;
use GuzzleHttp\Psr7\Response;
use Illuminate\Support\Facades\Http;
use Modules\SandboxProvisioning\Domain\Enums\SinkholeChannel;
use Psr\Http\Message\RequestInterface;

/**
 * The generic net of the sink-hole: every outbound call of the HTTP client (SDI and eBill providers, banks, payment links, webhooks, any integration that
 * has no dedicated seam) made while a sandbox tenant is active is not sent. It is kept in the sink-hole log and answered with an accepted 202.
 */
final class SinkholeHttpMiddleware
{
    public static function register(): void
    {
        Http::globalMiddleware(static fn (callable $handler): callable => static function (RequestInterface $request, array $options) use ($handler) {
            $guard = app(SandboxGuard::class);
            $host = strtolower($request->getUri()->getHost());

            if (! $guard->isActive() || in_array($host, (array) config('sandbox_demo.internal_hosts', []), true) || self::isApplicationHost($host)) {
                return $handler($request, $options);
            }

            $url = (string) $request->getUri()->withUserInfo('')->withQuery('');
            $body = (string) $request->getBody();
            $request->getBody()->rewind();

            $guard->capture(SinkholeChannel::fromUrl($url)->value, $url, $request->getMethod().' '.$host, [
                'method' => $request->getMethod(),
                'url' => $url,
                'content_type' => $request->getHeaderLine('Content-Type'),
                'body' => mb_substr($body, 0, 10000),
            ]);

            return Create::promiseFor(new Response(202, ['Content-Type' => 'application/json', 'X-Sandbox-Sinkhole' => '1'], '{"sandbox":true,"intercepted":true}'));
        });
    }

    private static function isApplicationHost(string $host): bool
    {
        $applicationHost = parse_url((string) config('app.url'), PHP_URL_HOST);

        return is_string($applicationHost) && strtolower($applicationHost) === $host;
    }
}
