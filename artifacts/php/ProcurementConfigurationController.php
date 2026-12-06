final class ProcurementConfigurationController extends Controller
{
    public function __construct(
        private readonly ProcurementSettingsService $settings,
        private readonly ProcurementApprovalService $approvals,
    ) {}
    public function showSettings(): JsonResponse
    {
        return response()->json(['data' => $this->present($this->settings->forTenant($this->tenantId()))]);
    }
    public function updateSettings(UpdateProcurementSettingsRequest $request): JsonResponse
    {
        return response()->json(['data' => $this->present($this->settings->update($this->tenantId(), $request->validated()))]);
    }
    public function matrices(): JsonResponse
    {
        $matrices = ApprovalMatrix::query()
            ->where('tenant_id', $this->tenantId())
            ->whereIn('target_entity_type', [PurchaseOrder::class, PurchaseRequisition::class])
            ->where('is_active', true)
            ->orderBy('name')
            ->get();
        return response()->json(['data' => $matrices->map(fn (ApprovalMatrix $matrix): array => $this->presentMatrix($matrix))->all()]);
    }
    public function storeMatrix(StoreProcurementApprovalMatrixRequest $request): JsonResponse
    {
        $data = $request->validated();
        return response()->json(['data' => $this->presentMatrix($this->approvals->createMatrix($this->tenantId(), $data))], 201);
    }
    public function destroyMatrix(string $id): Response
    {
        $matrix = ApprovalMatrix::query()
            ->where('tenant_id', $this->tenantId())
            ->whereIn('target_entity_type', [PurchaseOrder::class, PurchaseRequisition::class])
            ->findOrFail($id);
        $matrix->update(['is_active' => false]);
        $matrix->delete();
        return response()->noContent();
    }
    private function present(ProcurementSetting $settings): array
    {
        return [
            'over_receipt_tolerance_percent' => (string) $settings->over_receipt_tolerance_percent,
            'under_receipt_tolerance_percent' => (string) $settings->under_receipt_tolerance_percent,
            'price_tolerance_percent' => (string) $settings->price_tolerance_percent,
            'price_tolerance_amount' => (string) $settings->price_tolerance_amount,
            'block_invoice_on_mismatch' => (bool) $settings->block_invoice_on_mismatch,
            'landed_cost_clearing_account_code' => (string) $settings->landed_cost_clearing_account_code,
            'budget_enforcement_policy' => (string) ($settings->budget_enforcement_policy ?? 'warning'),
            'auto_generate_purchase_suggestions' => (bool) $settings->auto_generate_purchase_suggestions,
            'auto_convert_suggestions_to_draft_po' => (bool) $settings->auto_convert_suggestions_to_draft_po,
            'use_forecast_demand' => (bool) $settings->use_forecast_demand,
            'forecast_extra_cover_days' => (int) $settings->forecast_extra_cover_days,
            'ncr_penalty_minor' => (int) $settings->ncr_penalty_minor,
            'ncr_penalty_major' => (int) $settings->ncr_penalty_major,
            'ncr_penalty_critical' => (int) $settings->ncr_penalty_critical,
        ];
    }
    private function presentMatrix(ApprovalMatrix $matrix): array
    {
        return [
            'id' => (string) $matrix->id,
            'name' => $matrix->name,
            'target' => array_search($matrix->target_entity_type, ProcurementApprovalService::Targets, true) ?: null,
            'is_active' => (bool) $matrix->is_active,
            'cost_center_id' => ApprovalMatrixRule::query()->where('approval_matrix_id', $matrix->id)->whereNotNull('cost_center_id')->value('cost_center_id'),
            'tiers' => ApprovalMatrixTier::query()->where('approval_matrix_id', $matrix->id)->orderBy('tier_level')->get()->map(static fn (ApprovalMatrixTier $tier): array => [
                'tier_level' => $tier->tier_level,
                'approver_type' => $tier->approver_type,
                'approver_value' => $tier->approver_value,
                'threshold_min' => $tier->threshold_min,
                'threshold_max' => $tier->threshold_max,
                'currency' => $tier->currency,
            ])->all(),
        ];
    }
}
