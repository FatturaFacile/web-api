<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\ConversationalPortalAiBot\Application\Services\CardActionService;
use Modules\ConversationalPortalAiBot\Application\Services\ChannelConfigService;
use Modules\ConversationalPortalAiBot\Application\Services\ChatOrchestrator;
use Modules\ConversationalPortalAiBot\Application\Services\ChatRateLimiter;
use Modules\ConversationalPortalAiBot\Application\Services\ChatSessionService;
use Modules\ConversationalPortalAiBot\Application\Services\HandoffService;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffTrigger;
use Modules\ConversationalPortalAiBot\Domain\Enums\SessionStatus;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Http\Controllers\Concerns\InteractsWithChatbot;
use Modules\ConversationalPortalAiBot\Http\Requests\InvoiceCardRequest;
use Modules\ConversationalPortalAiBot\Http\Requests\RateSessionRequest;
use Modules\ConversationalPortalAiBot\Http\Requests\SendMessageRequest;
use Modules\ConversationalPortalAiBot\Http\Requests\StartSessionRequest;
use Modules\ConversationalPortalAiBot\Http\Resources\MessageResource;
use Modules\ConversationalPortalAiBot\Http\Resources\SessionResource;
use Modules\ConversationalPortalAiBot\Http\Resources\WidgetConfigResource;
use Modules\ConversationalPortalAiBot\Http\Support\ActorResolver;
use Modules\ConversationalPortalAiBot\Http\Support\PostgresTenantSession;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;
use OpenApi\Attributes as OA;

/**
 * The chat widget API. One controller serves the three entrances of the widget: the signed-in customer (portal session), the signed-in supplier (supplier
 * portal token) and the anonymous visitor (public key). The security context always comes from the middleware of the route, never from the payload.
 */
final class PortalChatController extends Controller
{
    use ApiResponse;
    use InteractsWithChatbot;

    public function __construct(
        private readonly ActorResolver $resolver,
        private readonly ChatSessionService $sessions,
        private readonly ChatOrchestrator $orchestrator,
        private readonly ChatRateLimiter $limiter,
        private readonly HandoffService $handoffs,
        private readonly ChannelConfigService $configs,
        private readonly CardActionService $cards,
        private readonly PostgresTenantSession $postgres,
    ) {}

