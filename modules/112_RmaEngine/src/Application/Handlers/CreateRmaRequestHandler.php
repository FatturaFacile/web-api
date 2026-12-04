<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Handlers;

use App\Models\Contact;
use Illuminate\Support\Facades\DB;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Commands\CreateRmaRequestCommand;
use Modules\RmaEngine\Application\Services\ReturnEligibilityService;
use Modules\RmaEngine\Application\Services\ReturnSourceRepository;
use Modules\RmaEngine\Application\Services\RmaNumberGenerator;
use Modules\RmaEngine\Application\Services\RmaPolicyResolver;
use Modules\RmaEngine\Application\Services\RmaStateMachine;
use Modules\RmaEngine\Application\Support\ReturnSource;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaAuthorizationLine;

/**
 * Creates the return request after the eligibility rules passed: return window, warranty, lot and serial history and the quantity that can
 * still be returned of every line of the original sale.
 */
final readonly class CreateRmaRequestHandler
{
    public function __construct(
        private ReturnSourceRepository $sources,
        private ReturnEligibilityService $eligibility,
        private RmaPolicyResolver $policies,
        private RmaNumberGenerator $numbers,
        private RmaStateMachine $machine,
    ) {}

    public function handle(CreateRmaRequestCommand $command): RmaAuthorization
    {
        return DB::transaction(function () use ($command): RmaAuthorization {
            if (! Contact::query()->where('tenant_id', $command->tenantId)->whereKey($command->customerId)->exists()) {
                throw RmaError::on('customer_id', 'create.customer_unknown');
            }

            $source = $this->sources->find($command->tenantId, $command->sourceType, $command->sourceId)
                ?? throw RmaError::on('source_id', 'create.source_not_found');
            $checked = $this->eligibility->validate($command->tenantId, $source, $command->lines, $command->legalEntityId, $command->customerId, $command->overrideWindow, $command->mayOverrideWindow);
            $policy = $this->policies->for($command->tenantId, $command->legalEntityId);

            $rma = RmaAuthorization::create([
                'tenant_id' => $command->tenantId,
                'legal_entity_id' => $command->legalEntityId,
                'rma_number' => $this->numbers->next($command->tenantId),
                'customer_id' => $command->customerId,
                'original_sales_order_id' => $source->type === ReturnSource::SalesOrder ? $source->id : null,
                'original_sales_invoice_id' => $source->type === ReturnSource::Invoice ? $source->id : null,
                'original_pos_order_id' => $source->type === ReturnSource::PosSale ? $source->id : null,
                'return_channel' => $command->channel,
                'status' => RmaStatus::Requested,
                'fiscal_country' => $source->country,
                'currency' => $source->currency,
                'carrier_code' => $policy->default_carrier_code,
                'requested_at' => now(),
                'notes' => $command->notes,
                'window_overridden' => $checked['window_overridden'],
                'created_by' => $command->userId,
            ]);

            foreach ($checked['lines'] as $line) {
                RmaAuthorizationLine::create([
                    'tenant_id' => $command->tenantId,
                    'rma_id' => $rma->id,
                    ...$line,
                    'restocking_fee_percent' => $line['return_reason_code']->isCommercial() ? Decimal::round($policy->restocking_fee_percent, 2) : '0.00',
                ]);
            }

            $this->machine->open($rma, $command->userId);

            return $rma->load('lines');
        });
    }
}
