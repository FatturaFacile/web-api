<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Providers;

use Illuminate\Contracts\Foundation\Application;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\ConversationalPortalAiBot\Application\Contracts\AiChatCompletionGatewayInterface;
use Modules\ConversationalPortalAiBot\Application\Contracts\KnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Application\Services\BotToolRegistry;
use Modules\ConversationalPortalAiBot\Application\Tools\BookServiceOrSalesAppointmentTool;
use Modules\ConversationalPortalAiBot\Application\Tools\CheckItemStockAndPricingTool;
use Modules\ConversationalPortalAiBot\Application\Tools\CreateSupportOrRmaTicketTool;
use Modules\ConversationalPortalAiBot\Application\Tools\GetAccountStatementAndInvoicesTool;
use Modules\ConversationalPortalAiBot\Application\Tools\GetOrderAndShipmentStatusTool;
use Modules\ConversationalPortalAiBot\Application\Tools\SearchTechnicalDocsAndFaqsTool;
use Modules\ConversationalPortalAiBot\Domain\Contracts\SentimentScorer;
use Modules\ConversationalPortalAiBot\Infrastructure\Gateways\DeterministicMockChatGateway;
use Modules\ConversationalPortalAiBot\Infrastructure\Gateways\EnterpriseGatewayChatAdapter;
use Modules\ConversationalPortalAiBot\Infrastructure\Knowledge\DriverAwareKnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Infrastructure\Sentiment\CustomerSatisfactionSentimentScorer;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\ChatbotKnowledgeChunk;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;
use Modules\ConversationalPortalAiBot\Policies\ChatbotPolicy;

/**
 * Mod 307 — Conversational portal AI bot (Issue #553): a 24/7 multilingual assistant for the customers and suppliers of the portal and the visitors of the
 * public site, over WhatsApp Business and Telegram too. It answers with the real data of the signed-in account through audited tools, defends itself
 * against prompt injection, verifies every figure it states against the transactional database and hands the conversation to the customer care with a
 * structured dossier when the person is unhappy, asks for a human, or the bot cannot help.
 */
final class ConversationalPortalAiBotServiceProvider extends ServiceProvider
{
    private const array TOOLS = [
        GetOrderAndShipmentStatusTool::class,
        CheckItemStockAndPricingTool::class,
        GetAccountStatementAndInvoicesTool::class,
        CreateSupportOrRmaTicketTool::class,
        BookServiceOrSalesAppointmentTool::class,
        SearchTechnicalDocsAndFaqsTool::class,
    ];

    public function register(): void
    {
        $this->app->tag(self::TOOLS, 'portal_chatbot.tools');
        $this->app->singleton(BotToolRegistry::class, static fn (Application $app): BotToolRegistry => new BotToolRegistry($app->tagged('portal_chatbot.tools')));

        $this->app->bind(AiChatCompletionGatewayInterface::class, static fn (Application $app): AiChatCompletionGatewayInterface => config('portal_chatbot.driver') === 'gateway'
            ? $app->make(EnterpriseGatewayChatAdapter::class)
            : $app->make(DeterministicMockChatGateway::class));
        $this->app->bind(KnowledgeRetriever::class, DriverAwareKnowledgeRetriever::class);
        $this->app->bind(SentimentScorer::class, CustomerSatisfactionSentimentScorer::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([ChatbotChannelConfig::class, CustomerChatSession::class, ChatbotMessage::class, AuthenticatedBotToolCall::class, ChatbotKnowledgeChunk::class, HumanAgentHandoff::class] as $model) {
            Gate::policy($model, ChatbotPolicy::class);
        }
    }
}
