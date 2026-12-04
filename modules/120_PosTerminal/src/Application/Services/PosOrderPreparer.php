<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\Contact;
use App\Models\PosSession;
use App\Models\PosTerminal;
use Modules\PosTerminal\Domain\Enums\DocumentType;
use Modules\PosTerminal\Domain\Enums\SessionStatus;
use Modules\PosTerminal\Domain\Exceptions\PosException;

/**
 * Everything an order needs before it is stored: the open session and its terminal, the customer (found or quick-created), the document it asks
 * for and the server-side pricing of its lines.
 */
final readonly class PosOrderPreparer
{
    public function __construct(
        private PosCustomerService $customers,
        private PosOrderBuilder $builder,
        private PosInvoicingService $invoicing,
    ) {}

    /**
     * @param  array<string, mixed>  $order  validated order input
     * @return array{session: PosSession, terminal: PosTerminal, settings: TerminalSettings, customer: ?Contact, document: DocumentType, built: array<string, mixed>}
     */
    public function prepare(array $order): array
    {
        $session = PosSession::query()->lockForUpdate()->find((string) $order['pos_session_id']);

        if (! $session instanceof PosSession) {
            throw PosException::because('session_not_found', [], 404);
        }

        if ($session->status !== SessionStatus::OPEN->value) {
            throw PosException::because('session_not_open');
        }

        $terminal = PosTerminal::query()->findOrFail($session->pos_terminal_id);
        $settings = TerminalSettings::of($terminal);
        $document = DocumentType::from((string) ($order['document_type'] ?? DocumentType::RECEIPT->value));
        $allowed = $document->jurisdiction();

        if ($allowed !== null && $allowed !== $settings->jurisdiction) {
            throw PosException::because('document_not_allowed', ['document' => $document->value, 'jurisdiction' => $settings->jurisdiction->value]);
        }

        $customer = $this->customer($order);
        $this->invoicing->assertCustomerFits($document, $customer);

        return [
            'session' => $session,
            'terminal' => $terminal,
            'settings' => $settings,
            'customer' => $customer,
            'document' => $document,
            'built' => $this->builder->build($terminal, $order, $customer),
        ];
    }

    /**
     * @param  array<string, mixed>  $order
     */
    private function customer(array $order): ?Contact
    {
        if (! empty($order['customer_id'])) {
            return Contact::query()->find((string) $order['customer_id']) ?? throw PosException::because('customer_not_found', [], 404);
        }

        if (is_array($order['new_customer'] ?? null) && array_filter($order['new_customer']) !== []) {
            return $this->customers->findOrCreate($order['new_customer']);
        }

        return null;
    }
}
