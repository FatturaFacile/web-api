<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Support;

use App\Models\PortalAccessToken;
use Illuminate\Http\Request;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\Procurement\Models\Supplier;

/**
 * Builds the immutable security context of a request exclusively from what the middleware verified: the portal session of a customer, the supplier portal
 * token, or the public key of the widget (a guest). Nothing in the request body or the query can name a tenant, an account or a role.
 */
final class ActorResolver
{
    public const string CONFIG_ATTRIBUTE = 'chatbot_config';

    public function actor(Request $request): ActorSecurityContext
    {
        $locale = $this->locale($request);
        $session = $request->attributes->get('portal_token');

        if ($session instanceof PortalAccessToken) {
            return new ActorSecurityContext((string) $session->tenant_id, (string) $session->contact_id, PartyRole::Customer, null, $locale);
        }

        $supplier = $request->attributes->get('portalSupplier');

        if ($supplier instanceof Supplier) {
            return new ActorSecurityContext((string) $supplier->tenant_id, (string) $supplier->id, PartyRole::Supplier, null, $locale);
        }

        $config = $this->config($request);

        abort_if($config === null || $config->tenant_id === null, 401, (string) __('portal_chatbot.errors.unauthenticated'));

        return new ActorSecurityContext((string) $config->tenant_id, null, PartyRole::Guest, null, $locale);
    }

    /**
     * The channel configuration the request runs under, when the public key middleware resolved one.
     */
    public function config(Request $request): ?ChatbotChannelConfig
    {
        $config = $request->attributes->get(self::CONFIG_ATTRIBUTE);

        return $config instanceof ChatbotChannelConfig ? $config : null;
    }

    public function channel(Request $request): ChannelType
    {
        if ($request->attributes->get('portal_token') instanceof PortalAccessToken || $request->attributes->get('portalSupplier') instanceof Supplier) {
            return ChannelType::Portal;
        }

        return ChannelType::Web;
    }

    /**
     * The language the user picked in the widget (the explicit chat locale header), when it is one of the supported ones.
     */
    public function explicitLocale(Request $request): ?string
    {
        $header = (string) $request->header('X-Chat-Locale', '');

        return ChatLocales::isSupported($header) ? $header : null;
    }

    /**
     * The language of the widget: the explicit chat locale header when it is one of the five supported ones, else the language of the request.
     */
    private function locale(Request $request): string
    {
        $header = (string) $request->header('X-Chat-Locale', '');

        if (ChatLocales::isSupported($header)) {
            return $header;
        }

        return ChatLocales::regional(ChatLocales::base($request->header('X-Language-Code') ?: app()->getLocale()));
    }
}
