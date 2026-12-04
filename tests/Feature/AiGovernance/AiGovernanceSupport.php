<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Closure;
use Modules\AiGovernance\Application\Contracts\LlmProviderClientInterface;
use Modules\AiGovernance\Application\DTOs\AiExecutionRequest;
use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Application\Services\AiPolicyService;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Enums\RegionCode;
use Modules\AiGovernance\Infrastructure\Llm\LlmProviderFactory;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const AIG_API = '/api/v1/ai-governance';

/**
 * Model double: records the prompts it receives and answers with a fixed text or the result of a closure (to echo placeholders back).
 */
if (! class_exists('AigFakeLlm')) {
    final class AigFakeLlm implements LlmProviderClientInterface
    {
        /** @var list<LlmRequest> */
        public array $requests = [];

        public function __construct(
            private readonly LlmProvider $provider,
            private readonly string|Closure $content = 'ok',
            private readonly int $inputTokens = 100,
            private readonly int $outputTokens = 50,
            private readonly bool $fails = false,
        ) {}

        public function provider(): LlmProvider
        {
            return $this->provider;
        }

        public function complete(LlmRequest $request, ResolvedRoute $route): LlmCompletion
        {
            $this->requests[] = $request;

            if ($this->fails) {
                throw new Modules\AiGovernance\Domain\Exceptions\ProviderUnavailableException($this->provider->value, 'test');
            }

            $content = $this->content instanceof Closure ? ($this->content)($request->prompt) : $this->content;

            return new LlmCompletion($content, $this->inputTokens, $this->outputTokens, 12, $route->model);
        }
    }
}

/**
 * A Swiss company, another company, the owner signed in. AI governance defaults (policy and routes) are created on first use.
 */
function aigSetUp(object $test, string $role = 'owner'): void
{
    $test->tenant = Tenant::create(['name' => 'Studio IA '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Studio IA SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Altro Studio', 'legal_name' => 'Altro Studio SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * Replaces the adapters of every provider with one double and returns it.
 */
function aigFakeLlm(string|Closure $content = 'ok', int $in = 100, int $out = 50, bool $fails = false): AigFakeLlm
{
    $double = new AigFakeLlm(LlmProvider::OLLAMA, $content, $in, $out, $fails);
    $factory = app(LlmProviderFactory::class);

    foreach (LlmProvider::cases() as $provider) {
        $factory->extend($provider, static fn (): AigFakeLlm => $double);
    }

    return $double;
}

function aigPolicy(object $test): Modules\AiGovernance\Models\TenantAiPolicy
{
    return app(AiPolicyService::class)->forTenant((string) $test->tenant->id);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function aigRequest(object $test, string $prompt, array $overrides = []): AiExecutionRequest
{
    return new AiExecutionRequest(...array_merge([
        'tenantId' => (string) $test->tenant->id,
        'feature' => FeatureCode::COPILOT,
        'prompt' => $prompt,
        'userId' => (string) $test->actor->id,
        'sensitivity' => DataSensitivityClass::INTERNAL,
    ], $overrides));
}

function aigRoute(bool $local = true, RegionCode $region = RegionCode::CH): ResolvedRoute
{
    return new ResolvedRoute('route-1', $local ? LlmProvider::OLLAMA : LlmProvider::OPENAI_ZDR, 'test-model', null, $region, $local, true, 1000, 1.0);
}

function aigContact(object $test, array $overrides = []): Contact
{
    return Contact::factory()->create(array_merge(['tenant_id' => $test->tenant->id, 'first_name' => 'Giulia', 'last_name' => 'Bianchi', 'country' => 'IT'], $overrides));
}

/**
 * @template T
 *
 * @param  Closure(): T  $callback
 * @return T
 */
function aigInTenant(Tenant $tenant, Closure $callback): mixed
{
    return app(TenantContext::class)->runWithTenant($tenant, $callback);
}
