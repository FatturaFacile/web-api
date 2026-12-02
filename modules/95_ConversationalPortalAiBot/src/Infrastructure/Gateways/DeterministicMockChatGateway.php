<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Infrastructure\Gateways;

use Modules\ConversationalPortalAiBot\Application\Contracts\AiChatCompletionGatewayInterface;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionRequest;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionResult;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolCall;

/**
 * Offline, deterministic chat driver used by CI and development (no API key, no network). It recognizes the intent of the last user message with
 * multilingual keyword rules (Italian, German, French, English), asks for the matching tool, and answers by rendering the localized sentence each tool
 * result carries, so every figure it states comes from the tool results and nothing is invented.
 */
final class DeterministicMockChatGateway implements AiChatCompletionGatewayInterface
{
    private const string REFERENCE = '/\b([A-Z]{1,6}[-\/]?\d{2,}(?:[-\/]\d+)*|[A-Z][A-Z0-9]*-[A-Z0-9][A-Z0-9-]*|\d{4}[-\/]\d{2,}(?:[-\/]\d+)*)\b/';

    private const string OPEN_VERBS = '/\b(apri|aprire|crea|creare|open|create|raise|file|eröffne\w*|erstell\w*|öffne\w*|ouvr\w*|crée\w*|cree\w*|vorrei|voglio|i want|i need|ich möchte|je veux|je voudrais)\b/iu';

    public function complete(ChatCompletionRequest $request): ChatCompletionResult
    {
        $locale = strtolower(substr($request->locale(), 0, 2));
        $tokensIn = $this->estimateTokens(implode(' ', array_column($request->messages, 'content')));

        if ($request->toolResults !== []) {
            $lines = array_map(
                static fn (array $entry): string => (string) __($entry['result']->message['key'], $entry['result']->message['params'], $locale),
                $request->toolResults,
            );
            $text = implode("\n", $lines);

            return new ChatCompletionResult($text, [], $tokensIn, $this->estimateTokens($text), true, 'mock');
        }

        $message = $this->lastUserMessage($request);
        $call = $this->intent($message, array_column($request->tools, 'name'));

        if ($call === false) {
            $text = (string) __('portal_chatbot.reply.login_required', [], $locale);

            return new ChatCompletionResult($text, [], $tokensIn, $this->estimateTokens($text), true, 'mock');
        }

        if ($call === null) {
            $text = (string) __('portal_chatbot.reply.not_understood', [], $locale);

            return new ChatCompletionResult($text, [], $tokensIn, $this->estimateTokens($text), false, 'mock');
        }

        return new ChatCompletionResult(null, [$call], $tokensIn, 0, true, 'mock');
    }

    /**
     * The tool call for the message, `null` when no intent is recognized and `false` when the intent needs a tool the actor may not use.
     *
     * @param  list<string>  $allowed
     */
    private function intent(string $message, array $allowed): ToolCall|false|null
    {
        $text = mb_strtolower($message);
        $reference = preg_match(self::REFERENCE, $message, $match) === 1 ? $match[1] : null;

        $wanted = match (true) {
            $this->has($text, '/ticket|\brma\b|\breso\b|reclam|beschwerde|réclamation|reclamation|retour|rückgabe|rueckgabe|guast|difett|defekt|défaut|defaut|defect/u') && preg_match(self::OPEN_VERBS, $message) === 1 => 'create_support_or_rma_ticket',
            $this->has($text, '/^\s*(come (posso|si|faccio|funziona)|how (can|do|does|to)|wie (kann|lade|muss|funktioniert)|comment (puis|faire|peut|fonctionne))/u') => 'search_technical_docs_and_faqs',
            $this->has($text, '/appuntament|appointment|termin\b|rendez-vous|prenot|\bbook\b|buchen|réserv|reserv/u') => 'book_service_or_sales_appointment',
            $this->has($text, '/fattur|invoice|rechnung|facture|saldo|balance|estratto conto|statement|kontoauszug|relevé|releve|scadenz|due date|fällig|echéance|echeance|pagar|\bpay\b|zahlen|payer/u') => 'get_account_statement_and_invoices',
            $this->has($text, '/\bordin|\border|bestell|commande|spedizion|shipment|tracking|sendung|livraison|consegn|deliver|\bddt\b|lieferschein/u') => 'get_order_and_shipment_status',
            $this->has($text, '/giacenz|disponibil|stock|prezzo|price|preis|prix|verfügbar|verfugbar|disponible|listino|lagerbestand/u') => 'check_item_stock_and_pricing',
            $this->has($text, '/manual|garanzi|warranty|garantie|guida|\bfaq\b|istruzion|anleitung|bedienung|come |how |wie |comment |quanto dura|how long|wie lange|combien de temps/u') => 'search_technical_docs_and_faqs',
            default => null,
        };

        if ($wanted === null) {
            return in_array('search_technical_docs_and_faqs', $allowed, true) && mb_strlen(trim($message)) > 12 ? new ToolCall('search_technical_docs_and_faqs', ['query' => $message]) : null;
        }

        if (! in_array($wanted, $allowed, true)) {
            return false;
        }

        return new ToolCall($wanted, $this->arguments($wanted, $message, $reference));
    }

