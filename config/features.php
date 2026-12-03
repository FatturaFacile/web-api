<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | Premature / Open-Issue ERP Modules Master Switch
    |--------------------------------------------------------------------------
    |
    | Controls whether ERP modules belonging to open GitHub issues (#253-#408)
    | are exposed by default. In production, unfinished modules can be disabled
    | globally or toggled individually per module / tenant.
    |
    */
    'open_issue_modules_enabled' => (bool) env('FEATURE_OPEN_ISSUE_MODULES', env('APP_ENV') !== 'production'),

    /*
    |--------------------------------------------------------------------------
    | Per-Module Feature Flags (Open Issues #253-#408)
    |--------------------------------------------------------------------------
    */
    'modules' => [
        'credit_management' => env('FEATURE_MODULE_CREDIT_MANAGEMENT'),
        'supplier_portal' => env('FEATURE_MODULE_SUPPLIER_PORTAL'),
        'manufacturing' => env('FEATURE_MODULE_MANUFACTURING'),
        'plm' => env('FEATURE_MODULE_PLM'),
        'quality' => env('FEATURE_MODULE_QUALITY'),
        'wms' => env('FEATURE_MODULE_WMS'),
        'transportation' => env('FEATURE_MODULE_TRANSPORTATION'),
        'customs' => env('FEATURE_MODULE_CUSTOMS'),
        'rebates' => env('FEATURE_MODULE_REBATES'),
        'configurator' => env('FEATURE_MODULE_CONFIGURATOR'),
        'facility' => env('FEATURE_MODULE_FACILITY'),
        'fleet' => env('FEATURE_MODULE_FLEET'),
        'sustainability' => env('FEATURE_MODULE_SUSTAINABILITY'),
        'governance' => env('FEATURE_MODULE_GOVERNANCE'),
        'contract_register' => env('FEATURE_MODULE_CONTRACT_REGISTER'),
        'talent_learning' => env('FEATURE_MODULE_TALENT_LEARNING'),
        'business_intelligence' => env('FEATURE_MODULE_BUSINESS_INTELLIGENCE'),
        'marketplace' => env('FEATURE_MODULE_MARKETPLACE'),
        'document_trust' => env('FEATURE_MODULE_DOCUMENT_TRUST'),
        'digital_preservation' => env('FEATURE_MODULE_DIGITAL_PRESERVATION'),
        'forecasting' => env('FEATURE_MODULE_FORECASTING'),
        'ocr_extraction' => env('FEATURE_MODULE_OCR_EXTRACTION'),
        'bi_dss' => env('FEATURE_MODULE_BI_DSS'),
        'kpi_dashboards' => env('FEATURE_MODULE_KPI_DASHBOARDS'),
        'italian_payroll' => env('FEATURE_MODULE_ITALIAN_PAYROLL'),
        'hse' => env('FEATURE_MODULE_HSE'),
        'cpq_quotes' => env('FEATURE_MODULE_CPQ_QUOTES'),
        'cpq_configurator' => env('FEATURE_MODULE_CPQ_CONFIGURATOR'),
        'swiss_fiscal' => env('FEATURE_MODULE_SWISS_FISCAL'),
        'swiss_vat' => env('FEATURE_MODULE_SWISS_VAT'),
        'leave_management' => env('FEATURE_MODULE_LEAVE_MANAGEMENT'),
        'marketing_automation' => env('FEATURE_MODULE_MARKETING_AUTOMATION'),
        'agent_commissions' => env('FEATURE_MODULE_AGENT_COMMISSIONS'),
        'withholding_recipients' => env('FEATURE_MODULE_WITHHOLDING_RECIPIENTS'),
        'adventure_parks' => env('FEATURE_MODULE_ADVENTURE_PARKS'),
        'dairy_cheese' => env('FEATURE_MODULE_DAIRY_CHEESE'),
        'beekeeping' => env('FEATURE_MODULE_BEEKEEPING'),
        'debt_collection' => env('FEATURE_MODULE_DEBT_COLLECTION'),
        'expense_management' => env('FEATURE_MODULE_EXPENSE_MANAGEMENT'),
        'tender_management' => env('FEATURE_MODULE_TENDER_MANAGEMENT'),
        'gdo_trade_terms' => env('FEATURE_MODULE_GDO_TRADE_TERMS'),
        'industrial_laundry' => env('FEATURE_MODULE_INDUSTRIAL_LAUNDRY'),
        'statutory_financials' => env('FEATURE_MODULE_STATUTORY_FINANCIALS'),
        'passenger_transport' => env('FEATURE_MODULE_PASSENGER_TRANSPORT'),
        'customer_satisfaction' => env('FEATURE_MODULE_CUSTOMER_SATISFACTION'),
        'debt_and_leasing' => env('FEATURE_MODULE_DEBT_AND_LEASING'),
        'swiss_ebill' => env('FEATURE_MODULE_SWISS_EBILL'),
        'foreign_vat_refund' => env('FEATURE_MODULE_FOREIGN_VAT_REFUND'),
        'bonded_warehouses' => env('FEATURE_MODULE_BONDED_WAREHOUSES'),
        'olive_mill' => env('FEATURE_MODULE_OLIVE_MILL'),
        'ski_school' => env('FEATURE_MODULE_SKI_SCHOOL'),
        'private_school' => env('FEATURE_MODULE_PRIVATE_SCHOOL'),
        'eyewear' => env('FEATURE_MODULE_EYEWEAR'),
        'erepair' => env('FEATURE_MODULE_EREPAIR'),
        'equine' => env('FEATURE_MODULE_EQUINE'),
        'statistical_surveys' => env('FEATURE_MODULE_STATISTICAL_SURVEYS'),
        'notary' => env('FEATURE_MODULE_NOTARY'),
        'nutrition' => env('FEATURE_MODULE_NUTRITION'),
        'print_designer' => env('FEATURE_MODULE_PRINT_DESIGNER'),
        'intellectual_property' => env('FEATURE_MODULE_INTELLECTUAL_PROPERTY'),
        'industrial_costing' => env('FEATURE_MODULE_INDUSTRIAL_COSTING'),
        'manufacturing_costing' => env('FEATURE_MODULE_MANUFACTURING_COSTING'),
        'group_consolidation' => env('FEATURE_MODULE_GROUP_CONSOLIDATION'),
        'corporate_insurance' => env('FEATURE_MODULE_CORPORATE_INSURANCE'),
        'tax_engine' => env('FEATURE_MODULE_TAX_ENGINE'),
        'certified_mail' => env('FEATURE_MODULE_CERTIFIED_MAIL'),
        'portal_chatbot' => env('FEATURE_MODULE_PORTAL_CHATBOT'),
        'msp' => env('FEATURE_MODULE_MSP'),
        'private_security_vigilance' => env('FEATURE_MODULE_PRIVATE_SECURITY_VIGILANCE'),
        'surgery_clinic' => env('FEATURE_MODULE_SURGERY_CLINIC'),
        'pagopa_ebill' => env('FEATURE_MODULE_PAGOPA_EBILL'),
        'university_sis' => env('FEATURE_MODULE_UNIVERSITY_SIS'),
        'dangerous_goods' => env('FEATURE_MODULE_DANGEROUS_GOODS'),
        'packaging_compliance' => env('FEATURE_MODULE_PACKAGING_COMPLIANCE'),
        'consignment_stock' => env('FEATURE_MODULE_CONSIGNMENT_STOCK'),
        'cmms' => env('FEATURE_MODULE_CMMS'),
        'quality_maintenance' => env('FEATURE_MODULE_QUALITY_MAINTENANCE'),
        'multi_branch' => env('FEATURE_MODULE_MULTI_BRANCH'),
        'job_cost_allocation' => env('FEATURE_MODULE_JOB_COST_ALLOCATION'),
        'tax_payments' => env('FEATURE_MODULE_TAX_PAYMENTS'),
        'fiscal_engine' => env('FEATURE_MODULE_FISCAL_ENGINE'),
        'fx_pricing' => env('FEATURE_MODULE_FX_PRICING'),
        'grants' => env('FEATURE_MODULE_GRANTS'),
        'plugins' => env('FEATURE_MODULE_PLUGINS'),
        'custom_fields' => env('FEATURE_MODULE_CUSTOM_FIELDS'),
        'cutting' => env('FEATURE_MODULE_CUTTING'),
        'supplier_catalog' => env('FEATURE_MODULE_SUPPLIER_CATALOG'),
        'solar_om' => env('FEATURE_MODULE_SOLAR_OM'),
        'pool_wellness' => env('FEATURE_MODULE_POOL_WELLNESS'),
        'green_care' => env('FEATURE_MODULE_GREEN_CARE'),
        'subcontracting' => env('FEATURE_MODULE_SUBCONTRACTING'),
        'down_payments' => env('FEATURE_MODULE_DOWN_PAYMENTS'),
        'franchise_network' => env('FEATURE_MODULE_FRANCHISE_NETWORK'),
        'distribution' => env('FEATURE_MODULE_DISTRIBUTION'),
        'corporate_conventions' => env('FEATURE_MODULE_CORPORATE_CONVENTIONS'),
        'product_catalog' => env('FEATURE_MODULE_PRODUCT_CATALOG'),
        'electronic_signature' => env('FEATURE_MODULE_ELECTRONIC_SIGNATURE'),
        'intercompany' => env('FEATURE_MODULE_INTERCOMPANY'),
        'shift_planning' => env('FEATURE_MODULE_SHIFT_PLANNING'),
        'attendance' => env('FEATURE_MODULE_ATTENDANCE'),
        'resource_planning' => env('FEATURE_MODULE_RESOURCE_PLANNING'),
        'italian_vat' => env('FEATURE_MODULE_ITALIAN_VAT'),
        'accounts_payable' => env('FEATURE_MODULE_ACCOUNTS_PAYABLE'),
        'liquidity_planning' => env('FEATURE_MODULE_LIQUIDITY_PLANNING'),
        'crisis_monitoring' => env('FEATURE_MODULE_CRISIS_MONITORING'),
        'artisanal_gelato' => env('FEATURE_MODULE_ARTISANAL_GELATO'),
        'ai_cognitive' => env('FEATURE_MODULE_AI_COGNITIVE'),
        'data_residency' => env('FEATURE_MODULE_DATA_RESIDENCY'),
        'leases' => env('FEATURE_MODULE_LEASES'),
        'retail' => env('FEATURE_MODULE_RETAIL'),
        'hospitality' => env('FEATURE_MODULE_HOSPITALITY'),
        'construction' => env('FEATURE_MODULE_CONSTRUCTION'),
        'automotive' => env('FEATURE_MODULE_AUTOMOTIVE'),
        'professionals' => env('FEATURE_MODULE_PROFESSIONALS'),
        'associations' => env('FEATURE_MODULE_ASSOCIATIONS'),
        'events' => env('FEATURE_MODULE_EVENTS'),
        'childcare' => env('FEATURE_MODULE_CHILDCARE'),
        'tessera_sanitaria' => env('FEATURE_MODULE_TESSERA_SANITARIA'),
        'rent' => env('FEATURE_MODULE_RENT'),
    ],

    /*
    |--------------------------------------------------------------------------
    | Canonical Domain Module Consolidation Map (app/* -> modules/*)
    |--------------------------------------------------------------------------
    |
    | Maps legacy `App\*` domain classes to their canonical `Modules\*` bounded
    | context counterparts to prevent divergence across the 18 overlapping domains.
    |
    */
    'canonical_modules' => [
        'accounting' => 'Modules\\GeneralLedger',
        'appointments' => 'Modules\\Appointments',
        'automotive' => 'Modules\\Automotive',
        'banking' => 'Modules\\Treasury',
        'construction' => 'Modules\\Construction',
        'crm' => 'Modules\\CRM',
        'customs' => 'Modules\\Customs',
        'ecommerce' => 'Modules\\Ecommerce',
        'field_service' => 'Modules\\EnterpriseServiceManagement',
        'fleet_rental' => 'Modules\\Fleet',
        'hr' => 'Modules\\HumanResources',
        'intrastat' => 'Modules\\Tax',
        'inventory' => 'Modules\\Inventory',
        'invoicing' => 'Modules\\Invoicing',
        'payroll' => 'Modules\\Payroll',
        'professionals' => 'Modules\\ProfessionalServices',
        'retail' => 'Modules\\Retail',
        'sales' => 'Modules\\Sales',
    ],
];
