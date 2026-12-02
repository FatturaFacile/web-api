<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Tools;

use App\Models\Invoice;
use Illuminate\Support\Facades\URL;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolResult;
use Modules\ConversationalPortalAiBot\Application\Support\ToolSupport;
use Modules\ConversationalPortalAiBot\Domain\Enums\CardType;
use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;

/**
 * Open and paid invoices, due dates and balance of the authenticated account. A customer also gets a short-lived signed link to the PDF of each invoice
 * and the payment methods (TWINT, card, PagoPA) of the open ones; a supplier sees the payables the company owes them.
 */
final class GetAccountStatementAndInvoicesTool implements BotTool
{
    private const int LIMIT = 5;

    public function name(): string
    {
        return 'get_account_statement_and_invoices';
    }

    public function description(): string
    {
        return 'Invoices of the signed-in account with due date, balance and payment status; by default the open ones. Optional reference: invoice number.';
    }

    public function parameters(): array
    {
        return [
            'type' => 'object',
            'properties' => [
                'reference' => ['type' => 'string', 'description' => 'Invoice number'],
                'only_open' => ['type' => 'boolean', 'description' => 'Only unpaid invoices (default true)'],
            ],
            'required' => [],
        ];
    }

    public function roles(): array
    {
        return [PartyRole::Customer, PartyRole::Supplier];
    }

    public function execute(ActorSecurityContext $actor, array $arguments): ToolResult
    {
        $reference = ToolSupport::reference($arguments);
        $onlyOpen = $reference === null && filter_var($arguments['only_open'] ?? true, FILTER_VALIDATE_BOOLEAN);

        return $actor->partyRole === PartyRole::Supplier
            ? $this->payables($actor, $reference, $onlyOpen)
            : $this->receivables($actor, $reference, $onlyOpen);
    }

    private function receivables(ActorSecurityContext $actor, ?string $reference, bool $onlyOpen): ToolResult
    {
        $invoices = Invoice::query()
            ->where('tenant_id', $actor->tenantId)
            ->where('contact_id', $actor->accountId)
            ->where('invoice_type', '!=', 'proforma')
            ->where('status', '!=', 'draft')
            ->when($reference !== null, fn ($query) => $query->where('invoice_number', $reference))
            ->when($onlyOpen, fn ($query) => $query->where('payment_status', '!=', 'paid'))
            ->orderBy('due_date')
            ->limit(self::LIMIT)
            ->get();

        if ($invoices->isEmpty()) {
            return ToolResult::empty('portal_chatbot.reply.invoices_none', ['reference' => $reference ?? '']);
        }

        $facts = [];
        $cards = [];
        $data = [];
        $openBalance = 0.0;
        $currency = (string) $invoices->first()->currency;

        foreach ($invoices as $invoice) {
            $total = (float) $invoice->total_gross;
            $balance = max(0.0, round($total - (float) $invoice->total_paid, 2));
            $isOpen = $invoice->payment_status !== 'paid' && $balance > 0;
            $openBalance += $isOpen ? $balance : 0.0;

            $facts[] = new VerifiedFact(FactKind::Reference, (string) $invoice->invoice_number, 'invoice', 'invoice');
            $facts[] = new VerifiedFact(FactKind::Money, $total, 'invoice_total', 'invoice');
            $facts[] = new VerifiedFact(FactKind::Money, $balance, 'invoice_balance', 'invoice');
            $facts[] = new VerifiedFact(FactKind::Status, (string) $invoice->payment_status, 'payment_status', 'invoice');

            $methods = self::methodsFor((string) $invoice->jurisdiction);
            $entry = [
                'invoice_id' => (string) $invoice->id,
                'invoice_number' => (string) $invoice->invoice_number,
                'date' => ToolSupport::date($invoice->date),
                'due_date' => ToolSupport::date($invoice->due_date),
                'currency' => (string) $invoice->currency,
                'total' => $total,
                'balance' => $balance,
                'payment_status' => (string) $invoice->payment_status,
                'is_open' => $isOpen,
                'download_url' => $this->signedPdfUrl($actor, (string) $invoice->id),
                'payment_methods' => $isOpen ? $methods : [],
            ];

            $data[] = $entry;
            $cards[] = ['type' => CardType::InvoiceCard->value, 'payload' => $entry];

            if ($isOpen) {
                $cards[] = ['type' => CardType::PaymentLinkCard->value, 'payload' => [
                    'invoice_id' => (string) $invoice->id,
                    'invoice_number' => (string) $invoice->invoice_number,
                    'amount' => $balance,
                    'currency' => (string) $invoice->currency,
                    'methods' => $methods,
                ]];
            }
        }

        $facts[] = new VerifiedFact(FactKind::Money, round($openBalance, 2), 'open_balance', 'statement');

        return new ToolResult(true, ['invoices' => $data, 'open_balance' => round($openBalance, 2), 'currency' => $currency], $facts, $cards, [], [
            'key' => 'portal_chatbot.reply.invoices',
            'params' => [
                'count' => count($data),
                'balance' => ToolSupport::money($openBalance, $currency),
                'invoice' => (string) $data[0]['invoice_number'],
                'due' => (string) ($data[0]['due_date'] ?? '-'),
                'status' => ToolSupport::statusLabel((string) $data[0]['payment_status']),
            ],
        ]);
    }