    /**
     * @return array<string, mixed>
     */
    private function arguments(string $tool, string $message, ?string $reference): array
    {
        return match ($tool) {
            'get_order_and_shipment_status' => $reference === null ? [] : ['reference' => $reference],
            'get_account_statement_and_invoices' => $reference === null ? ['only_open' => true] : ['reference' => $reference],
            'check_item_stock_and_pricing' => ['sku' => $reference ?? $this->searchTerm($message)],
            'create_support_or_rma_ticket' => array_filter([
                'subject' => mb_substr(trim($message), 0, 80),
                'description' => trim($message),
                'kind' => $this->ticketKind(mb_strtolower($message)),
                'related_reference' => $reference,
            ]),
            'book_service_or_sales_appointment' => $this->appointmentArguments($message),
            default => ['query' => $message],
        };
    }

    /**
     * @return array<string, mixed>
     */
    private function appointmentArguments(string $message): array
    {
        $date = null;

        if (preg_match('/\b(\d{4}-\d{2}-\d{2})\b/', $message, $found) === 1) {
            $date = $found[1];
        } elseif (preg_match('/\b(tomorrow|domani|morgen|demain)\b/iu', $message) === 1) {
            $date = now()->addDay()->toDateString();
        }

        $time = preg_match('/\b(\d{1,2})[:h.](\d{2})\b/u', $message, $found) === 1 ? sprintf('%02d:%s', (int) $found[1], $found[2]) : null;

        return $date !== null && $time !== null
            ? ['action' => 'book', 'date' => $date, 'time' => $time, 'title' => mb_substr(trim($message), 0, 120)]
            : array_filter(['action' => 'list', 'date' => $date]);
    }

    private function ticketKind(string $text): string
    {
        return match (true) {
            $this->has($text, '/\brma\b|\breso\b|retour|rückgabe|rueckgabe/u') => 'rma_return',
            $this->has($text, '/guast|difett|defekt|défaut|defaut|defect|broken/u') => 'defective_goods',
            $this->has($text, '/fattur|invoice|rechnung|facture/u') => 'invoice_dispute',
            default => 'inquiry',
        };
    }

    private function searchTerm(string $message): string
    {
        $words = array_filter(preg_split('/\s+/u', trim((string) preg_replace('/[^\p{L}\p{N}\s\-]/u', ' ', $message))) ?: [], static fn (string $word): bool => mb_strlen($word) > 3);

        return implode(' ', array_slice(array_values($words), -2));
    }

    private function lastUserMessage(ChatCompletionRequest $request): string
    {
        foreach (array_reverse($request->messages) as $message) {
            if ($message['role'] === 'user') {
                return $message['content'];
            }
        }

        return '';
    }

    private function has(string $text, string $pattern): bool
    {
        return preg_match($pattern, $text) === 1;
    }

    private function estimateTokens(string $text): int
    {
        return (int) ceil(mb_strlen($text) / 4);
    }
}
