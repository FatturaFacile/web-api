<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Providers;

use Illuminate\Contracts\Foundation\Application;
use Illuminate\Support\ServiceProvider;
use Modules\AiOrchestrator\Domain\Contracts\IAiPrivacyGuardrailMiddleware;
use Modules\AiOrchestrator\Domain\Contracts\IUnifiedAiOrchestrator;
use Modules\AiOrchestrator\Domain\Services\AiPrivacyGuardrailMiddleware;
use Modules\AiOrchestrator\Domain\Services\CostEstimator;
use Modules\AiOrchestrator\Domain\Services\TextChunker;
use Modules\AiOrchestrator\Infrastructure\Drivers\AnthropicClaudeDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\GitHubCopilotModelsDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\GoogleGeminiDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\LocalOllamaDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\LocalVllmDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\OpenAiDriver;
use Modules\AiOrchestrator\Infrastructure\Services\AiDriverRegistry;
use Modules\AiOrchestrator\Infrastructure\Services\RagVectorStore;
use Modules\AiOrchestrator\Infrastructure\Services\UnifiedAiOrchestrator;

/**
 * Mod 119 — Multi-AI and LLM orchestrator (Issue #365): the single gateway of the ERP modules to Google Gemini, OpenAI, GitHub Models,
 * Anthropic Claude and local Ollama / vLLM models, with per capability routing, data residency, a reversible PII guardrail, a monthly
 * budget with local degradation, a semantic cache, automatic failover and a permission-aware multi-tenant RAG index.
 *
 * Other modules depend on the contract {@see IUnifiedAiOrchestrator}, never on a driver.
 */
final class AiOrchestratorServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(CostEstimator::class, static fn (): CostEstimator => new CostEstimator(
            (array) config('ai_orchestrator.pricing', []),
            (array) config('ai_orchestrator.usd_rates', []),
        ));

        $this->app->singleton(TextChunker::class, static fn (): TextChunker => new TextChunker(
            (int) config('ai_orchestrator.rag.chunk_chars', 1200),
            (int) config('ai_orchestrator.rag.chunk_overlap_chars', 150),
        ));

        $this->app->singleton(IAiPrivacyGuardrailMiddleware::class, AiPrivacyGuardrailMiddleware::class);
        $this->app->singleton(RagVectorStore::class);

        $this->app->singleton(AiDriverRegistry::class, static fn (Application $app): AiDriverRegistry => new AiDriverRegistry([
            $app->make(GoogleGeminiDriver::class),
            $app->make(OpenAiDriver::class),
            $app->make(GitHubCopilotModelsDriver::class),
            $app->make(AnthropicClaudeDriver::class),
            $app->make(LocalOllamaDriver::class),
            $app->make(LocalVllmDriver::class),
        ]));

        $this->app->singleton(IUnifiedAiOrchestrator::class, UnifiedAiOrchestrator::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
