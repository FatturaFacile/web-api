<?php

declare(strict_types=1);

namespace Modules\BondedWarehouses\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\BondedWarehouses\Application\Commands\RegisterBondedWarehouseInboundMrnCommand;
use Modules\BondedWarehouses\Application\Handlers\RegisterBondedWarehouseInboundMrnHandler;
use Modules\BondedWarehouses\Domain\Enums\DeclarationType;
use Modules\BondedWarehouses\Domain\Enums\RegimeType;
use Modules\BondedWarehouses\Domain\Exceptions\BondedWarehouseException;
use Modules\BondedWarehouses\Models\BondedMrnLot;
use Modules\BondedWarehouses\Models\BondedMrnLotProposal;
use Modules\BondedWarehouses\Models\CustomsWarehouseAuthorization;
use Modules\Customs\Enums\DeclarationStatus;
use Modules\Customs\Enums\DeclarationType as CustomsDeclarationType;
use Modules\Customs\Models\CustomsDeclaration;

/**
 * Turns the items of an accepted customs import declaration into MRN lot proposals of the tenant's customs warehouse, and
 * registers them once the warehouse keeper confirms (or at once when the tenant opted in and nothing is ambiguous).
 * Customs publishes an event; this service is the only place of this module that reads the customs tables.
 */
