import re
b = "C:/Users/david/source/repos/FatturaFacile.Api/tests/FatturaFacile.UnitTests/"
A = b + "Application/Sales/Receivables/Analytics/"
def edit(path, pairs, regex=()):
    s = open(path, encoding="utf-8").read()
    for x, y in pairs:
        if x not in s: print("MISSING", path.split("/")[-1], x[:60])
        s = s.replace(x, y)
    for x, y in regex:
        s = re.sub(x, y, s)
    open(path, "w", encoding="utf-8", newline="\n").write(s)

edit(b + "TestDoubles/ReceivablesAnalyticsHarness.cs", [
 ("    public static DateOnly Today => SalesFixtures.Today;\n\n", ""),
 ("    private int _sequence;", "    public static readonly DateOnly Today = SalesFixtures.Today;\n\n    private int _sequence;"),
 ('$"INV-{_sequence}"', '"INV-" + _sequence.ToString(System.Globalization.CultureInfo.InvariantCulture)'),
 ("    public Invoice AddInvoice(", '    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Test builder with optional parameters.")]\n    public Invoice AddInvoice('),
 ("&& type != InvoiceTypes.Proforma", "&& !string.Equals(type, InvoiceTypes.Proforma, StringComparison.Ordinal)"),
])
edit(A + "ProvisionCommandsTests.cs", [
 ("using FatturaFacile.Application.Messaging;\n", ""),
 ("public ProvisionCommandsTests() => _acme = _harness.AddCustomer(\"Acme\").Id;", "public ProvisionCommandsTests()\n    {\n        _acme = _harness.AddCustomer(\"Acme\").Id;\n    }"),
 ("params (string Key, decimal Rate)[] rates) =>\n        new() { Rates = new(rates.ToDictionary(", "params (string Key, decimal Rate)[] entries) =>\n        new() { Rates = new(entries.ToDictionary("),
])
edit(A + "ReceivablesQueryValidatorsTests.cs", [
 ("public ReceivablesQueryValidatorsTests() => _customer = _harness.AddCustomer(\"Acme\").Id;", "public ReceivablesQueryValidatorsTests()\n    {\n        _customer = _harness.AddCustomer(\"Acme\").Id;\n    }"),
 ("params (string Key, decimal Rate)[] rates) =>\n        new() { Rates = new(rates.ToDictionary(", "params (string Key, decimal Rate)[] entries) =>\n        new() { Rates = new(entries.ToDictionary("),
 ("ReceivablesQueryRules.ExistingCustomer(validator.RuleFor(q => q.CustomerId), null!)", "validator.RuleFor(q => q.CustomerId).ExistingCustomer(null!)"),
 ("ReceivablesQueryRules.ValidDate(new InlineValidator<GetReceivablesAgingReportQuery>().RuleFor(q => q.AsOf), \" \")", "new InlineValidator<GetReceivablesAgingReportQuery>().RuleFor(q => q.AsOf).ValidDate(\" \")"),
], [(r'e => e\.ErrorMessage == ("[^"]*")', r'e => string.Equals(e.ErrorMessage, \1, StringComparison.Ordinal)')])
edit(A + "ReceivablesAgingReportTests.cs", [], [
 (r'c => c\.Currency == ("[A-Z]+")', r'c => string.Equals(c.Currency, \1, StringComparison.Ordinal)')])
edit(A + "SalesRegisterTests.cs", [
 ("        _ = Assert.Throws<ArgumentNullException>(() =>\n        {\n            _ = _harness.RegisterHandler().Handle(null!, CancellationToken.None);\n        });", "        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.RegisterHandler().Handle(null!, CancellationToken.None));"),
 ("Assert.Equal((\"USD\", 0.92m, _beta, (string?)null), (foreign.Currency, foreign.ExchangeRate, foreign.CustomerId, foreign.CustomerVatNumber));", "Assert.Equal((\"USD\", 0.92m, _beta), (foreign.Currency, foreign.ExchangeRate, foreign.CustomerId));\n        Assert.Null(foreign.CustomerVatNumber);"),
 ("Assert.Equal(((string?)null, (string?)null), (row.CustomerName, row.CustomerVatNumber));", "Assert.Null(row.CustomerName);\n        Assert.Null(row.CustomerVatNumber);"),
])
edit(A + "ReceivablesReadHandlersTests.cs", [
 ("using FatturaFacile.Application.Sales.Receivables;\n", ""),
 ("Assert.Equal((5, 0m, (string?)null), (shortPeriod.PeriodDays, shortPeriod.CreditSales, shortPeriod.Dso));", "Assert.Equal((5, 0m), (shortPeriod.PeriodDays, shortPeriod.CreditSales));\n        Assert.Null(shortPeriod.Dso);"),
 ("Assert.Equal((121, (int?)null), (provision.Lines[^1].From, provision.Lines[^1].To));", "Assert.Equal(121, provision.Lines[^1].From);\n        Assert.Null(provision.Lines[^1].To);"),
 ("calls.Select(call => Assert.ThrowsAsync<ArgumentNullException>(call))", "calls.Select(Assert.ThrowsAsync<ArgumentNullException>)"),
], [
 (r'\(\) => (_harness\.\w+Handler\(\)\.Handle\(null!, CancellationToken\.None\)),', r'async () => _ = await \1,'),
 (r'l => l\.Key == ("[0-9a-z_]+")', r'l => string.Equals(l.Key, \1, StringComparison.Ordinal)'),
 (r'e => e\.ErrorMessage == ("[^"]*")', r'e => string.Equals(e.ErrorMessage, \1, StringComparison.Ordinal)'),
])
