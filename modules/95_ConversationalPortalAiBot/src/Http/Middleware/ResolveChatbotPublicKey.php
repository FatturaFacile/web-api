<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Middleware;

use App\Http\Responses\ApiResponse;
use Closure;
use Illuminate\Http\Request;
use Modules\ConversationalPortalAiBot\Application\Services\ChannelConfigService;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Http\Support\ActorResolver;
use Symfony\Component\HttpFoundation\Response;

/**
 * Public widget and webhook routes: the public key in the URL selects the company and the channel configuration, and binds the tenant context of the request.
 * An unknown key and a disabled channel look the same to the caller.
 */
final class ResolveChatbotPublicKey
{
    use ApiResponse;

    public function __construct(private readonly ChannelConfigService $configs) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next, string $channel = 'web'): Response
    {
        $config = $this->configs->resolvePublicKey((string) $request->route('publicKey'), ChannelType::from($channel));

        if ($config === null) {
            return $this->problemDetailsResponse(title: 'Not found', detail: (string) __('portal_chatbot.errors.channel_unavailable'), status: Response::HTTP_NOT_FOUND);
        }

        $request->attributes->set(ActorResolver::CONFIG_ATTRIBUTE, $config);

        // Controller arguments are positional: the key has done its job and must not shift the other route parameters.
        $request->route()?->forgetParameter('publicKey');

        return $next($request);
    }
}
