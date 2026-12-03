<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use App\Models\Contact;
use Illuminate\Database\Eloquent\Collection;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;
use Modules\Procurement\Models\Supplier;

/**
 * The dossier the customer care operator works from: the handoff with the AI summary, the account the chat is bound to, the full transcript and the
 * audited tool calls. Operators read the audit and the transcript; they never see the credentials or the raw tool arguments of other tenants.
 */
final class OperatorConsoleService
{
    public function __construct(private readonly HandoffService $handoffs) {}

    /**
     * @return array{handoff: HumanAgentHandoff, session: CustomerChatSession, party: array{role: string, id: string|null, name: string|null, email: string|null}, messages: Collection<int, ChatbotMessage>, tool_calls: Collection<int, AuthenticatedBotToolCall>}
     */
    public function dossier(string $handoffId): array
    {
        $handoff = $this->handoffs->find($handoffId);
        $session = $this->handoffs->session($handoff);

        return [
            'handoff' => $handoff,
            'session' => $session,
            'party' => $this->party($session),
            'messages' => ChatbotMessage::query()->where('session_id', $session->id)->orderBy('sequence')->get(),
            'tool_calls' => AuthenticatedBotToolCall::query()->where('session_id', $session->id)->orderBy('created_at')->get(),
        ];
    }

    /**
     * @return array{role: string, id: string|null, name: string|null, email: string|null}
     */
    private function party(CustomerChatSession $session): array
    {
        $base = ['role' => $session->party_role, 'id' => $session->account_id, 'name' => null, 'email' => null];

        if ($session->account_id === null) {
            return $base;
        }

        if ($session->party_role === PartyRole::Customer->value) {
            $contact = Contact::query()->where('tenant_id', $session->tenant_id)->find($session->account_id);

            return $contact === null ? $base : ['role' => $base['role'], 'id' => $base['id'], 'name' => trim((string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name))), 'email' => $contact->email];
        }

        $supplier = Supplier::query()->where('tenant_id', $session->tenant_id)->find($session->account_id);

        return $supplier === null ? $base : ['role' => $base['role'], 'id' => $base['id'], 'name' => (string) $supplier->company_name, 'email' => $supplier->contact?->email];
    }
}
