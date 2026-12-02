<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\SalesOrderServiceInterface;
use Modules\Invoicing\Models\SalesOrder as ModuleSalesOrder;
use Modules\PublicAdministration\Application\Contracts\NsoGateway;
use Modules\PublicAdministration\Domain\Enums\NsoOrderStatus;
use Modules\PublicAdministration\Domain\Enums\NsoResponseAction;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;
use Modules\PublicAdministration\Domain\Services\NsoOrderResponseBuilder;
use Modules\PublicAdministration\Models\NsoOrder;
use Throwable;

/**
 * The answers of the supplier to an NSO order: accept, reject, change (accepted with changes to quantities and prices) and cancel. The answer is a UBL
 * OrderResponse (or OrderCancellation) built from the order, sent through the NSO channel and kept on the order together with the new status. An accepted order
 * puts its sales order into the sales cycle; a rejected or cancelled order cancels it.
 */
final class NsoOrderResponder
{
    /** The statuses from which each answer is allowed. */
    private const array TRANSITIONS = [
        'accept' => ['received', 'modified'],
        'reject' => ['received', 'modified'],
        'change' => ['received', 'modified', 'accepted'],
        'cancel' => ['received', 'modified', 'accepted'],
    ];

    private const array TARGETS = [
        'accept' => NsoOrderStatus::Accepted,
        'reject' => NsoOrderStatus::Rejected,
        'change' => NsoOrderStatus::Modified,
        'cancel' => NsoOrderStatus::Cancelled,
    ];

    public function __construct(
        private readonly NsoOrderResponseBuilder $builder,
        private readonly NsoGateway $gateway,
        private readonly NsoOrderEvents $events,
        private readonly SalesOrderServiceInterface $salesOrders,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  list<array{line_id: string, quantity: string, unit_price: string}>  $lines  the lines as the supplier confirms them (change only)
     *
     * @throws NsoOrderException when the answer is not allowed from the status of the order
     */
    public function respond(NsoOrder $order, NsoResponseAction $action, ?string $note = null, array $lines = [], ?string $userId = null): NsoOrder
    {
        $from = (string) $order->status;

        if ($order->document_kind !== 'order' || ! in_array($from, self::TRANSITIONS[$action->value], true)) {
            throw new NsoOrderException('invalid_transition', ['from' => $from, 'action' => $action->value]);
        }

        if ($action === NsoResponseAction::Change && $lines === []) {
            throw new NsoOrderException('change_without_lines');
        }

        return DB::transaction(function () use ($order, $action, $note, $lines, $userId, $from): NsoOrder {
            if ($action === NsoResponseAction::Change) {
                $this->applyChanges($order, $lines);
            }

            $tenant = $this->tenantContext->getTenant();
            $scheme = (string) config('public_administration.nso.supplier_scheme', '9906');
            $supplierEndpoint = $order->supplier_endpoint_id ?? ($tenant instanceof Tenant && $tenant->vat_number ? $scheme.':'.preg_replace('/\D/', '', (string) $tenant->vat_number) : null);
            $xml = $this->builder->build(
                $action,
                (string) $order->order_id,
                $order->issue_date->toDateString(),
                now()->toDateString(),
                (string) $order->currency,
                ['name' => $tenant instanceof Tenant ? ($tenant->legal_name ?: $tenant->name) : null, 'endpoint_id' => $supplierEndpoint],
                ['name' => $order->buyer_name, 'endpoint_id' => $order->buyer_endpoint_id],
                $note,
                $lines,
            );
            $reference = $this->gateway->send($order, $xml);

            $to = self::TARGETS[$action->value];
            $order->forceFill([
                'status' => $to->value,
                'response_code' => $action === NsoResponseAction::Cancel ? 'CANCEL' : NsoOrderResponseBuilder::CODES[$action->value],
                'response_note' => $note,
                'responded_at' => now(),
                'response_xml' => $xml,
            ])->save();

            $this->events->record($order, 'responded', $from, $to->value, $userId, ['action' => $action->value, 'reference' => $reference]);
            $this->followOnSalesOrder($order, $action, $userId);

            return $order->refresh()->load('lines');
        });
    }

    /**
     * @param  list<array{line_id: string, quantity: string, unit_price: string}>  $lines
     */
    private function applyChanges(NsoOrder $order, array $lines): void
    {
        $known = $order->lines()->get()->keyBy('line_id');

        foreach ($lines as $change) {
            $line = $known->get($change['line_id']);

            if ($line === null) {
                throw new NsoOrderException('line_unknown', ['line' => $change['line_id']]);
            }

            $line->forceFill([
                'quantity' => $change['quantity'],
                'unit_price' => $change['unit_price'],
                'line_total' => number_format((float) $change['quantity'] * (float) $change['unit_price'], 2, '.', ''),
            ])->save();
        }

        $net = (float) $order->lines()->get()->sum(static fn ($line): float => (float) $line->line_total);
        $gross = (float) $order->lines()->get()->sum(static fn ($line): float => (float) $line->line_total * (1 + (float) $line->vat_rate / 100));
        $order->forceFill(['total_net' => number_format($net, 2, '.', ''), 'total_gross' => number_format($gross, 2, '.', '')]);
    }

    /**
     * An accepted order enters the sales cycle; one that is rejected or cancelled leaves it. A sales order that cannot follow (credit hold, already
     * delivered) never undoes the answer: the reason goes to the history.
     */
    private function followOnSalesOrder(NsoOrder $order, NsoResponseAction $action, ?string $userId): void
    {
        if ($order->sales_order_id === null) {
            return;
        }

        try {
            $salesOrder = ModuleSalesOrder::query()->find($order->sales_order_id);

            if ($salesOrder === null) {
                return;
            }

            if ($action === NsoResponseAction::Accept) {
                $this->salesOrders->submitOrder($salesOrder, $userId ?? 'system');
            } elseif (in_array($action, [NsoResponseAction::Reject, NsoResponseAction::Cancel], true)) {
                $this->salesOrders->cancelOrder($salesOrder, 'NSO '.$action->value.' '.$order->order_id, $userId ?? 'system');
            }
        } catch (Throwable $e) {
            $this->events->record($order, 'sales_order_follow_failed', null, null, $userId, ['action' => $action->value, 'error' => mb_substr($e->getMessage(), 0, 500)]);
        }
    }
}