final readonly class MrnLotProposalService
{
    public function __construct(private RegisterBondedWarehouseInboundMrnHandler $register, private TenantContext $tenantContext) {}

    /**
     * @return int number of proposals created
     */
    public function propose(string $tenantId, string $declarationId, string $trigger): int
    {
        $declaration = CustomsDeclaration::query()->withoutGlobalScopes()->where('tenant_id', $tenantId)->with(['items' => fn ($q) => $q->withoutGlobalScopes()])->find($declarationId);

        if ($declaration === null || $declaration->declaration_type !== CustomsDeclarationType::Import || $declaration->status !== DeclarationStatus::Accepted || (string) $declaration->mrn === '') {
            return 0;
        }

        $entryDate = ($declaration->accepted_at ?? $declaration->declared_on ?? now())->toDateString();
        $authorizations = $this->usableAuthorizations($tenantId, $entryDate);

        if ($authorizations->isEmpty()) {
            return 0;
        }

        $suggested = $authorizations->count() === 1 ? (string) $authorizations->first()->id : null;
        $created = 0;

        foreach ($declaration->items as $item) {
            if (BondedMrnLotProposal::query()->withoutGlobalScopes()->where('customs_declaration_item_id', $item->id)->exists()) {
                continue;
            }

            $proposal = new BondedMrnLotProposal([
                'customs_declaration_id' => $declaration->id, 'customs_declaration_item_id' => $item->id, 'trigger' => $trigger,
                'mrn' => (string) $declaration->mrn, 'mrn_item_number' => $item->line_number, 'product_id' => $item->product_id,
                'taric_hs_code' => $item->commodity_code, 'country_of_origin' => $item->origin_country, 'preferential_origin' => (bool) $item->preference,
                'suggested_quantity' => (float) $item->additional_unit > 0 ? $item->additional_unit : null, 'net_weight_kg' => $item->net_mass,
                'gross_weight_kg' => $item->gross_mass, 'customs_statistical_value' => $item->statistical_value, 'duty_rate_percent' => $item->duty_rate,
                'entry_date' => $entryDate, 'suggested_authorization_id' => $suggested, 'status' => BondedMrnLotProposal::Pending,
            ]);
            $proposal->tenant_id = $tenantId;
            $proposal->save();
            $created++;

            if ($this->canAutoRegister($proposal)) {
                try {
                    // The event can fire outside a request (a retrieval job), where no tenant is active.
                    $this->tenantContext->runWithTenant(Tenant::findOrFail($tenantId), fn () => $this->confirm((string) $proposal->id, ['authorization_id' => $suggested, 'vat_rate_percent' => (float) config('bonded_warehouses.auto_register_vat_rate_percent')], null));
                } catch (BondedWarehouseException $exception) {
                    $proposal->failure_reason = mb_substr($exception->errorCode(), 0, 500);
                    $proposal->save();
                }
            }
        }

        return $created;
    }

    /**
     * Registers the proposal as an MRN lot of the chosen authorization. Values of the data override the proposal.
     *
     * @param  array<string, mixed>  $data  authorization_id, vat_rate_percent and optional product_id, quantity, unit_of_measure, country_of_origin, wms_lot_id, duty_rate_percent
     *
     * @throws BondedWarehouseException mrn_proposal_not_found, mrn_proposal_not_pending, mrn_proposal_quantity_required, mrn_proposal_product_required, plus the registration errors
     */
    public function confirm(string $proposalId, array $data, ?string $actorId): BondedMrnLot
    {
        return DB::transaction(function () use ($proposalId, $data): BondedMrnLot {
            $proposal = BondedMrnLotProposal::query()->lockForUpdate()->find($proposalId) ?? throw BondedWarehouseException::because('mrn_proposal_not_found', [], 404);

            if ($proposal->status !== BondedMrnLotProposal::Pending) {
                throw BondedWarehouseException::because('mrn_proposal_not_pending', [], 409);
            }

            $quantity = (float) ($data['quantity'] ?? $proposal->suggested_quantity ?? 0);
            $productId = $data['product_id'] ?? $proposal->product_id;

            if ($quantity <= 0.0) {
                throw BondedWarehouseException::because('mrn_proposal_quantity_required');
            }

            if ($productId === null) {
                throw BondedWarehouseException::because('mrn_proposal_product_required');
            }

            $authorization = CustomsWarehouseAuthorization::query()->find((string) $data['authorization_id']) ?? throw BondedWarehouseException::because('authorization_not_found', [], 404);
            $declarationType = match ($authorization->regime_type) {
                RegimeType::CDUPrivate7100 => DeclarationType::IM7,
                RegimeType::SwissOZL, RegimeType::SwissZollfreilagerZE => DeclarationType::PassarImport,
                default => DeclarationType::T1,
            };

            $lot = $this->register->handle(RegisterBondedWarehouseInboundMrnCommand::fromArray([
                'authorization_id' => (string) $authorization->id, 'mrn_number' => $proposal->mrn, 'mrn_item_number' => $proposal->mrn_item_number,
                'declaration_type' => $declarationType->value, 'entry_date' => $proposal->entry_date->toDateString(), 'product_id' => (string) $productId,
                'wms_lot_id' => $data['wms_lot_id'] ?? null, 'taric_hs_code' => $proposal->taric_hs_code,
                'country_of_origin' => (string) ($data['country_of_origin'] ?? $proposal->country_of_origin ?? ''),
                'preferential_origin' => false, 'preferential_agreement_code' => null, 'initial_quantity' => $quantity,
                'unit_of_measure' => (string) ($data['unit_of_measure'] ?? 'PCE'), 'initial_net_weight_kg' => (float) $proposal->net_weight_kg,
                'initial_gross_weight_kg' => (float) $proposal->gross_weight_kg, 'customs_statistical_value' => (float) $proposal->customs_statistical_value,
                'duty_rate_percent' => (float) ($data['duty_rate_percent'] ?? $proposal->duty_rate_percent ?? 0), 'vat_rate_percent' => (float) ($data['vat_rate_percent'] ?? 0),
            ]));

            $proposal->status = BondedMrnLotProposal::Registered;
            $proposal->bonded_mrn_lot_id = (string) $lot->id;
            $proposal->failure_reason = null;
            $proposal->save();

            return $lot;
        });
    }

    public function reject(string $proposalId, ?string $reason): BondedMrnLotProposal
    {
        $proposal = BondedMrnLotProposal::query()->find($proposalId) ?? throw BondedWarehouseException::because('mrn_proposal_not_found', [], 404);

        if ($proposal->status !== BondedMrnLotProposal::Pending) {
            throw BondedWarehouseException::because('mrn_proposal_not_pending', [], 409);
        }

        $proposal->status = BondedMrnLotProposal::Rejected;
        $proposal->failure_reason = $reason === null ? null : mb_substr($reason, 0, 500);
        $proposal->save();

        return $proposal;
    }

    /**
     * Customs warehouses (not the IVA warehouses) valid on the date.
     *
     * @return Collection<int, CustomsWarehouseAuthorization>
     */
    private function usableAuthorizations(string $tenantId, string $date): Collection
    {
        $day = Carbon::parse($date);

        return CustomsWarehouseAuthorization::query()->withoutGlobalScopes()->where('tenant_id', $tenantId)->where('regime_type', '!=', RegimeType::VatDepotArt50Bis->value)->get()
            ->filter(static fn (CustomsWarehouseAuthorization $a): bool => $a->isUsableOn($day))->values();
    }

    /**
     * Opt-in only (`bonded_warehouses.auto_register_from_customs`), with a configured VAT rate and nothing left to decide.
     */
    private function canAutoRegister(BondedMrnLotProposal $proposal): bool
    {
        return (bool) config('bonded_warehouses.auto_register_from_customs', false)
            && config('bonded_warehouses.auto_register_vat_rate_percent') !== null
            && $proposal->suggested_authorization_id !== null && $proposal->product_id !== null && (float) $proposal->suggested_quantity > 0.0
            && (string) $proposal->country_of_origin !== '';
    }
}
