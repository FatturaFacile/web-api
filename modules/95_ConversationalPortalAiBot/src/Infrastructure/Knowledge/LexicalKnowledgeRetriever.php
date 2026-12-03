<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Infrastructure\Knowledge;

use Illuminate\Database\Eloquent\Builder;
use Modules\ConversationalPortalAiBot\Application\Contracts\KnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Application\Dto\RetrievedPassage;
use Modules\ConversationalPortalAiBot\Models\ChatbotKnowledgeChunk;

/**
 * Portable retrieval: candidates are the chunks of the language that contain at least one significant word of the question (LIKE on the normalized text,
 * identical on SQLite and PostgreSQL), ranked in PHP by the share of the question's words they cover, with a bonus for the exact phrase.
 */
final class LexicalKnowledgeRetriever implements KnowledgeRetriever
{
    private const int CANDIDATES = 200;

    /** Words that carry no meaning for the ranking, in the four languages. */
    private const array STOPWORDS = [
        'the', 'and', 'for', 'with', 'how', 'what', 'can', 'you', 'does', 'are', 'was', 'this', 'that', 'have',
        'che', 'come', 'per', 'con', 'una', 'uno', 'del', 'della', 'dei', 'delle', 'sono', 'cosa', 'posso', 'quale',
        'und', 'der', 'die', 'das', 'wie', 'ist', 'ein', 'eine', 'mit', 'für', 'fur', 'kann', 'ich', 'was',
        'les', 'des', 'une', 'est', 'pour', 'avec', 'dans', 'comment', 'puis', 'que', 'quel', 'quelle',
    ];

    public function search(string $tenantId, string $locale, string $query, int $limit): array
    {
        $normalized = self::normalize($query);
        $tokens = $this->tokens($normalized);

        if ($tokens === []) {
            return [];
        }

        $chunks = ChatbotKnowledgeChunk::query()
            ->where(fn (Builder $scope) => $scope->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))
            ->where('locale', $locale)
            ->where('is_active', true)
            ->where(function (Builder $where) use ($tokens): void {
                foreach ($tokens as $token) {
                    $where->orWhere('content_normalized', 'like', '%'.str_replace(['%', '_'], ['\%', '\_'], $token).'%');
                }
            })
            ->limit(self::CANDIDATES)
            ->get();

        $ranked = [];

        foreach ($chunks as $chunk) {
            $hits = count(array_filter($tokens, static fn (string $token): bool => str_contains($chunk->content_normalized, $token)));
            $score = $hits / count($tokens) + (str_contains($chunk->content_normalized, $normalized) ? 0.5 : 0.0);

            if ($score >= (float) config('portal_chatbot.knowledge.min_score', 0.15)) {
                $ranked[] = new RetrievedPassage((string) $chunk->id, (string) $chunk->source_type, (string) $chunk->source_title, $chunk->section_ref, $chunk->page_ref, (string) $chunk->content, round($score, 4));
            }
        }

        usort($ranked, static fn (RetrievedPassage $a, RetrievedPassage $b): int => $b->score <=> $a->score);

        return array_slice($ranked, 0, $limit);
    }

    /**
     * Lower case without accents, punctuation folded to single spaces: the form stored in `content_normalized`.
     */
    public static function normalize(string $text): string
    {
        $lower = mb_strtolower($text);
        $plain = class_exists(\Transliterator::class)
            ? (\Transliterator::create('NFD; [:Nonspacing Mark:] Remove; NFC')?->transliterate($lower) ?: $lower)
            : $lower;

        return trim((string) preg_replace('/[^\p{L}\p{N}]+/u', ' ', $plain));
    }

    /**
     * @return list<string>
     */
    private function tokens(string $normalized): array
    {
        $words = array_filter(explode(' ', $normalized), static fn (string $word): bool => mb_strlen($word) >= 3 && ! in_array($word, self::STOPWORDS, true));

        return array_values(array_unique($words));
    }
}