    #[OA\Get(path: '/api/v1/portal/chatbot/widget-config', operationId: 'chatbotConfigPortal', summary: 'Widget configuration (languages, persona, appearance)', security: [['portalBearer' => []]], tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Get(path: '/api/v1/supplier-self-service/chatbot/widget-config', operationId: 'chatbotConfigSupplier', summary: 'Widget configuration (languages, persona, appearance)', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Get(path: '/api/v1/chatbot/public/{publicKey}/widget-config', operationId: 'chatbotConfigPublic', summary: 'Widget configuration (languages, persona, appearance)', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'OK')])]
    public function widgetConfig(Request $request): JsonResponse
    {
        [$actor, $config] = $this->context($request);

        $data = $config === null
            ? ['channel' => $this->resolver->channel($request)->value, 'enabled_locales' => ChatLocales::SUPPORTED, 'default_locale' => $actor->locale, 'persona' => [], 'widget_appearance' => []]
            : new WidgetConfigResource($config);

        return $this->successResponse($data, $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/portal/chatbot/sessions', operationId: 'chatbotStartPortal', summary: 'Start a chat session bound to the signed-in account', security: [['portalBearer' => []]], tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/supplier-self-service/chatbot/sessions', operationId: 'chatbotStartSupplier', summary: 'Start a chat session bound to the signed-in account', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/chatbot/public/{publicKey}/sessions', operationId: 'chatbotStartPublic', summary: 'Start a chat session bound to the signed-in account', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'OK')])]
    public function start(StartSessionRequest $request): JsonResponse
    {
        [$actor, $config] = $this->context($request);
        $locale = $request->validated('locale');
        $actor = is_string($locale) ? $actor->withLocale($locale) : $actor;

        $started = $this->sessions->start($actor, $this->resolver->channel($request), $config);

        return $this->createdResponse([
            'session' => new SessionResource($started['session']),
            'access_token' => $started['access_token'],
            'messages' => MessageResource::collection($this->sessions->messagesAfter($started['session'])),
        ], $this->message('session_started'));
    }

    #[OA\Get(path: '/api/v1/portal/chatbot/sessions/{id}/messages', operationId: 'chatbotPollPortal', summary: 'Poll the messages of a session after a sequence number', security: [['portalBearer' => []]], tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Get(path: '/api/v1/supplier-self-service/chatbot/sessions/{id}/messages', operationId: 'chatbotPollSupplier', summary: 'Poll the messages of a session after a sequence number', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Get(path: '/api/v1/chatbot/public/{publicKey}/sessions/{id}/messages', operationId: 'chatbotPollPublic', summary: 'Poll the messages of a session after a sequence number', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'OK')])]
    public function messages(Request $request, string $id): JsonResponse
    {
        [$actor] = $this->context($request);
        $session = $this->sessions->findForActor($id, $actor, $this->token($request));

        return $this->successResponse($this->payload($session, $this->sessions->messagesAfter($session, max(0, (int) $request->query('after', 0)))), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/portal/chatbot/sessions/{id}/messages', operationId: 'chatbotSendPortal', summary: 'Send a message to the bot', security: [['portalBearer' => []]], tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/supplier-self-service/chatbot/sessions/{id}/messages', operationId: 'chatbotSendSupplier', summary: 'Send a message to the bot', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/chatbot/public/{publicKey}/sessions/{id}/messages', operationId: 'chatbotSendPublic', summary: 'Send a message to the bot', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'OK')])]
    public function send(SendMessageRequest $request, string $id): JsonResponse
    {
        [$actor, $config] = $this->context($request);
        $session = $this->sessions->findForActor($id, $actor, $this->token($request));

        if (in_array($session->status, [SessionStatus::Closed->value, SessionStatus::Resolved->value], true)) {
            abort(409, (string) __('portal_chatbot.errors.session_closed'));
        }

        $this->limiter->hit($session, $config);

        // The widget sends the language the user picked: a change in the middle of the conversation applies from this message on.
        $explicit = $this->resolver->explicitLocale($request);

        if ($explicit !== null && $explicit !== $session->locale) {
            $session = $this->sessions->pinLocale($session, $explicit, $config);
        }

        $before = (int) $session->messages()->max('sequence');
        $this->orchestrator->handle($session, $actor, (string) $request->validated('message'), $config);
        $session->refresh();

        return $this->successResponse($this->payload($session, $this->sessions->messagesAfter($session, $before)), $this->message('message_sent'));
    }

    #[OA\Post(path: '/api/v1/portal/chatbot/sessions/{id}/handoff', operationId: 'chatbotHandoffPortal', summary: 'Ask for a human operator', security: [['portalBearer' => []]], tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/supplier-self-service/chatbot/sessions/{id}/handoff', operationId: 'chatbotHandoffSupplier', summary: 'Ask for a human operator', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/chatbot/public/{publicKey}/sessions/{id}/handoff', operationId: 'chatbotHandoffPublic', summary: 'Ask for a human operator', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'OK')])]
    public function handoff(Request $request, string $id): JsonResponse
    {
        [$actor] = $this->context($request);
        $session = $this->sessions->findForActor($id, $actor, $this->token($request));
        $before = (int) $session->messages()->max('sequence');

        if ($session->status !== SessionStatus::Closed->value) {
            $this->handoffs->open($session, HandoffTrigger::ExplicitRequest);
            $session->refresh();
        }

        return $this->successResponse($this->payload($session, $this->sessions->messagesAfter($session, $before)), $this->message('handoff_requested'));
    }

    #[OA\Post(path: '/api/v1/portal/chatbot/sessions/{id}/rating', operationId: 'chatbotRatePortal', summary: 'Rate the conversation', security: [['portalBearer' => []]], tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/supplier-self-service/chatbot/sessions/{id}/rating', operationId: 'chatbotRateSupplier', summary: 'Rate the conversation', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/chatbot/public/{publicKey}/sessions/{id}/rating', operationId: 'chatbotRatePublic', summary: 'Rate the conversation', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'OK')])]
    public function rate(RateSessionRequest $request, string $id): JsonResponse
    {
        [$actor] = $this->context($request);
        $session = $this->sessions->findForActor($id, $actor, $this->token($request));
        $session = $this->sessions->rate($session, (int) $request->validated('rating'), $request->validated('comment'));

        return $this->successResponse(new SessionResource($session), $this->message('rated'));
    }

    #[OA\Post(path: '/api/v1/portal/chatbot/sessions/{id}/cards/invoice-download', operationId: 'chatbotInvoiceDownloadPortal', summary: 'Fresh signed link to the PDF of an invoice card', security: [['portalBearer' => []]], tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/supplier-self-service/chatbot/sessions/{id}/cards/invoice-download', operationId: 'chatbotInvoiceDownloadSupplier', summary: 'Fresh signed link to the PDF of an invoice card', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/chatbot/public/{publicKey}/sessions/{id}/cards/invoice-download', operationId: 'chatbotInvoiceDownloadPublic', summary: 'Fresh signed link to the PDF of an invoice card', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'OK')])]
    public function invoiceDownload(InvoiceCardRequest $request, string $id): JsonResponse
    {
        [$actor] = $this->context($request);
        $this->sessions->findForActor($id, $actor, $this->token($request));

        return $this->successResponse($this->cards->downloadLink($actor, (string) $request->validated('invoice_id')), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/portal/chatbot/sessions/{id}/cards/payment-intent', operationId: 'chatbotPaymentIntentPortal', summary: 'Start the payment of an invoice card (TWINT, PagoPA, card)', security: [['portalBearer' => []]], tags: ['Customer Portal'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/supplier-self-service/chatbot/sessions/{id}/cards/payment-intent', operationId: 'chatbotPaymentIntentSupplier', summary: 'Start the payment of an invoice card (TWINT, PagoPA, card)', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [new OA\Response(response: 200, description: 'OK')])]
    #[OA\Post(path: '/api/v1/chatbot/public/{publicKey}/sessions/{id}/cards/payment-intent', operationId: 'chatbotPaymentIntentPublic', summary: 'Start the payment of an invoice card (TWINT, PagoPA, card)', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'OK')])]
    public function paymentIntent(InvoiceCardRequest $request, string $id): JsonResponse
    {
        [$actor] = $this->context($request);
        $this->sessions->findForActor($id, $actor, $this->token($request));

        $payment = $this->cards->startPayment($actor, (string) $request->validated('invoice_id'), $request->validated('payment_method'));

        return $this->createdResponse($payment, $this->message('payment_started'));
    }

    /**
     * The security context and the channel configuration of the request. A disabled channel answers 403.
     *
     * @return array{0: ActorSecurityContext, 1: ChatbotChannelConfig|null}
     */
    private function context(Request $request): array
    {
        $actor = $this->resolver->actor($request);
        $this->postgres->apply($actor->tenantId);

        $config = $this->resolver->config($request) ?? ($actor->isAuthenticated() ? $this->configs->forChannel(ChannelType::Portal) : null);

        if ($config !== null && ! $config->is_enabled) {
            abort(403, (string) __('portal_chatbot.errors.channel_unavailable'));
        }

        return [$actor, $config];
    }

    private function token(Request $request): ?string
    {
        $token = $request->header('X-Chat-Session-Token');

        return is_string($token) ? $token : null;
    }

    /**
     * What the widget needs after every call: the session, the new messages and the state of the live handoff, without the internal dossier.
     *
     * @param  iterable<int, ChatbotMessage>  $messages
     * @return array<string, mixed>
     */
    private function payload(CustomerChatSession $session, iterable $messages): array
    {
        $handoff = $this->handoffs->forSession($session);

        return [
            'session' => new SessionResource($session),
            'messages' => MessageResource::collection($messages),
            'handoff' => $handoff instanceof HumanAgentHandoff ? ['status' => $handoff->status, 'operator_assigned' => $handoff->assigned_user_id !== null] : null,
        ];
    }
}