    private function payables(ActorSecurityContext $actor, ?string $reference, bool $onlyOpen): ToolResult
    {
        $items = ApOpenItem::query()
            ->where('tenant_id', $actor->tenantId)
            ->where('supplier_id', $actor->accountId)
            ->when($reference !== null, fn ($query) => $query->where('document_number', $reference))
            ->when($onlyOpen, fn ($query) => $query->where('open_amount', '>', 0))
            ->orderBy('due_date')
            ->limit(self::LIMIT)
            ->get();

        if ($items->isEmpty()) {
            return ToolResult::empty('portal_chatbot.reply.invoices_none', ['reference' => $reference ?? '']);
        }

        $facts = [];
        $cards = [];
        $data = [];
        $open = 0.0;
        $currency = (string) $items->first()->currency;

        foreach ($items as $item) {
            $original = (float) $item->original_amount;
            $balance = (float) $item->open_amount;
            $open += $balance;

            $facts[] = new VerifiedFact(FactKind::Reference, (string) $item->document_number, 'invoice', 'invoice');
            $facts[] = new VerifiedFact(FactKind::Money, $original, 'invoice_total', 'invoice');
            $facts[] = new VerifiedFact(FactKind::Money, $balance, 'invoice_balance', 'invoice');
            $facts[] = new VerifiedFact(FactKind::Status, (string) $item->status, 'payment_status', 'invoice');

            $entry = [
                'invoice_id' => (string) $item->id,
                'invoice_number' => (string) $item->document_number,
                'date' => ToolSupport::date($item->document_date),
                'due_date' => ToolSupport::date($item->due_date),
                'currency' => (string) $item->currency,
                'total' => $original,
                'balance' => $balance,
                'payment_status' => (string) $item->status,
                'is_open' => $balance > 0,
                'download_url' => null,
                'payment_methods' => [],
            ];

            $data[] = $entry;
            $cards[] = ['type' => CardType::InvoiceCard->value, 'payload' => $entry];
        }

        $facts[] = new VerifiedFact(FactKind::Money, round($open, 2), 'open_balance', 'statement');

        return new ToolResult(true, ['invoices' => $data, 'open_balance' => round($open, 2), 'currency' => $currency], $facts, $cards, [], [
            'key' => 'portal_chatbot.reply.invoices',
            'params' => [
                'count' => count($data),
                'balance' => ToolSupport::money($open, $currency),
                'invoice' => (string) $data[0]['invoice_number'],
                'due' => (string) ($data[0]['due_date'] ?? '-'),
                'status' => ToolSupport::statusLabel((string) $data[0]['payment_status']),
            ],
        ]);
    }

    /**
     * Link to the PDF of one invoice, signed and valid for a few minutes. It carries the tenant and the account it was issued for; the download re-checks both.
     */
    private function signedPdfUrl(ActorSecurityContext $actor, string $invoiceId): string
    {
        return URL::temporarySignedRoute(
            'portal-chatbot.files.invoice',
            now()->addMinutes((int) config('portal_chatbot.signed_url_minutes', 15)),
            ['invoice' => $invoiceId, 't' => $actor->tenantId, 'a' => $actor->accountId],
        );
    }

    /**
     * Payment methods offered per jurisdiction of the invoice.
     *
     * @return list<string>
     */
    private static function methodsFor(string $jurisdiction): array
    {
        return match ($jurisdiction) {
            'CH' => ['twint', 'card'],
            'IT' => ['pagopa', 'card'],
            default => ['card'],
        };
    }
}
