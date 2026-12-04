<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Tools;

use Modules\ConversationalPortalAiBot\Application\Contracts\KnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolResult;
use Modules\ConversationalPortalAiBot\Domain\Enums\CardType;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\Services\DeterministicFactGuardrail;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;

/**
 * RAG retrieval over the product manuals, warranty conditions and company FAQs, in the active language of the conversation, with the citation of each
 * passage (document title, section, page). The figures the passages state become verified facts, so an answer may quote them.
 */
final class SearchTechnicalDocsAndFaqsTool implements BotTool
{
    public function __construct(
        private readonly KnowledgeRetriever $retriever,
        private readonly DeterministicFactGuardrail $guardrail,
    ) {}

    public function name(): string
    {
        return 'search_technical_docs_and_faqs';
    }

    public function description(): string
    {
        return 'Searches product manuals, warranty terms and FAQs in the language of the conversation and returns passages with their source citations.';
    }

    public function parameters(): array
    {
        return ['type' => 'object', 'properties' => ['query' => ['type' => 'string', 'description' => 'The question to look up']], 'required' => ['query']];
    }

    public function roles(): array
    {
        return [PartyRole::Customer, PartyRole::Supplier, PartyRole::Guest];
    }

    public function execute(ActorSecurityContext $actor, array $arguments): ToolResult
    {
        $query = trim(mb_substr((string) ($arguments['query'] ?? ''), 0, 500));
        $locale = strtolower(substr($actor->locale, 0, 2));

        if ($query === '') {
            return ToolResult::empty('portal_chatbot.reply.docs_none');
        }

        $passages = $this->retriever->search($actor->tenantId, $locale, $query, (int) config('portal_chatbot.knowledge.max_passages', 4));

        if ($passages === []) {
            return ToolResult::empty('portal_chatbot.reply.docs_none');
        }

        $cues = (array) trans('portal_chatbot.lexicon.stock_cues', [], $locale);
        $facts = [];
        $citations = [];

        foreach ($passages as $passage) {
            $citations[] = $passage->citation();

            foreach ($this->guardrail->extractFigures($passage->content, array_map('strval', $cues)) as $figure) {
                $facts[] = new VerifiedFact($figure['kind'], $figure['value'], 'knowledge', 'knowledge');
            }
        }

        $best = $passages[0];

        return new ToolResult(
            true,
            ['passages' => array_map(static fn ($passage): array => ['citation' => $passage->citation(), 'content' => $passage->content, 'score' => $passage->score], $passages)],
            $facts,
            [['type' => CardType::RagCitationCard->value, 'payload' => ['citations' => $citations]]],
            $citations,
            ['key' => 'portal_chatbot.reply.docs_found', 'params' => [
                'excerpt' => $this->excerpt($best->content),
                'source' => $best->documentTitle.($best->section !== null ? ' — '.$best->section : '').($best->page !== null ? ' ('.$best->page.')' : ''),
            ]],
        );
    }

    /**
     * Start of the passage, cut at a word boundary so that no figure is quoted half way.
     */
    private function excerpt(string $content, int $limit = 600): string
    {
        if (mb_strlen($content) <= $limit) {
            return $content;
        }

        return rtrim((string) preg_replace('/\s+\S*$/u', '', mb_substr($content, 0, $limit)), ' ,;:').'…';
    }
}
